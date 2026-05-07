using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PopryzhenokApp.Data;

namespace PopryzhenokApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        ConfigureServices(services);

        using (var serviceProvider = services.BuildServiceProvider())
        {
            var mainForm = serviceProvider.GetRequiredService<MainForm>();
            Application.Run(mainForm);
        }
    }

    private static void ConfigureServices(ServiceCollection services)
    {
        services.AddDbContext<PopryzhenokDbContext>(options =>
            options.UseSqlServer("Server=.;Database=Popryzhenok;Trusted_Connection=True;TrustServerCertificate=True;"));

        services.AddTransient<MainForm>();
    }
}
