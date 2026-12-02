using Transacto.Domain;
using Transacto.Messages;
using Transacto.Testing;

namespace Transacto.Specifications;

public static class ChartOfAccountsSpecifications {
	public class ConfiguringTheChartOfAccounts(AccountNumberWidth accountNumberWidth) : EventSpecification(new Scenario()
		.GivenNone()
		.When(new ConfigureChartOfAccounts {
			AccountNumberWidth = accountNumberWidth.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		})
		.Then(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = accountNumberWidth.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}));

	public class ConfiguringTheChartOfAccountsMoreThanOnce(AccountNumberWidth accountNumberWidth) : ExceptionSpecification(
		new Scenario()
			.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
				AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
				AccountsReceivable = 1200,
				AccountsPayable = 2000,
				RetainedEarnings = 3090
			})
			.When(new ConfigureChartOfAccounts {
				AccountNumberWidth = accountNumberWidth.ToInt32(),
				AccountsReceivable = 1200,
				AccountsPayable = 2000,
				RetainedEarnings = 3090
			})
			.Throws(new ChartOfAccountsAlreadyConfiguredException()));

	public class DefiningAnAccountBeforeConfiguration(Account account) : ExceptionSpecification(new Scenario()
		.GivenNone()
		.When(new DefineAccount {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.Throws(new ChartOfAccountsNotFoundException()));

	public class DefiningAnAccount(Account account) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		})
		.When(new DefineAccount {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.Then(ChartOfAccounts.Identifier, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		}));

	public class DefiningAnAccountWhenAccountNumberWrongLengthThrows(Account account, string paramName)
		: ExceptionSpecification(new Scenario()
			.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
				AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
				AccountsReceivable = 1200,
				AccountsPayable = 2000,
				RetainedEarnings = 3090
			})
			.When(new DefineAccount {
				AccountName = account.AccountName.ToString(),
				AccountNumber = AccountNumberWithWrongLength(account)
					.ToInt32(),
				CashFlowCategory = account.CashFlowCategory.ToEnum(),
				AffectsCash = account.AffectsCash
			})
			.Throws(new AccountNumberLengthOutOfRangeException(
				AccountNumberWithWrongLength(account),
				AccountNumberWidth.Min, paramName)));

	private static AccountNumber AccountNumberWithWrongLength(Account sourceAccount) =>
		new(sourceAccount.AccountNumber.ToInt32() * 10);

	public class DefiningASecondAccount(Account account, Account secondAccount) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.When(new DefineAccount {
			AccountName = secondAccount.AccountName.ToString(),
			AccountNumber = secondAccount.AccountNumber.ToInt32(),
			CashFlowCategory = secondAccount.CashFlowCategory.ToEnum(),
			AffectsCash = secondAccount.AffectsCash
		})
		.Then(ChartOfAccounts.Identifier, new AccountDefined {
			AccountName = secondAccount.AccountName.ToString(),
			AccountNumber = secondAccount.AccountNumber.ToInt32(),
			CashFlowCategory = secondAccount.CashFlowCategory.ToEnum(),
			AffectsCash = secondAccount.AffectsCash
		}));

	public class DefiningTheSameAccountThrows(Account account)
		: ExceptionSpecification(new Scenario()
			.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
				AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
				AccountsReceivable = 1200,
				AccountsPayable = 2000,
				RetainedEarnings = 3090
			}, new AccountDefined {
				AccountName = account.AccountName.ToString(),
				AccountNumber = account.AccountNumber.ToInt32(),
				CashFlowCategory = account.CashFlowCategory.ToEnum(),
				AffectsCash = account.AffectsCash
			})
			.When(new DefineAccount {
				AccountName = account.AccountName.ToString(),
				AccountNumber = account.AccountNumber.ToInt32(),
				CashFlowCategory = account.CashFlowCategory.ToEnum(),
				AffectsCash = account.AffectsCash
			})
			.Throws(new AccountExistsException(account.AccountNumber)));

	public class RenamingAnAccount(Account account, AccountName secondAccountName) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.When(new RenameAccount {
			NewAccountName = secondAccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.Then(ChartOfAccounts.Identifier, new AccountRenamed {
			NewAccountName = secondAccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32()
		}));

	public class DeactivatingAnAccount(Account account) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.When(new DeactivateAccount {
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.Then(ChartOfAccounts.Identifier, new AccountDeactivated {
			AccountNumber = account.AccountNumber.ToInt32()
		}));

	public class ReactivatingADeactivatedAccount(Account account) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		}, new AccountDeactivated {
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.When(new ReactivateAccount {
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.Then(ChartOfAccounts.Identifier, new AccountReactivated {
			AccountNumber = account.AccountNumber.ToInt32()
		}));

	public class ReactivatingAnActiveAccount(Account account) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.When(new ReactivateAccount {
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.ThenNone());

	public class DeactivatingADeactivatedAccount(Account account) : EventSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		}, new AccountDeactivated {
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.When(new DeactivateAccount {
			AccountNumber = account.AccountNumber.ToInt32()
		})
		.ThenNone());

	public class RenamingAnAccountWhenNoAccountDefinedThrows(Account account)
		: ExceptionSpecification(new Scenario()
			.GivenNone()
			.When(new RenameAccount {
				NewAccountName = account.AccountName.ToString(),
				AccountNumber = account.AccountNumber.ToInt32()
			})
			.Throws(new ChartOfAccountsNotFoundException()));

	public class RenamingAnAccountWhenAccountNumberWrongLengthThrows(Account account)
		: ExceptionSpecification(new Scenario()
			.GivenNone()
			.When(new RenameAccount {
				NewAccountName = account.AccountName.ToString(),
				AccountNumber = account.AccountNumber.ToInt32()
			})
			.Throws(new ChartOfAccountsNotFoundException()));

	public class RenamingAnAccountWhenItWasNotDefinedThrows(Account account, Account secondAccount)
		: ExceptionSpecification(new Scenario()
			.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
				AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
				AccountsReceivable = 1200,
				AccountsPayable = 2000,
				RetainedEarnings = 3090
			}, new AccountDefined {
				AccountName = account.AccountName.ToString(),
				AccountNumber = account.AccountNumber.ToInt32(),
				CashFlowCategory = account.CashFlowCategory.ToEnum(),
				AffectsCash = account.AffectsCash
			})
			.When(new RenameAccount {
				NewAccountName = secondAccount.AccountName.ToString(),
				AccountNumber = secondAccount.AccountNumber.ToInt32()
			})
			.Throws(new AccountNotFoundException(secondAccount.AccountNumber)));

	public class DeactivatingAnAccountWhenNoAccountDefinedThrows(AccountNumber accountNumber)
		: ExceptionSpecification(new Scenario()
			.GivenNone()
			.When(new DeactivateAccount {
				AccountNumber = accountNumber.ToInt32()
			})
			.Throws(new ChartOfAccountsNotFoundException()));

	public class DeactivatingAnAccountWhenItWasNotDefinedThrows(
		Account account,
		AccountNumber secondAccountNumber) : ExceptionSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.When(new DeactivateAccount {
			AccountNumber = secondAccountNumber.ToInt32()
		})
		.Throws(new AccountNotFoundException(secondAccountNumber)));

	public class DeactivatingAccountsReceivableThrows(AssetAccount ar, LiabilityAccount ap, EquityAccount re) 
		: ExceptionSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = ar.AccountNumber.ToInt32(),
			AccountsPayable = ap.AccountNumber.ToInt32(),
			RetainedEarnings = re.AccountNumber.ToInt32()
		})
		.Given(ChartOfAccounts.Identifier, new AccountDefined {
			AccountName = ar.AccountName.ToString(),
			AccountNumber = ar.AccountNumber.ToInt32(),
			CashFlowCategory = CashFlowCategoryType.Operations
		})
		.When(new DeactivateAccount {
			AccountNumber = ar.AccountNumber.ToInt32()
		})
		.Throws(new ControlAccountCannotBeDeactivatedException(ar.AccountNumber, ar.AccountName)));

	public class DeactivatingAccountsPayableThrows(AssetAccount ar, LiabilityAccount ap, EquityAccount re) 
		: ExceptionSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = ar.AccountNumber.ToInt32(),
			AccountsPayable = ap.AccountNumber.ToInt32(),
			RetainedEarnings = re.AccountNumber.ToInt32()
		})
		.Given(ChartOfAccounts.Identifier, new AccountDefined {
			AccountName = ap.AccountName.ToString(),
			AccountNumber = ap.AccountNumber.ToInt32(),
			CashFlowCategory = CashFlowCategoryType.Operations
		})
		.When(new DeactivateAccount {
			AccountNumber = ap.AccountNumber.ToInt32()
		})
		.Throws(new ControlAccountCannotBeDeactivatedException(ap.AccountNumber, ap.AccountName)));

	public class DeactivatingRetainedEarningsThrows(AssetAccount ar, LiabilityAccount ap, EquityAccount re) 
		: ExceptionSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = ar.AccountNumber.ToInt32(),
			AccountsPayable = ap.AccountNumber.ToInt32(),
			RetainedEarnings = re.AccountNumber.ToInt32()
		})
		.Given(ChartOfAccounts.Identifier, new AccountDefined {
			AccountName = re.AccountName.ToString(),
			AccountNumber = re.AccountNumber.ToInt32(),
			CashFlowCategory = CashFlowCategoryType.Finance
		})
		.When(new DeactivateAccount {
			AccountNumber = re.AccountNumber.ToInt32()
		})
		.Throws(new ControlAccountCannotBeDeactivatedException(re.AccountNumber, re.AccountName)));

	public class ReactivatingAnAccountWhenNoAccountDefinedThrows(AccountNumber accountNumber)
		: ExceptionSpecification(new Scenario()
			.GivenNone()
			.When(new ReactivateAccount {
				AccountNumber = accountNumber.ToInt32()
			})
			.Throws(new ChartOfAccountsNotFoundException()));

	public class ReactivatingAnAccountWhenItWasNotDefinedThrows(
		Account account,
		AccountNumber secondAccountNumber) : ExceptionSpecification(new Scenario()
		.Given(ChartOfAccounts.Identifier, new ChartOfAccountsConfigured {
			AccountNumberWidth = AccountNumberWidth.Min.ToInt32(),
			AccountsReceivable = 1200,
			AccountsPayable = 2000,
			RetainedEarnings = 3090
		}, new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		})
		.When(new ReactivateAccount {
			AccountNumber = secondAccountNumber.ToInt32()
		})
		.Throws(new AccountNotFoundException(secondAccountNumber))
	);
}
