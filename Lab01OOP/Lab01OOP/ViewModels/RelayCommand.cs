using System;
using System.Windows.Input;

namespace Lab01OOP.ViewModels
{
    public class RelayCommand : ICommand // Обёртка над интерфейсом ICommand
    {
        private readonly Action<object> _execute; // Что сделать при клике
        private readonly Predicate<object> _canExecute; // Можно ли кликнуть

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}