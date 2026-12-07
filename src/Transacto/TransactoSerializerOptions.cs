using System.Text.Json;
using System.Text.Json.Serialization;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;
using NodaTime.Text;
using Transacto.Domain;

namespace Transacto;

public static class TransactoSerializerOptions {
	public static readonly JsonSerializerOptions Messages = new() {
		TypeInfoResolverChain = { GeneratedJsonContext.Default },
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true,
		IncludeFields = true,
		Converters = {
			new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
			new MoneyConverter(),
			new PercentageConverter(),
			new AccountNumberConverter(),
			new GeneralLedgerEntrySequenceNumberConverter(),
			new GeneralLedgerEntryNumberConverter(),
			new NodaPatternConverter<LocalDate>(LocalDatePattern.Iso),
			new NodaPatternConverter<Period>(PeriodPattern.NormalizingIso),
		}
	};

	private sealed class MoneyConverter : JsonConverter<Money> {
		public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			new(reader.GetDecimal());

		public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) =>
			writer.WriteNumberValue(value.ToDecimal());
	}

	private sealed class PercentageConverter : JsonConverter<Percentage> {
		public override Percentage Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
			new(reader.GetDecimal());

		public override void Write(Utf8JsonWriter writer, Percentage value, JsonSerializerOptions options) {
			writer.WriteNumberValue(value.ToDecimal());
		}
	}

	private sealed class AccountNumberConverter : JsonConverter<AccountNumber> {
		public override AccountNumber Read(ref Utf8JsonReader reader, Type typeToConvert,
			JsonSerializerOptions options) {
			return new(reader.GetInt32());
		}

		public override void Write(Utf8JsonWriter writer, AccountNumber value, JsonSerializerOptions options) {
			writer.WriteNumberValue(value.ToInt32());
		}
	}

	private sealed class GeneralLedgerEntrySequenceNumberConverter : JsonConverter<GeneralLedgerEntrySequenceNumber> {
		public override GeneralLedgerEntrySequenceNumber Read(ref Utf8JsonReader reader, Type typeToConvert,
			JsonSerializerOptions options) {
			return new(reader.GetInt32());
		}

		public override void Write(Utf8JsonWriter writer, GeneralLedgerEntrySequenceNumber value,
			JsonSerializerOptions options) {
			writer.WriteNumberValue(value.ToInt32());
		}
	}

	private sealed class GeneralLedgerEntryNumberConverter : JsonConverter<GeneralLedgerEntryNumber> {
		public override GeneralLedgerEntryNumber Read(ref Utf8JsonReader reader, Type typeToConvert,
			JsonSerializerOptions options) => GeneralLedgerEntryNumber.Parse(reader.GetString()!);

		public override void Write(Utf8JsonWriter writer, GeneralLedgerEntryNumber value,
			JsonSerializerOptions options) {
			writer.WriteStringValue(value.ToString());
		}
	}
}
