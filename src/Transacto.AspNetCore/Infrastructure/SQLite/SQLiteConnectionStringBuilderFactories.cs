using Microsoft.Data.Sqlite;

// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

public static class SqliteConnectionStringBuilderFactories {
	public static SqliteConnectionStringBuilder OnDisk(Type projectionType) => new() {
		DataSource = $"{projectionType.FullName}.db"
	};
}
