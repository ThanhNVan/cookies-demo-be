namespace CookiesDemo.WebApi.Configurations.Cors;

public static class CorsConfiguration
{
    public static void AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", builder =>
            {
                builder.WithOrigins("http://localhost:5173/") // Frontend URL
                       .AllowAnyHeader()
                       .AllowAnyMethod()
                       .AllowCredentials(); // Allow cookies
            });
        });
    }
}
