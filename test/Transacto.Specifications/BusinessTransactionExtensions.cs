using Transacto.Domain;

namespace Transacto;

internal static class BusinessTransactionExtensions {
	public static JournalEntry ToJournalEntry(this IBusinessTransaction businessTransaction,
		ChartOfAccounts chartOfAccounts) {
		return businessTransaction switch {
			JournalEntry entry => entry,
			_ => new JournalEntry {
				Lines = [.. Items(businessTransaction)]
			}
		};

		IEnumerable<JournalEntry.Line> Items(IBusinessTransaction businessTransaction) => businessTransaction
			.GetTransactionItems(chartOfAccounts)
			.Select(JournalEntry.Line.FromTransactionItem);
	}
}
