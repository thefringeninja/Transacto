using System.Text.Json;
using Transacto.Domain;

namespace Transacto.Framework;

public class TransactoSerializerOptionsTests {
	public void JournalEntryRoundTripsThroughMessagesOptions() {
		var sequenceNumber = new GeneralLedgerEntrySequenceNumber(7);
		var entry = new JournalEntry {
			Description = "Opening balance",
			Lines = [
				new DebitJournalLine {
					AccountNumber = 1000,
					Amount= 10m
				},
				new DebitJournalLine {
					AccountNumber = 3000,
					Amount= 10m
				},
			],
			SequenceNumber = sequenceNumber
		};

		var bytes = JsonSerializer.SerializeToUtf8Bytes(entry, TransactoSerializerOptions.Messages);

		using var document = JsonDocument.Parse(bytes);
		var root = document.RootElement;

		Assert.Equal("Opening balance", root.GetProperty("description").GetString());
		Assert.Equal(7, root.GetProperty("sequenceNumber").GetInt32());
		Assert.Equal(2, root.GetProperty("lines").GetArrayLength());

		var copy = Assert.IsType<JournalEntry>(
			JsonSerializer.Deserialize<JournalEntry>(bytes, TransactoSerializerOptions.Messages));

		Assert.Equal(entry.Description, copy.Description);
		Assert.Equal(entry.Lines, copy.Lines);
		Assert.Equal(sequenceNumber, copy.SequenceNumber);
	}
}
