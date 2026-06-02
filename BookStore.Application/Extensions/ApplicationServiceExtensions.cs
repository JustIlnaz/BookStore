using BookStore.Application.Services;
using BookStore.Core.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBooksService, BooksService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<IJwtProvider, JwtProvider>();

        return services;
    }
}
