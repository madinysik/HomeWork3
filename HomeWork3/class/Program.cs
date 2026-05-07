using HomeWork3.Interface;
using Microsoft.Extensions.DependencyInjection;
namespace HomeWork3.@class
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
            services.AddSingleton<ILogger, FileLogger>();
            services.AddTransient<EmailService>();
            services.AddTransient<SmsService>();
            services.AddTransient<PushNotificationService>();
            services.AddTransient<MainForm>();

            var provider = services.BuildServiceProvider();
            Application.Run(provider.GetRequiredService<MainForm>());

        }
    }
}
