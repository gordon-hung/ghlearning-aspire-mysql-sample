using Aspire.MySQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;

namespace Aspire.MySQLSample.Repositories.UnitTest;

public class MigrationsUnitTest
{
	[Fact]
	public void RuntimeModel_HasNoPendingModelChanges()
	{
		// Mirrors AppDataMigration, which calls Database.Migrate() at startup.
		// EF Core 9+ throws on Migrate() when the model has changes that no migration covers.
		var options = new DbContextOptionsBuilder<MySqlContext>()
			.UseMySql(new MySqlServerVersion(new Version(9, 0, 0)), o => o.MigrationsAssembly("Aspire.MySQLSample.MigrationEntry"))
			.Options;
		using var context = new MySqlContext(options);

		Assert.NotEmpty(context.Database.GetMigrations());
		Assert.False(context.Database.HasPendingModelChanges());
	}
}
