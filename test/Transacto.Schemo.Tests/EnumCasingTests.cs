using System.Reflection;
using System.Text.Json;

namespace Transacto.Schemo.Tests;

public class EnumCasingTests {
	private static readonly Assembly Generated = typeof(EnumCasingTests).Assembly;

	private static readonly JsonSerializerOptions Options = new() {
		TypeInfoResolver = (System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver)
			Generated.GetTypes().Single(t => t.Name == "GeneratedJsonContext")
				.GetProperty("Default", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!
	};

	public void EnumsAreWrittenWithTheSchemasCasing() {
		var reference = Generated.GetTypes().Single(t => t.Name == "ReceiptReference");

		var value = JsonSerializer.Deserialize("""{"type":"invoice","value":"INV-1"}""", reference, Options)!;
		var written = JsonSerializer.Serialize(value, reference, Options);

		using var document = JsonDocument.Parse(written);
		Assert.Equal("invoice", document.RootElement.GetProperty("type").GetString());
	}
}
