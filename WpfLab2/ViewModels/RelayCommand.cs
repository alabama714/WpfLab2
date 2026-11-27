using System;
using System.Windows.Input;

namespace WpfLab2.ViewModels;

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;//действие при выполнении команды 
    private readonly Predicate<object?>? _canExecute;//условие можно ли выполнить проверку; bool

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }   

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
