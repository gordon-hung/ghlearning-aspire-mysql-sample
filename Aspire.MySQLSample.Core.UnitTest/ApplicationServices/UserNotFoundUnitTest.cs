using Aspire.MySQLSample.Core.ApplicationServices;
using Aspire.MySQLSample.Core.Models;

using NSubstitute;

namespace Aspire.MySQLSample.Core.UnitTest.ApplicationServices;

public class UserNotFoundUnitTest
{
	[Fact]
	public async Task Get_WhenUserDoesNotExist_ReturnsNull()
	{
		var repository = Substitute.For<IUserRepository>();
		repository.GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((UserInfo?)null);

		var actual = await new UserGetRequestHandler(repository).Handle(new UserGetRequest("MISSING"), CancellationToken.None);

		Assert.Null(actual);
		await repository.Received(1).GetAsync("missing", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByUsername_WhenUserDoesNotExist_ReturnsNull()
	{
		var repository = Substitute.For<IUserRepository>();
		repository.GetByUsernameAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((UserInfo?)null);

		var actual = await new UserGetByUsernameRequestHandler(repository).Handle(new UserGetByUsernameRequest("nobody"), CancellationToken.None);

		Assert.Null(actual);
	}
}
