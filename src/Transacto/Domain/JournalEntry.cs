using System.Collections.Immutable;

namespace Transacto.Domain;

public partial class JournalEntry : IBusinessTransaction {
	public string? Description { get; init; }
	public ImmutableArray<Line> Lines { get; init; } = [];
	public GeneralLedgerEntrySequenceNumber? SequenceNumber { get; set; }
	public static GeneralLedgerEntryNumberPrefix Prefix { get; } = new("journalEntry");
	public GeneralLedgerEntryNumber? ReferenceNumber =>
		SequenceNumber.HasValue ? new GeneralLedgerEntryNumber(Prefix, SequenceNumber.Value) : null;

	public IEnumerable<TransactionItem> GetTransactionItems(ChartOfAccounts chartOfAccounts) =>
		Lines.OrderBy(line => line.AccountNumber).Select(x => x.ToTransactionItem());

	public record Credit(int AccountNumber, decimal Amount) {
		public TransactionItem ToTransactionItem() => new Domain.Credit(new AccountNumber(AccountNumber), new Money(Amount));
		public static Line FromTransactionItem(Domain.Credit credit) => new Credit(credit.AccountNumber.ToInt32(), credit.Amount.ToDecimal());
	}
	public record Debit(int AccountNumber, decimal Amount) {
		public TransactionItem ToTransactionItem() => new Domain.Debit(new AccountNumber(AccountNumber), new Money(Amount));
		public static Line FromTransactionItem(Domain.Debit debit) => new Debit(debit.AccountNumber.ToInt32(), debit.Amount.ToDecimal());

	}
	public readonly union Line(Credit, Debit) {
		public int AccountNumber => this switch {
			Credit(var value, _) => value,
			Debit(var value, _) => value
		};
		public decimal Amount => this switch {
			Credit(_, var value) => value,
			Debit(_, var value) => value
		};

		public TransactionItem ToTransactionItem() => this switch {
			Credit c => c.ToTransactionItem(),
			Debit d => d.ToTransactionItem()
		};

		public static Line FromTransactionItem(TransactionItem item) => item switch {
			Domain.Credit c => Credit.FromTransactionItem(c),
			Domain.Debit d => Debit.FromTransactionItem(d)
		};
	}
}
