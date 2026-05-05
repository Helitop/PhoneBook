using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// MVVM: Базовый класс для всех ViewModel и Model.
    /// Реализует INotifyPropertyChanged — механизм уведомления View
    /// об изменении свойств без прямой ссылки на UI-элементы.
    /// </summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        // Событие, на которое подписывается WPF Data Binding
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вызывает уведомление об изменении свойства.
        /// [CallerMemberName] автоматически подставляет имя вызывающего свойства.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Устанавливает новое значение поля и вызывает OnPropertyChanged,
        /// если значение действительно изменилось. Возвращает true при изменении.
        /// </summary>
        protected bool Set<T>(ref T field, T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
