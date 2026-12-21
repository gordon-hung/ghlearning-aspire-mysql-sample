using Aspire.MySQLSample.Core.Enums;
using Aspire.MySQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Aspire.MySQLSample.Repositories.UnitTest;

public class UserRepositoryUpdatePasswordUnitTest
{
	private static MySqlContext CreateContext(string name)
	{
		var options = new DbContextOptionsBuilder<MySqlContext>()
			.UseInMemoryDatabase(databaseName: $"dbo.{name}.{Guid.NewGuid():N}")
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
			.Options;
		return new MySqlContext(options);
	}

	[Fact]
	public async Task UpdatePasswordAsync_WhenUserExists_ChangesPassword()
	{
		using var context = CreateContext(nameof(UpdatePasswordAsync_WhenUserExists_ChangesPassword));
		context.Users.Add(new User { Id = "id1", Username = "gordon", Password = "old", State = (int)UserState.Enable });
		await context.SaveChangesAsync();
		var sut = new UserRepository(context, TimeProvider.System);

		await sut.UpdatePasswordAsync("id1", "new");

		Assert.Equal("new", (await context.Users.SingleAsync(u => u.Id == "id1")).Password);
	}

	[Fact]
	public async Task UpdatePasswordAsync_WhenUserMissing_Throws()
	{
		using var context = CreateContext(nameof(UpdatePasswordAsync_WhenUserMissing_Throws));
		var sut = new UserRepository(context, TimeProvider.System);

		await Assert.ThrowsAsync<InvalidOperationException>(() => sut.UpdatePasswordAsync("missing", "new").AsTask());
	}
}
