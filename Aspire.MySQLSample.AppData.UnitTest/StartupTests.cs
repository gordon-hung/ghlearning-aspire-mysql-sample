using System.Runtime.CompilerServices;

using Aspire.MySQLSample.Core;
using Aspire.MySQLSample.Core.Enums;
using Aspire.MySQLSample.Core.Models;
using Aspire.MySQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using MigrationInfoController = Aspire.MySQLSample.AppDataMigration.Controllers.InfoController;
using SeedingInfoController = Aspire.MySQLSample.AppDataSeeding.Controllers.InfoController;

namespace Aspire.MySQLSample.AppData.UnitTest;

public class StartupTests
{
	private readonly IUserRepository _repository = Substitute.For<IUserRepository>();

	private IsolatedAppFactory<SeedingInfoController> CreateSeeding() => new(services => services.AddSingleton(_repository));

	private static IsolatedAppFactory<MigrationInfoController> CreateMigration()
		=> new(services => services.ConfigureDbContext<MySqlContext>(options => options.ReplaceService<IMigrator, RecordingMigrator>()));

	[Fact]
	public async Task Migration_MigratesOnceAndReportsAlive()
	{
		var calls = RecordingMigrator.MigrateCalls.Value = new StrongBox<int>();
		await using var factory = CreateMigration();
		using var client = factory.CreateClient();

		Assert.Equal(1, calls.Value);
		Assert.Equal("Healthy", await client.GetStringAsync("/alive"));
		Assert.Contains("\"/Info\"", await client.GetStringAsync("/swagger/v1/swagger.json"), StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Seeding_AddsTheMissingUsers()
	{
		await using var factory = CreateSeeding();
		using var client = factory.CreateClient();

		Assert.Equal("Healthy", await client.GetStringAsync("/alive"));
		await AssertAddedAsync("gordon.hung", 1);
		await AssertAddedAsync("andy.lin", 1);
	}

	[Fact]
	public async Task Seeding_KeepsExistingUsers()
	{
		var now = DateTimeOffset.UtcNow;
		_repository.GetByUsernameAsync("gordon.hung", Arg.Any<CancellationToken>())
			.Returns(new UserInfo("id", "gordon.hung", "hash", UserState.Enable, now, now));
		await using var factory = CreateSeeding();
		using var client = factory.CreateClient();

		Assert.Contains("\"/Info\"", await client.GetStringAsync("/swagger/v1/swagger.json"), StringComparison.OrdinalIgnoreCase);
		await AssertAddedAsync("gordon.hung", 0);
		await AssertAddedAsync("andy.lin", 1);
	}

	private async Task AssertAddedAsync(string username, int times)
		=> await _repository.Received(times).AddAsync(
			Arg.Any<string>(),
			username,
			Arg.Is<string>(x => !string.IsNullOrEmpty(x)),
			Arg.Any<CancellationToken>()).ConfigureAwait(true);

	/// <summary>
	/// Records Database.Migrate() instead of opening a connection.
	/// </summary>
	private sealed class RecordingMigrator : IMigrator
	{
		public static AsyncLocal<StrongBox<int>?> MigrateCalls { get; } = new();

		public void Migrate(string? targetMigration)
		{
			if (MigrateCalls.Value is { } calls)
			{
				calls.Value++;
			}
		}

		public Task MigrateAsync(string? targetMigration, CancellationToken cancellationToken = default)
			=> throw new NotSupportedException();

		public string GenerateScript(string? fromMigration = null, string? toMigration = null, MigrationsSqlGenerationOptions options = MigrationsSqlGenerationOptions.Default)
			=> throw new NotSupportedException();

		public bool HasPendingModelChanges() => throw new NotSupportedException();
	}
}
