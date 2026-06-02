using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly IDbContextFactory<PhoneBookDbChashchin2307e2Context> _contextFactory;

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

        public MainViewModel(IDialogService dialogService, IDbContextFactory<PhoneBookDbChashchin2307e2Context> contextFactory)
        {
            _dialogService = dialogService;
            _contextFactory = contextFactory;
            Contacts = new ObservableCollection<Contact>();

            // Загружаем контакты из БД при запуске (Операция Read)
            LoadContacts();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand(DeleteContact, CanDeleteContact);
            EditCommand = new RelayCommand(EditContact, CanEditContact);
        }

        // Операция Read с использованием локального контекста
        private void LoadContacts()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var list = context.Contacts.ToList();
                    Contacts.Clear();
                    foreach (var contact in list)
                    {
                        Contacts.Add(contact);
                    }
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при загрузке контактов: {ex.Message}");
            }
        }

        // Операция Create с использованием локального контекста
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
                using (var context = _contextFactory.CreateDbContext())
                {
                    context.Contacts.Add(newContact);
                    context.SaveChanges();
                }

                // Добавляем в UI-коллекцию (Id уже заполнен базой данных)
                Contacts.Add(newContact);
                _dialogService.ShowInfo("Контакт успешно добавлен!");

                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (Exception ex)
            {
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

        // Вызов операции редактирования (Update)
        private void EditContact()
        {
            if (SelectedContact == null) return;

            // Передаем копию/отсоединенный контакт и фабрику в окно редактирования
            var editVm = new ContactEditViewModel(SelectedContact, _contextFactory, _dialogService);
            var editWindow = new ContactEditWindow
            {
                DataContext = editVm,
                Owner = System.Windows.Application.Current.MainWindow
            };

            editWindow.ShowDialog();

            // Если изменения были сохранены в БД, обновляем UI-элемент
            if (editVm.IsSaved)
            {
                SelectedContact.Name = editVm.Name;
                SelectedContact.Phone = editVm.Phone;

                // Обновляем коллекцию, чтобы DataGrid перерисовал строку
                int index = Contacts.IndexOf(SelectedContact);
                if (index >= 0)
                {
                    Contacts.RemoveAt(index);
                    Contacts.Insert(index, SelectedContact);
                }
            }
        }

        private bool CanEditContact() => SelectedContact != null;

        // Операция Delete с использованием локального контекста
        private void DeleteContact()
        {
            if (SelectedContact == null) return;

            bool confirmed = _dialogService.ShowConfirmation(
                $"Удалить контакт «{SelectedContact.Name}» из базы?");
            if (!confirmed) return;

            var contactToDelete = SelectedContact;

            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    // Находим контакт по ID в локальном контексте и удаляем его
                    var dbContact = context.Contacts.Find(contactToDelete.Id);
                    if (dbContact != null)
                    {
                        context.Contacts.Remove(dbContact);
                        context.SaveChanges();
                    }
                }

                Contacts.Remove(contactToDelete);
                _dialogService.ShowInfo("Контакт успешно удален.");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при удалении: {ex.Message}");
            }
        }

        private bool CanDeleteContact() => SelectedContact != null;
    }
}