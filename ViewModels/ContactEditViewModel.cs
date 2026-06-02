using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : ObservableObject
    {
        private readonly IDbContextFactory<PhoneBookDbChashchin2307e2Context> _contextFactory;
        private readonly IDialogService _dialogService;
        private readonly int _contactId;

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

        public bool IsSaved { get; private set; } = false;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(
            Contact contact,
            IDbContextFactory<PhoneBookDbChashchin2307e2Context> contextFactory,
            IDialogService dialogService)
        {
            _contactId = contact.Id;
            _contextFactory = contextFactory;
            _dialogService = dialogService;

            // Заполняем поля текущими значениями контакта (для редактирования в UI)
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

        // Паттерн: НАЙТИ - ИЗМЕНИТЬ - СОХРАНИТЬ (Fetch - Modify - Save)
        private void Save()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    // 1. Fetch (Найти): Загружаем сущность из БД в новом контексте
                    var contactToUpdate = context.Contacts.Find(_contactId);

                    if (contactToUpdate != null)
                    {
                        // 2. Modify (Изменить): Переносим новые данные из UI во вновь полученный объект
                        contactToUpdate.Name = Name;
                        contactToUpdate.Phone = Phone;

                        // 3. Save (Сохранить): Вызываем SaveChanges. EF Core обновит только изменившиеся поля.
                        context.SaveChanges();

                        IsSaved = true;
                        _dialogService.ShowInfo("Контакт успешно обновлен.");
                    }
                    else
                    {
                        _dialogService.ShowError("Не удалось найти контакт в базе данных для обновления.");
                    }
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void Cancel()
        {
            // Поскольку мы работаем с отсоединенной сущностью и свойствами ViewModel,
            // при отмене нам не нужно делать Reload из базы. Просто закрываем окно без сохранения.
            IsSaved = false;
        }
    }
}