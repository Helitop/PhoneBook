using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Services;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Коллекция сервисов DI-контейнера
            var services = new ServiceCollection();

            // Singleton:
            // один экземпляр на всё приложение
            services.AddSingleton<IDialogService, DialogService>();

            // Transient:
            // новый экземпляр при каждом запросе
            services.AddTransient<MainViewModel>();

            // Главное окно
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();

                window.DataContext =
                    sp.GetRequiredService<MainViewModel>();

                return window;
            });

            // Создание контейнера
            var provider = services.BuildServiceProvider();

            // Запуск окна
            var mainWindow =
                provider.GetRequiredService<MainWindow>();

            mainWindow.Show();
        }
    }
}