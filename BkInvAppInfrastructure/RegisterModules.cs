using Microsoft.Extensions.DependencyInjection;
using BkInvAppCore.Interfaces;
using BkInvAppInfrastructure.Services;

namespace BkInvAppInfrastructure;

public static class RegisterModules
{
    public static void Register(IServiceCollection services)
    {
        services.AddScoped<IBkInvAppService, BkInvAppService>();
    }
}
