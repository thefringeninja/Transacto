using Transacto.Domain;

namespace Transacto;

internal static class BusinessTransactionExtensions {
	public static JournalEntry ToJournalEntry(this IBusinessTransaction businessTransaction,
		ChartOfAccounts chartOfAccounts) {
		return businessTransaction switch {
			JournalEntry entry => entry,
			{ } entry => new JournalEntry {
				Description = entry.GetType().ToString(),
				Lines = [.. Items(businessTransaction)]
			}
		};

		IEnumerable<JournalEntryLine> Items(IBusinessTransaction businessTransaction) => businessTransaction
			.GetTransactionItems(chartOfAccounts)
			.Select(JournalEntryLine.FromTransactionItem);
	}
}
