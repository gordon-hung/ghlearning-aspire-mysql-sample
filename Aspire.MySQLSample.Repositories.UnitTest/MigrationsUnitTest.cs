using Aspire.MySQLSample.MigrationEntry;
using Aspire.MySQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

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

	[Fact]
	public void DesignTimeContext_GeneratesTheUpAndDownScripts()
	{
		// Generating SQL only needs the provider; the unresolvable host proves that no server is contacted.
		using var context = new MigrationsContextFactory().CreateDbContext(["--ConnectionStrings:mysql=Server=mysql.invalid;Database=tests"]);
		var migrator = context.GetService<IMigrator>();

		var up = migrator.GenerateScript();
		var down = migrator.GenerateScript(context.Database.GetMigrations().Last(), Migration.InitialDatabase);

		Assert.Contains("CREATE TABLE `users`", up);
		Assert.Contains("ix_users_username", up);
		Assert.Contains("DROP TABLE `users`", down);
	}

	[Fact]
	public void DesignTimeContext_ReadsTheConnectionFromAppSettings()
	{
		// Creating the context does not open the connection.
		using var context = new MigrationsContextFactory().CreateDbContext([]);

		Assert.Contains("Database=sample", context.Database.GetConnectionString(), StringComparison.OrdinalIgnoreCase);
	}
}
