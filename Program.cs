using Microsoft.Extensions.Configuration;

namespace InventoryManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Build configuration from appsettings.json
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
              .AddJsonFile("appsettings.json", optional: false)

                .Build();

            Application.Run(new frmMain(config));
        }
    }
}