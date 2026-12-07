using Transacto.Messages;

namespace Transacto.Domain;

public class AccountExistsException(AccountNumber accountNumber)
	: Exception(FormattableString.Invariant(FormatMessage(accountNumber))), IFormattableMessage {
	private static FormattableString FormatMessage(AccountNumber accountNumber) =>
		$"Account {accountNumber.ToInt32()} already exists.";

	public AccountNumber AccountNumber { get; } = accountNumber;
	public FormattableString ToFormattableString() => FormatMessage(AccountNumber);
}
