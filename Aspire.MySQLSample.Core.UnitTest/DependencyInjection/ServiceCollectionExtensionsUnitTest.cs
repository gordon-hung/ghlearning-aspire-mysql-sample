using Aspire.MySQLSample.Core.ApplicationServices;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace Aspire.MySQLSample.Core.UnitTest.DependencyInjection;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddMySQLSampleCore_RegistersMediatorAndHandlers()
	{
		var services = new ServiceCollection().AddMySQLSampleCore();

		Assert.Contains(services, d => d.ServiceType == typeof(IMediator));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserAddRequest, string>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByUsernameRequest, UserInfoResponse?>));
	}
}
