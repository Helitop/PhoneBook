using PhoneBook.Models;
using PhoneBook.Services;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// MVVM — ViewModel: Центральное звено паттерна.
    /// Связывает Model (Contact) и View (MainWindow.xaml).
    /// Предоставляет View свойства для привязки (Binding) и команды (ICommand).
    /// НЕ содержит прямых ссылок на UI-элементы — это обеспечивает тестируемость.
    /// </summary>
    
    public class MainViewModel : ObservableObject
    {
        // ── Коллекция контактов ────────────────────────────────────────────────────
        /// <summary>
        /// MVVM: ObservableCollection автоматически уведомляет DataGrid/ListView
        /// о добавлении и удалении элементов через интерфейс INotifyCollectionChanged.
        /// </summary>
        public ObservableCollection<Contact> Contacts { get; }
        private readonly IDialogService _dialogService;

        // ── Свойства для полей ввода ───────────────────────────────────────────────
        private string _name = string.Empty;

        /// <summary>
        /// Привязывается к TextBox «Имя» в View.
        /// При изменении значения View автоматически обновляет это свойство (TwoWay binding).
        /// </summary>
        public string Name
        {
            get => _name;
            set => Set(ref _name, value); // Set вызывает OnPropertyChanged → View перерисовывается
        }

        private string _phone = string.Empty;

        /// <summary>Привязывается к TextBox «Телефон» в View.</summary>
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        // ── Выбранный контакт ──────────────────────────────────────────────────────
        private Contact? _selectedContact;

        /// <summary>
        /// Привязывается к SelectedItem у DataGrid.
        /// Когда пользователь кликает строку — DataGrid обновляет это свойство.
        /// DeleteCommand проверяет его в CanDeleteContact().
        /// </summary>
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        // ── Строка валидационного сообщения ────────────────────────────────────────
        private string _validationMessage = string.Empty;

        /// <summary>
        /// Отображает пользователю подсказку об ошибке валидации.
        /// Привязывается к TextBlock в View.
        /// </summary>
        public string ValidationMessage
        {
            get => _validationMessage;
            set => Set(ref _validationMessage, value);
        }

        // ── Команды ────────────────────────────────────────────────────────────────
        /// <summary>
        /// MVVM: Команда без параметра. Привязывается к кнопке «Добавить».
        /// View не вызывает методы ViewModel напрямую — только через ICommand.
        /// </summary>
        public ICommand AddCommand { get; }

        /// <summary>
        /// MVVM: Команда с параметром (выбранный контакт передаётся через CommandParameter).
        /// Привязывается к кнопке «Удалить».
        /// </summary>
        public ICommand DeleteCommand { get; }

        // ── Конструктор ────────────────────────────────────────────────────────────
        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;

            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(
                AddContact,
                CanAddContact);

            DeleteCommand = new RelayCommand(
                DeleteContact,
                CanDeleteContact);
        }

        // ── Логика команд ──────────────────────────────────────────────────────────

        /// <summary>
        /// Добавляет новый контакт в коллекцию.
        /// Вызывается только если CanAddContact() == true.
        /// </summary>
        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning(
                    "Контакт с таким номером уже существует!");

                return;
            }

            Contacts.Add(new Contact(Name, Phone));

            _dialogService.ShowInfo(
                "Контакт успешно добавлен!");

            Name = string.Empty;
            Phone = string.Empty;
        }

        /// <summary>
        /// Возвращает true, если поля Name и Phone заполнены и телефон валиден.
        /// WPF проверяет это автоматически через CommandManager.RequerySuggested.
        /// </summary>
        private bool CanAddContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            // Предварительная проверка формата телефона (до создания Contact)
            var phoneRegex = new Regex(@"^(\+7\d{10}|[89]\d{9})$");
            return phoneRegex.IsMatch(Phone.Trim());
        }

        /// <summary>
        /// Удаляет выбранный в DataGrid контакт из коллекции.
        /// ObservableCollection автоматически обновит список в UI.
        /// </summary>
        private void DeleteContact()
        {
            if (SelectedContact == null)
                return;

            bool confirmed = _dialogService.ShowConfirmation(
                $"Удалить контакт {SelectedContact.Name}?");

            if (!confirmed)
                return;

            Contacts.Remove(SelectedContact);
        }

        /// <summary>
        /// Возвращает true, если в DataGrid выбрана строка.
        /// Управляет доступностью кнопки «Удалить».
        /// </summary>
        private bool CanDeleteContact()
        {
            return SelectedContact != null;
        }
    }
}
