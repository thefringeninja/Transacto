using Transacto.Messages;

namespace Transacto.Domain;

public class ControlAccountCannotBeDeactivatedException(AccountNumber accountNumber, AccountName accountName)
	: Exception(FormattableString.Invariant(FormatMessage(accountNumber, accountName))), IFormattableMessage {
	private static FormattableString FormatMessage(AccountNumber accountNumber, AccountName accountName) =>
		$"Account {accountNumber.ToInt32()} - {accountName} is a control account and cannot be deactivated.";

	public AccountNumber AccountNumber { get; } = accountNumber;
	public AccountName AccountName { get; } = accountName;
	public FormattableString ToFormattableString() => FormatMessage(AccountNumber, AccountName);
}
