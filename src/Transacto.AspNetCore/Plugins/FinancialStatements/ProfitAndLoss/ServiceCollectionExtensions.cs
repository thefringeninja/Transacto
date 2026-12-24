using Microsoft.Data.Sqlite;
using Transacto.Plugins.FinancialStatements.ProfitAndLoss;

// ReSharper disable CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;
// ReSharper restore CheckNamespace

static partial class ServiceCollectionExtensions {
	public static IServiceCollection AddProfitAndLoss(this IServiceCollection services) => services
		.AddSQLiteProjection<ProfitAndLossProjection>()
		.AddSingleton<ProfitAndLossReportsRepresentation>()
		.AddSingleton<GetProfitAndLossReportsAsync>(provider => {
			var connectionFactory =
				provider.GetRequiredKeyedService<Func<SqliteConnection>>(typeof(ProfitAndLossProjection));
			return async (reportRanges, ct) =>
				await Services.ProfitAndLossReportsAsync(connectionFactory, reportRanges, ct);
		})
		.AddSingleton<ProfitAndLossReportsRepresentation>();
}
