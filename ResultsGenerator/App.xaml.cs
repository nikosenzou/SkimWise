using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ResultsGenerator.Services;
using System.IO;

namespace ResultsGenerator
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IGoogleVisionService GoogleVisionService { get; private set; }
        public static ITemplateService TemplateService { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize services
            GoogleVisionService = new GoogleVisionService();
            TemplateService = new TemplateService();

            // Try to load Google credentials from default location
            var defaultCredentialsPath = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
                "ResultsGenerator",
                "google-credentials.json");

            if (File.Exists(defaultCredentialsPath))
            {
                try
                {
                    GoogleVisionService.ConfigureCredentials(defaultCredentialsPath);
                }
                catch (System.Exception)
                {
                    // Failed to load credentials, user will need to configure them manually
                }
            }

            // Create necessary directories
            var appDataPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            var resultsFolderPath = Path.Combine(appDataPath, "ResultsGenerator");
            
            if (!Directory.Exists(resultsFolderPath))
            {
                Directory.CreateDirectory(resultsFolderPath);
            }
        }
    }
}
