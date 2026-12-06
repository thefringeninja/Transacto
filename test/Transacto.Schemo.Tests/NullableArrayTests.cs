using System.Collections.Immutable;
using System.Reflection;
using System.Text.Json;

namespace Transacto.Schemo.Tests;

public class NullableArrayTests {
	// The fixture is generated into this assembly; reflection keeps the test compiling when the emitter is wrong.
	private static readonly Type Receipt = typeof(NullableArrayTests).Assembly.GetTypes().Single(t => t.Name == "Receipt");

	private static readonly JsonSerializerOptions Options = new() {
		TypeInfoResolver = (System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver)
			typeof(NullableArrayTests).Assembly.GetTypes().Single(t => t.Name == "GeneratedJsonContext")
				.GetProperty("Default", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!
	};

	private static string TypeNameOf(string property) {
		var type = Receipt.GetProperty(property)!.PropertyType;
		return Describe(type);
	}

	private static string Describe(Type type) {
		if (Nullable.GetUnderlyingType(type) is { } inner) {
			return Describe(inner) + "?";
		}

		if (!type.IsGenericType) {
			return type.Name;
		}

		return type.Name[..type.Name.IndexOf('`')] + "<" + string.Join(",", type.GetGenericArguments().Select(Describe)) + ">";
	}

	public void ObjectItemsKeepTheirType() =>
		Assert.Equal("ImmutableArray<ReceiptReference>?", TypeNameOf("References"));

	public void PrimitiveItemsKeepTheirType() =>
		Assert.Equal("ImmutableArray<String>?", TypeNameOf("Tags"));

	public void NullableMapKeepsItsValueType() {
		var property = Receipt.GetProperty("Amounts")!;

		// A reference type's `?` is only an annotation, so it is read through nullability metadata.
		Assert.Equal("ImmutableSortedDictionary<String,Double>", TypeNameOf("Amounts"));
		Assert.Equal(NullabilityState.Nullable, new NullabilityInfoContext().Create(property).WriteState);
	}

	public void NonNullableArrayIsUnchanged() =>
		Assert.Equal("ImmutableArray<String>", TypeNameOf("Lines"));

	public void ItemRecordIsGenerated() =>
		Assert.Contains(typeof(NullableArrayTests).Assembly.GetTypes(), t => t.Name == "ReceiptReference");

	public void ReferencesRoundTrip() {
		const string json = """{"id":"r1","references":[{"type":"invoice","value":"INV-1"}],"lines":[]}""";

		var receipt = JsonSerializer.Deserialize(json, Receipt, Options)!;
		var written = JsonSerializer.Serialize(receipt, Receipt, Options);

		using var document = JsonDocument.Parse(written);
		var reference = document.RootElement.GetProperty("references")[0];
		Assert.Equal("INV-1", reference.GetProperty("value").GetString());
	}

	public void AbsentReferencesRoundTrip() {
		const string json = """{"id":"r1","lines":[]}""";

		var receipt = JsonSerializer.Deserialize(json, Receipt, Options)!;
		var written = JsonSerializer.Serialize(receipt, Receipt, Options);

		using var document = JsonDocument.Parse(written);
		Assert.Equal("r1", document.RootElement.GetProperty("id").GetString());
	}
}
