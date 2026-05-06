using Microsoft.Extensions.DependencyInjection;
using laba9modules.Services;
using laba9modules.ViewModels;
using System;
using System.Windows;

namespace laba9modules
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            IServiceCollection services = new ServiceCollection();

            // Singleton - создается один раз на весь жизненный цикл приложения
            services.AddSingleton<IDialogService, DialogService>();

            // Transient - новый экземпляр при каждом запросе
            services.AddTransient<MainViewModel>();

            // Регистрация окна
            services.AddSingleton<MainWindow>(s => new MainWindow()
            {
                // Убираем жесткую привязку в XAML и задаем DataContext здесь
                DataContext = s.GetRequiredService<MainViewModel>()
            });

            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }
    }
}
