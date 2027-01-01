using FileManager.Application.Interfaces;
using FileManager.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FileManager.Application;

public static class ServiceApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IJobProcessor, JobProcessor>();

        return services;
    }
}