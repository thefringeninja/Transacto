namespace Transacto.Domain;

sealed partial record CreditJournalLine {
	public TransactionItem ToTransactionItem() => new Credit(new AccountNumber(AccountNumber), new Money(Amount));
	public static JournalEntryLine FromTransactionItem(Credit credit) => new CreditJournalLine {
		AccountNumber = credit.AccountNumber.ToInt32(),
		Amount = credit.Amount.ToDecimal()
	};
}

sealed partial record DebitJournalLine {
	public TransactionItem ToTransactionItem() => new Debit(new AccountNumber(AccountNumber), new Money(Amount));
	public static JournalEntryLine FromTransactionItem(Debit debit) => new DebitJournalLine {
		AccountNumber = debit.AccountNumber.ToInt32(),
		Amount = debit.Amount.ToDecimal()
	};
}

readonly partial union JournalEntryLine {
	public int AccountNumber => this switch {
		CreditJournalLine { AccountNumber: var accountNumber } => accountNumber,
		DebitJournalLine { AccountNumber: var accountNumber } => accountNumber
	};
	public decimal Amount => this switch {
		CreditJournalLine { Amount: var amount } => amount,
		DebitJournalLine { Amount: var amount } => amount
	};

	public TransactionItem ToTransactionItem() => this switch {
		CreditJournalLine c => c.ToTransactionItem(),
		DebitJournalLine d => d.ToTransactionItem()
	};

	public static JournalEntryLine FromTransactionItem(TransactionItem item) => item switch {
		Credit c => CreditJournalLine.FromTransactionItem(c),
		Debit d => DebitJournalLine.FromTransactionItem(d)
	};
}

sealed partial record JournalEntry : IBusinessTransaction {
	public GeneralLedgerEntrySequenceNumber? SequenceNumber { get; set; }
	public static GeneralLedgerEntryNumberPrefix Prefix { get; } = new("journalEntry");
	public GeneralLedgerEntryNumber? ReferenceNumber =>
		SequenceNumber.HasValue ? new GeneralLedgerEntryNumber(Prefix, SequenceNumber.Value) : null;

	public IEnumerable<TransactionItem> GetTransactionItems(ChartOfAccounts chartOfAccounts) =>
		Lines.OrderBy(line => line.AccountNumber).Select(x => x.ToTransactionItem());
}
