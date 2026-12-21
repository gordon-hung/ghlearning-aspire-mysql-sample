var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql");
var mysqldb = mysql.AddDatabase("mysqldb");

var migration = builder.AddDotnetProject("aspire-mysqlsample-app-data-migration", "../Aspire.MySQLSample.AppDataMigration/Aspire.MySQLSample.AppDataMigration.csproj")
	.WithReference(mysqldb);

var seeding = builder.AddDotnetProject("aspire-mysqlsample-app-data-seeding", "../Aspire.MySQLSample.AppDataSeeding/Aspire.MySQLSample.AppDataSeeding.csproj")
	.WithReference(mysqldb)
	.WithEnvironment("migration-api", migration.GetEndpoint("https"))
	.WithExternalHttpEndpoints();

builder.AddDotnetProject("aspire-mysqlsample-app-restful", "../Aspire.MySQLSample.AppRESTful/Aspire.MySQLSample.AppRESTful.csproj")
	.WithReference(mysqldb)
	.WithEnvironment("seeding-api", seeding.GetEndpoint("https"))
	.WithExternalHttpEndpoints();

builder.Build().Run();
