using Microsoft.Extensions.DependencyInjection;

namespace BlazingBlog.Application;
/* instead of registering the services in the presentation layer, its registered in the application layer
   without needing a program.cs inside Application, this is a nicer approach for clean architecture and clear separation
   encapsulates the dependency injection setup in the application layer. */
public static class DependencyInjection
{
    // extend the functionality of IServiceCollection (registers services/builder.Services uses underneath in program.cs). this indicates an extension method.
    // builder.Services.AddApplication();
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            // scans the assembly for handlers and auto registers them
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });
        // services.AddScoped<IArticleService, ArticleService>(); - scoped: new instance added for each request.
        return services;
    }
}