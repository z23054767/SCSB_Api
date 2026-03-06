using Microsoft.Extensions.DependencyInjection;
using SCSB_Api.Services;
using TD1_Abstractions.Interfaces;

namespace SCSB_Api.DependencyInjection;

/// <summary>
/// SCSB API 註冊
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 註冊 SCSB API
    /// </summary>
    public static IServiceCollection AddScsbApi(this IServiceCollection services)
    {
        services.AddScoped<ISystemService, SystemService>();

        return services;
    }
}