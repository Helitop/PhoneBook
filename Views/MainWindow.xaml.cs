using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    /// <summary>
    /// MVVM — View (Code-Behind): Единственная задача этого файла —
    /// установить DataContext окна на экземпляр MainViewModel.
    /// Никакой бизнес-логики здесь нет — это требование паттерна MVVM.
    /// DataContext является «мостом»: все {Binding ...} в XAML ищут
    /// свойства и команды именно в этом объекте.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Устанавливаем ViewModel как источник данных для всего окна.
            // После этого все Binding-выражения в XAML разрешаются через MainViewModel.
            DataContext = new MainViewModel();
        }
    }
}
