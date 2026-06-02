using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.ViewModels;
using System.Windows;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // 1. Регистрируем фабрику DbContext вместо самого контекста
            services.AddDbContextFactory<PhoneBookDbChashchin2307e2Context>(options =>
                options.UseSqlServer("Data Source=DBSRV\\ZH2025;Initial Catalog=PhoneBookDB_Chashchin_2307e2;Integrated Security=True;TrustServerCertificate=True"));

            // 2. Регистрируем сервисы и ViewModel
            services.AddSingleton<IDialogService, DialogService>();
            services.AddTransient<MainViewModel>();

            // 3. Регистрируем главное окно
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainViewModel>();
                return window;
            });

            // 4. Собираем провайдер
            var provider = services.BuildServiceProvider();

            // 5. Запуск
            var mainWindow = provider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}