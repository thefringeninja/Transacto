using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.SourceGeneration;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Transacto.Schemo;

[Generator]
#pragma warning disable RS1036
public class SchemoGenerator : IIncrementalGenerator {
#pragma warning restore RS1036
	public void Initialize(IncrementalGeneratorInitializationContext context) {
		var rootNamespaceProvider = context.AnalyzerConfigOptionsProvider
			.Select((provider, _) => {
				provider.GlobalOptions.TryGetValue("build_property.RootNamespace", out var rootNamespace);
				return rootNamespace;
			});

		var projectDirectoryProvider = context.AnalyzerConfigOptionsProvider
			.Select((options, _) => {
				options.GlobalOptions.TryGetValue("build_property.MSBuildProjectDirectory", out var projectDirectory);
				return projectDirectory!;
			});

		var schemata = context.AdditionalTextsProvider.Where(text => text.Path.EndsWith(".schema.json"));

		//SpinWait.SpinUntil(() => Debugger.IsAttached);

		var items = schemata
			.Combine(context.AnalyzerConfigOptionsProvider)
			.Combine(rootNamespaceProvider)
			.Combine(projectDirectoryProvider)
			.Select((item, ct) => {
				var (((text, options), rootNamespace), projectDirectory) = item;

				// An AdditionalFiles Namespace metadata value overrides the folder-derived namespace.
				options.GetOptions(text).TryGetValue("build_metadata.AdditionalFiles.Namespace", out var namespaceOverride);

				return (text, rootNamespace, projectDirectory, namespaceOverride);
			})
			.Select((item, ct) => {
				var (text, rootNamespace, projectDirectory, namespaceOverride) = item;

				var pieces = text.Path[(projectDirectory.Length + 1)..].Split('/', '\\').AsSpan();

				var f = new List<string>();
				if (!string.IsNullOrEmpty(rootNamespace)) {
					f.Add(rootNamespace!);
				}

				f.AddRange(pieces[..^1].ToArray());
				var @namespace = string.IsNullOrEmpty(namespaceOverride) ? string.Join(".", f) : namespaceOverride!;
				var name = pieces[^1].Split('.')[0];
				var subpath = $"{@namespace}.{name}";
				var unit = (name, path: text.Path, subpath, @namespace, source: text.GetText(ct)!.ToString());

				return unit;
			});

		var businessTransactions = context.SyntaxProvider
			.CreateSyntaxProvider(
				predicate: static (node, _) =>
					node is TypeDeclarationSyntax { BaseList: not null } and not InterfaceDeclarationSyntax,
				transform: static (ctx, ct) => BusinessTransactionJsonContextSource.ToModel(ctx, ct))
			.Where(static model => model is not null)
			.Select(static (model, _) => model!)
			.Collect();

		var inputs = context.CompilationProvider
			.Combine(items.Collect())
			.Combine(rootNamespaceProvider)
			.Combine(businessTransactions);

		context.RegisterSourceOutput(inputs, (spc, tuple) => {
			var (((compilation, allItems), rootNamespace), transactions) = tuple;

			var generatedTrees = new List<SyntaxTree>();
			var contextNames = new List<string>();

			var parseOptions = (CSharpParseOptions)compilation.SyntaxTrees.First().Options;

			foreach (var item in allItems) {
				spc.ReportDiagnostic(Diagnostic.Create(
					new DiagnosticDescriptor(
						"SCHEMOO003",
						"Schema info",
						$"Generating schema. {(item.@namespace, item.name, item.path)}",
						nameof(SchemoGenerator),
						DiagnosticSeverity.Info,
						true),
					Location.None));
			}

			var unionsSupported =
				compilation.GetTypeByMetadataName("System.Runtime.CompilerServices.UnionAttribute") is not null;

			var emittedRecords = new List<string>();
			try {
				var emitter = new SchemaEmitter(
					allItems.Select(item => new SchemaItem(item.name, item.path, item.@namespace, item.source)).ToList(),
					unionsSupported);
				var files = emitter.Emit();

				foreach (var diagnostic in emitter.Diagnostics) {
					spc.ReportDiagnostic(Diagnostic.Create(
						new DiagnosticDescriptor(
							diagnostic.Id,
							diagnostic.Title,
							diagnostic.Message,
							nameof(SchemoGenerator),
							diagnostic.IsError ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning,
							true),
						Location.None));
				}

				foreach (var file in files) {
					var sourceText = SourceText.From(file.Source, Encoding.UTF8);
					spc.AddSource(file.HintName, sourceText);
					generatedTrees.Add(CSharpSyntaxTree.ParseText(sourceText, parseOptions));
					emittedRecords.AddRange(file.JsonTypes);
				}
			} catch (Exception ex) {
				spc.ReportDiagnostic(Diagnostic.Create(
					new DiagnosticDescriptor(
						"SCHEMOO002",
						"Schema generation error",
						$"Failed to generate schemas: {ex.Message.Replace("\r", "").Replace("\n", "")}",
						nameof(SchemoGenerator),
						DiagnosticSeverity.Error,
						true),
					Location.None));
			}

			if (emittedRecords.Count > 0) {
				var contextSource = new StringBuilder();
				contextSource.AppendLine("using System.Text.Json.Serialization;").AppendLine();
				contextSource.Append("namespace ").Append(rootNamespace).Append(';').AppendLine();
				foreach (var name in emittedRecords)
					contextSource.AppendLine($"[JsonSerializable(typeof({name}))]");
				contextSource.AppendLine("partial class GeneratedJsonContext : JsonSerializerContext { }");

				var contextText = contextSource.ToString();
				spc.AddSource("GeneratedJsonContext.g.cs", contextText);
				generatedTrees.Add(CSharpSyntaxTree.ParseText(contextText, parseOptions));
				contextNames.Add("GeneratedJsonContext");
			}

			var businessTransactionTypes = new SortedSet<string>(StringComparer.Ordinal);
			foreach (var transaction in transactions) {
				if (transaction.IsAccessible) {
					businessTransactionTypes.Add(transaction.FullyQualifiedName);
					continue;
				}

				spc.ReportDiagnostic(Diagnostic.Create(
					new DiagnosticDescriptor(
						"SCHEMOO004",
						"Business transaction skipped",
						$"Business transaction {transaction.FullyQualifiedName} is not accessible from namespace scope and was not registered for JSON serialization.",
						nameof(SchemoGenerator),
						DiagnosticSeverity.Info,
						true),
					Location.None));
			}

			if (businessTransactionTypes.Count > 0) {
				var contextNamespace = string.IsNullOrEmpty(rootNamespace)
					? compilation.AssemblyName ?? "Transacto"
					: rootNamespace!;
				var businessTransactionContextText =
					BusinessTransactionJsonContextSource.GenerateContext(contextNamespace, businessTransactionTypes);

				spc.AddSource($"{BusinessTransactionJsonContextSource.ContextName}.g.cs",
					SourceText.From(businessTransactionContextText, Encoding.UTF8));
				generatedTrees.Add(CSharpSyntaxTree.ParseText(businessTransactionContextText, parseOptions));
				contextNames.Add(BusinessTransactionJsonContextSource.ContextName);
			}

			if (contextNames.Count == 0) {
				return;
			}

			// Run STJ generator over a compilation that includes your generated types
			var augmentedCompilation = compilation.AddSyntaxTrees(generatedTrees);
			var stjDriver = CSharpGeneratorDriver
				.Create(new JsonSourceGenerator())
				.RunGenerators(augmentedCompilation);

			foreach (var genResult in stjDriver.GetRunResult().Results) {
				foreach (var generated in genResult.GeneratedSources) {
					// Only keep metadata for the contexts this generator emitted. Other contexts in the
					// compilation already have their own generated metadata.
					if (!contextNames.Any(name => generated.HintName.StartsWith(name + ".", StringComparison.Ordinal))) {
						continue;
					}

					spc.AddSource($"STJ_{generated.HintName}", generated.SourceText);
				}
			}
		});
	}
}
