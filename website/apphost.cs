#:package Aspire.Hosting.AppHost@17.0.2
#:package Aspire.Hosting.Dotnet@17.0.2
#:package Aspire.Hosting.EntityFrameworkCore@17.0.2-preview.1.26615.6
#:package Aspire.Hosting.JavaScript@17.0.2
#:package Aspire.Hosting.Keycloak@17.0.2-preview.1.26615.6
#:package Aspire.Hosting.MySql@17.0.2
#:package Aspire.Hosting.Yarp@17.0.2
#pragma warning disable ASPIREPERSISTENCE001

using Aspire.Hosting;
using Aspire.Hosting.Yarp.Transforms;

var builder = DistributedApplication.CreateBuilder(args);

var defaultUsername = builder.AddParameter("admin-username");
var defaultPassword = builder.AddParameter("admin-password", true);

var mysql = builder.AddMySql("database").WithPersistentLifetime().WithPhpMyAdmin().WithDataVolume();
var database = mysql.AddDatabase("fireydb");

var auth = builder
    .AddKeycloak("auth", 8080, defaultUsername, defaultPassword)
    .WithEnvironment("KC_PROXY_HEADERS", "xforwarded")
    .WithEnvironment("KC_HTTP_RELATIVE_PATH", "/auth")
    .WithEnvironment("KC_HOSTNAME_STRICT", "false")
    .WithEnvironment("KC_HTTP_ENABLED", "true");

var backend = builder
    .AddDotnetProject("backend", "../backend")
    .WithReference(database)
    .WithReference(auth)
    .WithPersistentLifetime()
    .WithHttpEndpoint(name: "http");

var migrations = backend
    .AddEFMigrations("migrations")
    .RunDatabaseUpdateOnStart()
    .PublishAsMigrationScript()
    .PublishAsMigrationBundle(publishContainer: true);

var frontend = builder
    .AddNextJsApp("frontend", "../frontend")
    .WithNpm()
    .WithPersistentLifetime()
    .WithHttpEndpoint(name: "http")
    .WithReference(backend.GetEndpoint("http"));

var gateway = builder
    .AddYarp("gateway")
    .WithHttpEndpoint(port: 8000, name: "http")
    .WithExternalHttpEndpoints()
    .WithConfiguration(options =>
    {
        options.AddRoute("/api/{**catch-all}", backend).WithTransformPathRemovePrefix("/api");
        options.AddRoute("/auth/{**catch-all}", auth).WithTransformXForwarded();
        options.AddRoute(frontend).WithTransformUseOriginalHostHeader();
    });

builder.Build().Run();
