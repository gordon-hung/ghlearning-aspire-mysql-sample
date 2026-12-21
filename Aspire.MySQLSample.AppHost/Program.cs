var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql");
var mysqldb = mysql.AddDatabase("mysqldb");

var migration = builder.AddDotnetProject("aspire-mysqlsample-app-data-migration", "../Aspire.MySQLSample.AppDataMigration/Aspire.MySQLSample.AppDataMigration.csproj")
	.WithReference(mysqldb)
	.WaitFor(mysqldb)
	// /health only answers after Database.Migrate() has finished, so dependants start on a migrated schema.
	.WithHttpHealthCheck("/health");

var seeding = builder.AddDotnetProject("aspire-mysqlsample-app-data-seeding", "../Aspire.MySQLSample.AppDataSeeding/Aspire.MySQLSample.AppDataSeeding.csproj")
	.WithReference(mysqldb)
	.WithEnvironment("migration-api", migration.GetEndpoint("https"))
	.WithExternalHttpEndpoints()
	.WaitFor(migration)
	.WithHttpHealthCheck("/health");

builder.AddDotnetProject("aspire-mysqlsample-app-restful", "../Aspire.MySQLSample.AppRESTful/Aspire.MySQLSample.AppRESTful.csproj")
	.WithReference(mysqldb)
	.WithEnvironment("seeding-api", seeding.GetEndpoint("https"))
	.WithExternalHttpEndpoints()
	.WaitFor(seeding);

builder.Build().Run();
