using System.Configuration;
using System.Windows;
using DevFlow.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace DevFlow_Desktop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly string supabaseUrl;
        private readonly string supabaseAnonKey;

        public App()
        {
            
            supabaseUrl = ConfigurationManager.AppSettings["SupabaseUrl"];
            supabaseAnonKey = ConfigurationManager.AppSettings["SupabasePublishableKey"];
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Set up dependency injection
            var services = new ServiceCollection();
            ConfigureServices(services);

            // ... rest of the startup code
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // Register SupabaseService with the provided url and key
            services.AddSingleton<ISupabaseService>(sp => 
                new SupabaseService(supabaseUrl, supabaseAnonKey));

            // ... register other services
        }
    }
}
