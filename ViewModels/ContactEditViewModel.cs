using PhoneBook.Models;
using PhoneBook.Services;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    // ViewModel для окна редактирования контакта
    public class ContactEditViewModel : ObservableObject
    {
        private readonly PhoneBookDbChashchin2307e2Context _context;
        private readonly IDialogService _dialogService;

        // Контакт, который редактируем (уже отслеживается контекстом)
        private readonly Contact _contact;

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

        // Флаг: сохранили изменения или отменили
        public bool IsSaved { get; private set; } = false;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(
            Contact contact,
            PhoneBookDbChashchin2307e2Context context,
            IDialogService dialogService)
        {
            _contact = contact;
            _context = context;
            _dialogService = dialogService;

            // Заполняем поля текущими значениями контакта
            Name = contact.Name;
            Phone = contact.Phone;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        private bool CanSave()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            var phoneRegex = new Regex(@"^(\+7\d{10}|[89]\d{9})$");
            return phoneRegex.IsMatch(Phone.Trim());
        }

        private void Save()
        {
            // Объект _contact уже отслеживается контекстом — просто меняем свойства
            _contact.Name = Name;
            _contact.Phone = Phone;

            try
            {
                // EF Core обнаружит изменения и сгенерирует UPDATE
                _context.SaveChanges();
                IsSaved = true;
                _dialogService.ShowInfo("Контакт успешно обновлён.");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void Cancel()
        {
            // Откатываем несохранённые изменения в контексте
            _context.Entry(_contact).Reload();
            IsSaved = false;
        }
    }
}
