using System.Text.RegularExpressions;
using PhoneBook.ViewModels;

namespace PhoneBook.Models
{
    /// <summary>
    /// MVVM — Model: Представляет бизнес-данные контакта.
    /// Содержит только данные и правила валидации.
    /// Не знает о существовании View или ViewModel.
    /// Наследует ObservableObject, чтобы ViewModel мог отслеживать изменения полей.
    /// </summary>
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        /// <summary>
        /// Конструктор: создаёт контакт с заданными именем и телефоном.
        /// Вызывает Validate() — выбрасывает исключение при некорректных данных.
        /// </summary>
        public Contact(string name, string phone)
        {
            // Присваиваем напрямую в поля, чтобы не вызывать PropertyChanged дважды
            _name = name;
            _phone = phone;

            // Проверяем валидность данных. Если данные некорректны — исключение.
            if (!Validate())
                throw new ArgumentException(
                    "Некорректные данные контакта: имя не может быть пустым, " +
                    "телефон должен соответствовать формату +7XXXXXXXXXX или 9XXXXXXXXX.");
        }

        /// <summary>
        /// MVVM — Model: Имя контакта.
        /// Setter уведомляет подписчиков об изменении через INotifyPropertyChanged.
        /// </summary>
        public string Name
        {
            get => _name;
            set => Set(ref _name, value); // Set из ObservableObject вызывает OnPropertyChanged
        }

        /// <summary>
        /// MVVM — Model: Номер телефона контакта.
        /// Setter уведомляет подписчиков об изменении через INotifyPropertyChanged.
        /// </summary>
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        /// <summary>
        /// Проверяет корректность данных контакта:
        /// — Имя не должно быть пустым или состоять только из пробелов.
        /// — Телефон должен соответствовать формату +7XXXXXXXXXX (11 цифр с кодом страны)
        ///   или 9XXXXXXXXX (10 цифр без кода страны, начинается с 9).
        /// Возвращает true, если данные корректны.
        /// </summary>
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(_name))
                return false;

            // Регулярное выражение:
            // ^\+7\d{10}$  — строго +7 и 10 цифр после
            // ^[89]\d{9}$  — 10 цифр, начинается с 8 или 9 (без кода страны)
            var phoneRegex = new Regex(@"^(\+7\d{10}|[89]\d{9})$");
            return phoneRegex.IsMatch(_phone);
        }
    }
}
