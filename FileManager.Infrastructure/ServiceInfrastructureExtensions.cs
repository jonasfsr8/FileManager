using FileManager.Application.Interfaces;
using FileManager.Infrastructure.Context;
using FileManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileManager.Infrastructure;

public static class ServiceInfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, string contentRootPath)
    {
        var connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("ConnectionStrings:SqlServer não configurada.");

        services.AddDbContext<FileDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IFileRepository, FileRepository>();
        services.AddScoped<IJobRepository, JobRepository>();

        var storagePath = configuration["Storage:Path"] ?? "storage";
        services.AddSingleton<IFileStorage>(_ => new LocalFileStorage(Path.Combine(contentRootPath, storagePath)));

        return services;
    }
}