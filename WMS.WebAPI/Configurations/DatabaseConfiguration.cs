using WMS.DAL.DataAccess.EF;
using Microsoft.EntityFrameworkCore;

namespace WMS.WebAPI.Configurations
{
    public static class DatabaseConfiguration
    {
        public static IServiceCollection RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<WarehouseContext>(options =>
            {
                options.UseMySql(configuration.GetConnectionString("db"), 
                    new MySqlServerVersion(new Version(8, 0, 21)));
            });
            return services;
        }
    }
}