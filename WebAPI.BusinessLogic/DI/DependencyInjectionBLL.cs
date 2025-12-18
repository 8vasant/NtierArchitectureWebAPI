using Microsoft.Extensions.DependencyInjection;
using WebAPI.BusinessLogicLayer.Interfaces;
using WebAPI.BusinessLogicLayer.Services;

namespace WebAPI.BusinessLogicLayer.DI
{
    public static class DependencyInjectionBLL
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {

            // Register Services
            services.AddScoped<IEmployeeService, EmployeeService>();
            return services;
        }
    }
}
