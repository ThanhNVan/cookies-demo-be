using CookiesDemo.WebApi.Configurations.ApiVersioning;
using CookiesDemo.WebApi.Configurations.Auth;
using CookiesDemo.WebApi.Configurations.Cors;
using Microsoft.Extensions.Options;
namespace CookiesDemo.WebApi;


public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddApiVersioningConfiguration();
        builder.Services.AddCookieAuthentication();
        builder.Services.AddCorsPolicy();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(option =>
            {
                // The first endpoint listed here becomes the default view in Swagger UI
                option.SwaggerEndpoint("/swagger/v1/swagger.json", "My API - v1");
                option.SwaggerEndpoint("/swagger/v2/swagger.json", "My API - v2");
            });
        }
        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseCors("AllowFrontend");
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseCookiePolicy();
        app.MapControllers();

        app.Run();
    }
}
