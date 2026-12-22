using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Aspire.MySQLSample.AppData.UnitTest;

/// <summary>
/// Hosts the real startup pipeline in memory. The connection string points at an unresolvable host, the OTLP exporter is
/// off, and the caller replaces every client that would leave the process.
/// </summary>
public sealed class IsolatedAppFactory<TEntryPoint>(Action<IServiceCollection> configureServices) : WebApplicationFactory<TEntryPoint>
	where TEntryPoint : class
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment("Development")
			.UseSetting("OTEL_EXPORTER_OTLP_ENDPOINT", string.Empty)
			.UseSetting("ConnectionStrings:mysqldb", "Server=mysql.invalid;Database=tests")
			// Without a version the integration would connect to detect it.
			.UseSetting("Aspire:Pomelo:EntityFrameworkCore:MySql:ServerVersion", "9.0.0-mysql")
			.ConfigureTestServices(configureServices);
}
