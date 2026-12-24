using Microsoft.Extensions.Logging;
using Transacto.Messages;
using Transacto.Testing;

namespace Transacto;

public interface ISpecificationWriter {
	public Task FlushAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

	IDisposable BeginSpecificationGroup(string name);

	/// <summary>
	///     Writes the specified test specification.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="specification">The test specification to write.</param>
	void WriteSpecification(string name, EventCentricTestSpecification specification);

	/// <summary>
	///     Writes the specified test specification.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="specification">The test specification to write.</param>
	void WriteSpecification(string name, ExceptionCentricTestSpecification specification);
}

public partial class LoggerSpecificationWriter(ILogger inner) : ISpecificationWriter {
	private IDisposable? _specificationScope;
	public IDisposable BeginSpecificationGroup(string name) {
		var scope = s_specificationScope(inner, name) ?? new DisposableAction(() => { });
		LogLine(inner, name);
		return scope;
	}

	public void WriteSpecificationGroup(string name) {
		_specificationScope?.Dispose();
		_specificationScope = s_specificationGroupScope(inner, name);
		LogLine(inner, name);
	}

	/// <summary>
	///     Writes the specified test specification.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="specification">The test specification to write.</param>
	public void WriteSpecification(string name, EventCentricTestSpecification specification) {
		using var scope = s_specificationScope(inner, name);
		WriteGivens(specification);
		WriteWhen(specification);
		WriteThens(specification);
	}

	/// <summary>
	///     Writes the specified test specification.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="specification">The test specification to write.</param>
	public void WriteSpecification(string name, ExceptionCentricTestSpecification specification) {
		using var scope = s_specificationScope(inner, name);
		WriteGivens(specification);
		WriteWhen(specification);
		WriteThrows(specification);
	}

	private void WriteGivens(EventCentricTestSpecification specification) {
		if (specification.Givens.Length == 0)
			return;

		LogLine(inner, "Given:");
		WriteFacts(specification.Givens);
	}

	private void WriteWhen(EventCentricTestSpecification specification) {
		LogLine(inner, "When:");
		WriteMessage(specification.When);
	}

	private void WriteThens(EventCentricTestSpecification specification) {
		LogLine(inner, "Then:");
		WriteFacts(specification.Thens);
	}

	private void WriteGivens(ExceptionCentricTestSpecification specification) {
		if (specification.Givens.Length == 0)
			return;

		LogLine(inner, "Given:");
		WriteFacts(specification.Givens);
	}

	private void WriteWhen(ExceptionCentricTestSpecification specification) {
		LogLine(inner, "When:");
		WriteMessage(specification.When);
	}

	private void WriteThrows(ExceptionCentricTestSpecification specification) {
		LogLine(inner, "Throws:");
		LogThrows(inner, specification.Throws.GetType().Name, specification.Throws.Message);
	}

	// The message's own format string is the template, so the logger renders each argument as a structured value.
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2254:Template should be a static expression",
		Justification = "The template is the message's own format string.")]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1848:Use the LoggerMessage delegates",
		Justification = "The template is not known at compile time.")]
	private void WriteMessage(object message) {
		if (message is IFormattableMessage m) {
			if (!inner.IsEnabled(LogLevel.Information)) {
				return;
			}

			var formattableString = m.ToFormattableString();
			inner.LogInformation("  " + formattableString.Format, formattableString.GetArguments());
		} else {
			LogIndentedLine(inner, message);
		}
	}

	private void WriteFacts(Fact[] facts) {
		if (facts.Length == 0) {
			LogLine(inner, "  nothing happened");
			return;
		}

		foreach (var fact in facts) {
			WriteMessage(fact.Event);
		}
	}

	private static readonly Func<ILogger, string, IDisposable?> s_specificationScope =
		LoggerMessage.DefineScope<string>("{Specification}");

	private static readonly Func<ILogger, string, IDisposable?> s_specificationGroupScope =
		LoggerMessage.DefineScope<string>("{SpecificationGroup}");

	[LoggerMessage(LogLevel.Information, "{Line}")]
	static partial void LogLine(ILogger logger, string line);

	[LoggerMessage(LogLevel.Information, "  {Message}")]
	static partial void LogIndentedLine(ILogger logger, object message);

	[LoggerMessage(LogLevel.Warning, "  [{Exception}] {Message}")]
	static partial void LogThrows(ILogger logger, string exception, string message);
}

internal sealed class DisposableAction(Action dispose) : IDisposable {
	public void Dispose() => dispose();
}
