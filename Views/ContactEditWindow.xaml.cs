using PhoneBook.ViewModels;
using System.Windows;

namespace PhoneBook.Views
{
    public partial class ContactEditWindow : Window
    {
        public ContactEditWindow()
        {
            InitializeComponent();
        }

        // Кнопка «Сохранить» — закрываем окно после успешного сохранения
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ContactEditViewModel)DataContext;
            if (vm.IsSaved)
                DialogResult = true;
        }

        // Кнопка «Отмена» — просто закрываем окно
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
