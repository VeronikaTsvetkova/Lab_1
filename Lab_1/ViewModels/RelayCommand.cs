using System.Windows.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// Простая реализация ICommand без использования CommunityToolkit
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="RelayCommand"/>
        /// </summary>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Определяет, может ли команда выполняться в текущем состоянии
        /// </summary>
        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        /// <summary>
        /// Выполняет действие, связанное с командой
        /// </summary>
        public void Execute(object? parameter) => _execute();

        /// <summary>
        /// Событие, возникающее при изменении возможности выполнения команды
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Вызывает событие <see cref="CanExecuteChanged"/>, уведомляя о необходимости повторного вызова <see cref="CanExecute"/>
        /// </summary>
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

