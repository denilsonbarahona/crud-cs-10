namespace Course1.Middlewares;

using Microsoft.EntityFrameworkCore;
public static class PersistenceExtension
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services, IConfiguration config
    )
    {
        services.AddDbContext<Data.AppDbContextSQL>(options => options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        return services;
    }
}