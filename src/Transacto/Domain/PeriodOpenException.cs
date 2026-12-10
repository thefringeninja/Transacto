using Transacto.Messages;

namespace Transacto.Domain;

public class PeriodOpenException(AccountingPeriod accountingPeriod)
	: Exception(FormattableString.Invariant(FormatMessage(accountingPeriod))), IFormattableMessage {
	public AccountingPeriod AccountingPeriod { get; } = accountingPeriod;

	private static FormattableString FormatMessage(AccountingPeriod accountingPeriod) =>
		$"Period {accountingPeriod.ToString()} is still open.";

	public FormattableString ToFormattableString() => FormatMessage(AccountingPeriod);
}
