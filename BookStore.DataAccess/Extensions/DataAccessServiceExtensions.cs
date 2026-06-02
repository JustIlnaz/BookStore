using BookStore.Core.Abstractions;
using BookStore.DataAccess.Data;
using BookStore.DataAccess.Repositories;
using BookStore.DataAccess.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.DataAccess.Extensions;

public static class DataAccessServiceExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BookStoreDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(nameof(BookStoreDbContext)));
        });

        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICacheService, CacheService>();

        return services;
    }
}
