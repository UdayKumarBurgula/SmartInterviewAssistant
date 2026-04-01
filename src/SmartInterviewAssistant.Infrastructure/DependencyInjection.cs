using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartInterviewAssistant.Application.Interfaces;
using SmartInterviewAssistant.Application.Services;
using SmartInterviewAssistant.Infrastructure.AI;
using SmartInterviewAssistant.Infrastructure.Options;
using SmartInterviewAssistant.Infrastructure.Persistence;

namespace SmartInterviewAssistant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        OpenRouterOptions options = new();
        configuration.GetSection(OpenRouterOptions.SectionName).Bind(options);

        services.AddSingleton(options);
        services.AddHttpClient<IAIService, OpenRouterService>(client =>
        {
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(90);
        });

        services.AddSingleton<ISessionRepository, InMemorySessionRepository>();
        services.AddScoped<IInterviewOrchestrator, InterviewOrchestrator>();

        return services;
    }
}
