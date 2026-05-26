using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.Views;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly PhoneBookDbChashchin2307e2Context _context;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }

        public MainViewModel(IDialogService dialogService, PhoneBookDbChashchin2307e2Context context)
        {
            _dialogService = dialogService;
            _context = context;

            // Загружаем контакты из БД при запуске (операция Read)
            Contacts = new ObservableCollection<Contact>(_context.Contacts.ToList());

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand(DeleteContact, CanDeleteContact);
            EditCommand = new RelayCommand(EditContact, CanEditContact);
        }

        // Операция Create
        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                return;
            }

            var newContact = new Contact { Name = Name, Phone = Phone };

            try
            {
                // Помечаем объект как Added и сохраняем (генерируется INSERT)
                _context.Contacts.Add(newContact);
                _context.SaveChanges();

                // Обновляем коллекцию UI
                Contacts.Add(newContact);
                _dialogService.ShowInfo("Контакт успешно добавлен!");

                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (Exception ex)
            {
                // Если ошибка — откатываем добавление из контекста
                _context.Contacts.Remove(newContact);
                _dialogService.ShowError($"Ошибка при добавлении: {ex.Message}");
            }
        }

        private bool CanAddContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            var phoneRegex = new Regex(@"^(\+7\d{10}|[89]\d{9})$");
            return phoneRegex.IsMatch(Phone.Trim());
        }

        // Операция Update — открываем окно редактирования
        private void EditContact()
        {
            if (SelectedContact == null) return;

            // Передаём контакт и контекст в ViewModel окна редактирования
            var editVm = new ContactEditViewModel(SelectedContact, _context, _dialogService);
            var editWindow = new ContactEditWindow
            {
                DataContext = editVm,
                Owner = System.Windows.Application.Current.MainWindow
            };

            editWindow.ShowDialog();

            // Если сохранили — DataGrid обновится сам, т.к. Contact это тот же объект
            // Но чтобы DataGrid перерисовал строку, обновим коллекцию
            if (editVm.IsSaved)
            {
                int index = Contacts.IndexOf(SelectedContact);
                if (index >= 0)
                {
                    Contacts.RemoveAt(index);
                    Contacts.Insert(index, SelectedContact);
                }
            }
        }

        private bool CanEditContact() => SelectedContact != null;

        // Операция Delete
        private void DeleteContact()
        {
            if (SelectedContact == null) return;

            bool confirmed = _dialogService.ShowConfirmation(
                $"Удалить контакт «{SelectedContact.Name}» из базы?");
            if (!confirmed) return;

            var contactToDelete = SelectedContact;

            try
            {
                // Помечаем объект как Deleted и сохраняем (генерируется DELETE)
                _context.Contacts.Remove(contactToDelete);
                _context.SaveChanges();

                // Обновляем коллекцию UI
                Contacts.Remove(contactToDelete);
            }
            catch (Exception ex)
            {
                // Откатываем пометку на удаление
                _context.Entry(contactToDelete).State = Microsoft.EntityFrameworkCore.EntityState.Unchanged;
                _dialogService.ShowError($"Ошибка при удалении: {ex.Message}");
            }
        }

        private bool CanDeleteContact() => SelectedContact != null;
    }
}
