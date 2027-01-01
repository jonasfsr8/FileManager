using FileManager.Application;
using FileManager.Infrastructure;
using FileManager.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var projectDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

var contentRoot = File.Exists(Path.Combine(projectDirectory, "FileManager.Worker.csproj"))
    ? projectDirectory
    : AppContext.BaseDirectory;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = contentRoot
});

// Local development shares the API connection string.
var apiSettings = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath,
    "..", "FileManager.api", "appsettings.json"));

builder.Configuration.AddJsonFile(apiSettings, optional: true, reloadOnChange: false);
builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
builder.Configuration.AddEnvironmentVariables();

if (args.Length > 0) builder.Configuration.AddCommandLine(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.ContentRootPath);
builder.Services.AddHostedService<Worker>();

await builder.Build().RunAsync();