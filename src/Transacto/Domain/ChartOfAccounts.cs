using System.Collections.Immutable;
using Transacto.Framework;
using Transacto.Messages;

namespace Transacto.Domain;

public class ChartOfAccounts : AggregateRoot, IAggregateRoot<ChartOfAccounts> {
	public const string Identifier = "chartOfAccounts";
	public static ChartOfAccounts Factory() => new();

	public override string Id { get; } = Identifier;

	private State _state;

	public AssetAccount AccountsReceivable => Get<AssetAccount>(_state.Settings.AccountsReceivable);
	public LiabilityAccount AccountsPayable => Get<LiabilityAccount>(_state.Settings.AccountsPayable);
	public EquityAccount RetainedEarnings => Get<EquityAccount>(_state.Settings.RetainedEarnings);

	public static ChartOfAccounts Configure(ChartOfAccountsSettings settings) {
		var chartOfAccounts = Factory();

		chartOfAccounts.Apply(new ChartOfAccountsConfigured {
			AccountNumberWidth = settings.AccountNumberWidth.ToInt32(),
			AccountsReceivable = settings.AccountsReceivable.ToInt32(),
			AccountsPayable = settings.AccountsPayable.ToInt32(),
			RetainedEarnings = settings.RetainedEarnings.ToInt32(),
		});

		return chartOfAccounts;
	}

	public Account this[AccountNumber accountNumber] =>
		_state.Accounts.TryGetValue(accountNumber, out var info)
			? info.Account
			: throw new AccountNotFoundException(accountNumber);

	private ChartOfAccounts() {
		_state = new State();
	}

	public TAccount Get<TAccount>(AccountNumber accountNumber) where TAccount : Account =>
		this[accountNumber] as TAccount ?? throw new AccountNotFoundException(accountNumber);

	public TAccount GetActive<TAccount>(AccountNumber accountNumber) where TAccount : Account {
		MustBeActive(accountNumber);
		return Get<TAccount>(accountNumber);
	}
	protected override void ApplyEvent(object @event) => _state = @event switch {
		ChartOfAccountsConfigured e => _state with {
			Settings = new ChartOfAccountsSettings(
				new(e.AccountNumberWidth),
				new(e.AccountsReceivable),
				new(e.AccountsPayable),
				new(e.RetainedEarnings))
		},
		AccountDefined e => _state with {
			Accounts = _state.Accounts.Add(new AccountNumber(e.AccountNumber),
				new(Account.For(new AccountNumber(e.AccountNumber), new AccountName(e.AccountName),
					CashFlowCategory.FromCashFlowCategory(e.CashFlowCategory), e.AffectsCash)))
		},
		AccountDeactivated e => _state with {
			Accounts = _state.Accounts.SetItem(new AccountNumber(e.AccountNumber),
				_state.Accounts[new AccountNumber(e.AccountNumber)] with {
					IsActive = false
				})
		},
		AccountReactivated e => _state with {
			Accounts = _state.Accounts.SetItem(new AccountNumber(e.AccountNumber),
				_state.Accounts[new AccountNumber(e.AccountNumber)] with {
					IsActive = true
				})
		},
		AccountRenamed e => _state with {
			Accounts = _state.Accounts.SetItem(new AccountNumber(e.AccountNumber),
				_state.Accounts[new AccountNumber(e.AccountNumber)] with {
					Account = Account.For(new AccountNumber(e.AccountNumber), new AccountName(e.NewAccountName))
				})
		},
		_ => _state
	};

	public void DefineAccount(AccountName accountName, AccountNumber accountNumber, CashFlowCategory cashFlowCategory,
		bool affectsCash) {
		var account = Account.For(accountNumber, accountName, cashFlowCategory, affectsCash, _state.Settings);

		MustNotContainAccountNumber(account.AccountNumber);

		Apply(new AccountDefined {
			AccountName = account.AccountName.ToString(),
			AccountNumber = account.AccountNumber.ToInt32(),
			CashFlowCategory = account.CashFlowCategory.ToEnum(),
			AffectsCash = account.AffectsCash
		});
	}

	public void DeactivateAccount(AccountNumber accountNumber) {
		MustContainAccountNumber(accountNumber);
		MustNotBeControlAccount(accountNumber);

		if (IsInactive(accountNumber)) {
			return;
		}

		Apply(new AccountDeactivated {
			AccountNumber = accountNumber.ToInt32()
		});
	}

	public void ReactivateAccount(AccountNumber accountNumber) {
		MustContainAccountNumber(accountNumber);

		if (IsActive(accountNumber)) {
			return;
		}

		Apply(new AccountReactivated {
			AccountNumber = accountNumber.ToInt32()
		});
	}

	public void RenameAccount(AccountNumber accountNumber, AccountName newAccountName) {
		MustContainAccountNumber(accountNumber);

		Apply(new AccountRenamed {
			AccountNumber = accountNumber.ToInt32(),
			NewAccountName = newAccountName.ToString()
		});
	}

	public void MustBeActive(AccountNumber accountNumber) {
		if (!_state.Accounts.TryGetValue(accountNumber, out var account)) {
			throw new AccountNotFoundException(accountNumber);
		}

		if (account.IsActive) {
			return;
		}

		throw new AccountDeactivatedException(accountNumber);
	}

	private void MustNotContainAccountNumber(AccountNumber accountNumber) {
		if (_state.Accounts.ContainsKey(accountNumber)) {
			throw new AccountExistsException(accountNumber);
		}
	}

	private void MustContainAccountNumber(AccountNumber accountNumber) {
		if (!_state.Accounts.ContainsKey(accountNumber)) {
			throw new AccountNotFoundException(accountNumber);
		}
	}

	private void MustNotBeControlAccount(AccountNumber accountNumber) {
		if (accountNumber == _state.Settings.AccountsPayable
			|| accountNumber == _state.Settings.AccountsReceivable
			|| accountNumber == _state.Settings.RetainedEarnings) {
			throw new ControlAccountCannotBeDeactivatedException(accountNumber,
				_state.Accounts[accountNumber].Account.AccountName);
		}
	}

	public bool IsInactive(AccountNumber accountNumber) =>
		!_state.Accounts.TryGetValue(accountNumber, out var account) || !account.IsActive;

	public bool IsActive(AccountNumber accountNumber) =>
		_state.Accounts.TryGetValue(accountNumber, out var account) && account.IsActive;

	private sealed record State {
		public ImmutableDictionary<AccountNumber, AccountInfo> Accounts { get; init; }
			= ImmutableDictionary<AccountNumber, AccountInfo>.Empty;

		public sealed record AccountInfo(Account Account, bool IsActive = true);

		public ChartOfAccountsSettings Settings { get; init; } = ChartOfAccountsSettings.Default;
	}
}
