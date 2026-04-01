using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;

// Fallback extension methods to allow the project to build when Swashbuckle
// (AddSwaggerGen, UseSwagger, UseSwaggerUI) is not referenced in the solution.
// These are no-op implementations. If you add the Swashbuckle package later,
// its extension methods will be preferred when their namespace is imported.

namespace Microsoft.Extensions.DependencyInjection
{
    public static class SwaggerServiceCollectionExtensions
    {
        public static IServiceCollection AddSwaggerGen(this IServiceCollection services)
        {
            return services;
        }
    }
}

namespace Microsoft.AspNetCore.Builder
{
    public static class SwaggerApplicationBuilderExtensions
    {
        public static WebApplication UseSwagger(this WebApplication app)
        {
            return app;
        }

        public static WebApplication UseSwaggerUI(this WebApplication app)
        {
            return app;
        }
    }
}
