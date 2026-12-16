using KurrentDB.Client;
using Microsoft.Data.Sqlite;
using Transacto;
using Transacto.Framework;
using Transacto.Infrastructure.SQLite;

// ReSharper disable CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;
// ReSharper restore CheckNamespace

public static partial class ServiceCollectionExtensions {
	extension(IServiceCollection services) {
		public IServiceCollection AddSQLiteProjection<T>()
			where T : SQLiteProjection, new() {
			SQLiteProjection projection = new T();
			return services
				.AddKeyedSingleton<Func<SqliteConnection>>(projection.GetType(),
					(provider, _) => {
						var connectionString =
							provider.GetRequiredService<Func<Type, SqliteConnectionStringBuilder>>()(
									projection.GetType())
								.ConnectionString;

						return () => new SqliteConnection(connectionString);
					})
				.AddProjectionHost(provider => new SQLiteProjectionHost<T>(provider.GetRequiredService<KurrentDBClient>(),
					provider.GetRequiredService<IMessageTypeMapper>(),
					provider.GetRequiredKeyedService<Func<SqliteConnection>>(projection.GetType()),
					provider.GetRequiredService<IPluginDescriptor>(),
					projection,
					provider.GetRequiredService<ILoggerFactory>().CreateLogger<SQLiteProjectionHost<T>>()));
		}
	}
}
