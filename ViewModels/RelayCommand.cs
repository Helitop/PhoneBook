using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// MVVM: Реализация ICommand без параметра.
    /// Позволяет ViewModel предоставлять команды View через Data Binding,
    /// не создавая прямой зависимости от UI-элементов.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <param name="execute">Метод, выполняемый командой.</param>
        /// <param name="canExecute">Предикат доступности команды (необязателен).</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Возвращает true, если команда доступна для выполнения.
        /// WPF автоматически вызывает этот метод для управления IsEnabled кнопок.
        /// </summary>
        public bool CanExecute(object? parameter = null)
            => _canExecute?.Invoke() ?? true;

        /// <summary>Выполняет команду, если она доступна.</summary>
        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
                _execute.Invoke();
        }

        /// <summary>
        /// CommandManager.RequerySuggested — событие WPF, которое автоматически
        /// переспрашивает CanExecute при любом изменении в UI (фокус, ввод и т.д.).
        /// Это обеспечивает актуальное состояние кнопок без ручного вызова.
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }

    /// <summary>
    /// MVVM: Реализация ICommand с параметром типа object.
    /// Используется для команд, которым View передаёт аргумент (например, выбранный элемент).
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
            => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
                _execute.Invoke(parameter);
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
