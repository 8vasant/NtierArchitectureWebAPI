using Microsoft.Extensions.DependencyInjection;
using WebAPI.DataAccessLayer.Helper;
using WebAPI.DataAccessLayer.Interfaces;
using WebAPI.DataAccessLayer.Repositories;


namespace WebAPI.DataAccessLayer.DI
{
    public static class DependencyInjectionDAL
    {
        // Extension method for IServiceCollection
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services)
        {
            // Register DbHelper as Scope 
            services.AddScoped<IDbHelper,DbHelper>();

            // Register repositories
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();



            return services;
        }
    }
}
