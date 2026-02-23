using ConsoleApp1;
using Microsoft.Extensions.DependencyInjection;
internal class Program
{
    private static void Main(string[] args)
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<ILogger, ConsoleLogger>();
        services.AddTransient<IUserInterface, FileUserInterface>();
        services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
        services.AddTransient<ITaskService, TaskService>();
        services.AddTransient<App>();
        using (var provider = services.BuildServiceProvider())
        {
            var app = provider.GetRequiredService<App>();
            app.Run();
        }
    }

}
