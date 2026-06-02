using Asp.Versioning;

namespace CookiesDemo.WebApi.Configurations.ApiVersioning;

public static class ApiVersioningConfiguration
{
    public static void AddApiVersioningConfiguration(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;

            // Adds 'api-supported-versions' to the response header
            options.ReportApiVersions = true;

            // Explicitly configure the API to read the version from the URL path segment
            options.ApiVersionReader = new UrlSegmentApiVersionReader();

            options.ApiVersionReader = ApiVersionReader.Combine(
                 new QueryStringApiVersionReader("api-version"),   // ?api-version=1.0
                 new HeaderApiVersionReader("x-api-version"),       // Header: x-api-version:1.0
                 new UrlSegmentApiVersionReader()
            );
        });
    }
}
