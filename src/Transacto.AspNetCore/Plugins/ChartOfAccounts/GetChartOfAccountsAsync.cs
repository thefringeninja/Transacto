using System.Collections.Immutable;

namespace Transacto.Plugins.ChartOfAccounts;

public delegate ValueTask<ImmutableSortedDictionary<int, AccountInfo>> GetChartOfAccountsAsync(CancellationToken ct);
