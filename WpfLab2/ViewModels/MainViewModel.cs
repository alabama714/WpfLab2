using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using CodingSeb.Localization;
using WpfLab2.Models;
using WpfLab2.Infrastructure;
using WpfLab2.Services;

namespace WpfLab2.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly ThemeService _themeService;
    private int _nextId = 10;
    private WorkItem? _clipboardItem;
    private string _selectedTheme = "Светлая";
    private string _selectedLanguage = "Русский";
    private string _selectedFontFamily = "Segoe UI";
    private double _fontSize = 14;
    private WorkItem? _selectedSourceRow;
    private WorkItem? _selectedDestinationRow;
    private string _statusMessage = string.Empty;
    private string _clipboardStatus = string.Empty;

    private string _oneWayText = string.Empty;
    private string _twoWayText = string.Empty;
    private string _oneWayToSourceInput = "";
    private string _oneTimeValue = string.Empty;
    private string _propertyChangedText = string.Empty;
    private string _lostFocusText = string.Empty;
    private string _defaultTriggerText = string.Empty;
    private string _explicitText = string.Empty;

    public MainViewModel(ThemeService themeService)
    {
        _themeService = themeService;
        _selectedTheme = Loc.Tr("Theme.Light");
        _statusMessage = Loc.Tr("Status.Ready");
        _clipboardStatus = Loc.Tr("Status.ClipboardEmpty");
        RefreshLocalizedDemoText();

        AvailableThemes = new ObservableCollection<string>
        {
            Loc.Tr("Theme.Light"), Loc.Tr("Theme.Dark"), Loc.Tr("Theme.HighContrast")
        };
        AvailableLanguages = new ObservableCollection<string>
        {
            "Русский", "English", "Deutsch"
        };
        AvailableFonts = new ObservableCollection<string>
        {
            "Segoe UI", "Arial", "Calibri", "Consolas", "Times New Roman"
        };

        SourceRows = new ObservableCollection<WorkItem>
        {
            new(1, "Кнопка подтверждения", "Button", "Готово", "Обычная кнопка интерфейса"),
            new(2, "Выбор темы", "ComboBox", "Активно", "Раскрывающийся список тем"),
            new(3, "Табличные данные", "DataGrid", "На проверке", "Таблица с редактируемыми строками"),
            new(4, "Индикатор", "ProgressBar", "Готово", "Отображение прогресса")
        };

        DestinationRows = new ObservableCollection<WorkItem>
        {
            new(5, "Демонстрация дерева", "TreeView", "Готово", "Иерархический список"),
            new(6, "Контейнер", "Grid", "Черновик", "Размещение по строкам и столбцам")
        };

        _nextId = SourceRows.Concat(DestinationRows).Max(item => item.Id) + 1;

        AddSourceRowCommand = new RelayCommand(_ => AddSourceRow());
        DeleteSourceRowCommand = new RelayCommand(_ => DeleteSourceRow(), _ => SelectedSourceRow is not null);
        AddDestinationRowCommand = new RelayCommand(_ => AddDestinationRow());
        DeleteDestinationRowCommand = new RelayCommand(_ => DeleteDestinationRow(), _ => SelectedDestinationRow is not null);
        CopySourceCommand = new RelayCommand(_ => CopySource(), _ => SelectedSourceRow is not null);
        PasteToDestinationCommand = new RelayCommand(_ => PasteToDestination(), _ => _clipboardItem is not null);
        CopyDestinationCommand = new RelayCommand(_ => CopyDestination(), _ => SelectedDestinationRow is not null);
        PasteToSourceCommand = new RelayCommand(_ => PasteToSource(), _ => _clipboardItem is not null);

        ChangeOneWaySourceCommand = new RelayCommand(_ =>
            OneWayText = string.Format(Loc.Tr("Demo.SourceChanged"), DateTime.Now.ToString("T")));
        ChangeOneTimeValueCommand = new RelayCommand(_ =>
            OneTimeValue = string.Format(Loc.Tr("Demo.OneTimeChanged"), DateTime.Now.ToString("T")));
        CommitExplicitBindingCommand = new RelayCommand(CommitExplicitBinding, _ => true);
        ResetBindingDemoCommand = new RelayCommand(_ => ResetBindingDemo());
        ExitCommand = new RelayCommand(_ => Application.Current.Shutdown());
        SetLightThemeCommand = new RelayCommand(_ => SelectedTheme = Loc.Tr("Theme.Light"));
        SetDarkThemeCommand = new RelayCommand(_ => SelectedTheme = Loc.Tr("Theme.Dark"));
    }

    public ObservableCollection<string> AvailableThemes { get; }
    public ObservableCollection<string> AvailableLanguages { get; }
    public ObservableCollection<string> AvailableFonts { get; }
    public ObservableCollection<WorkItem> SourceRows { get; }
    public ObservableCollection<WorkItem> DestinationRows { get; }

    public ICommand AddSourceRowCommand { get; }
    public ICommand DeleteSourceRowCommand { get; }
    public ICommand AddDestinationRowCommand { get; }
    public ICommand DeleteDestinationRowCommand { get; }
    public ICommand CopySourceCommand { get; }
    public ICommand PasteToDestinationCommand { get; }
    public ICommand CopyDestinationCommand { get; }
    public ICommand PasteToSourceCommand { get; }
    public ICommand ChangeOneWaySourceCommand { get; }
    public ICommand ChangeOneTimeValueCommand { get; }
    public ICommand CommitExplicitBindingCommand { get; }
    public ICommand ResetBindingDemoCommand { get; }
    public ICommand ExitCommand { get; }
    public ICommand SetLightThemeCommand { get; }
    public ICommand SetDarkThemeCommand { get; }

    public string SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (SetProperty(ref _selectedTheme, value))
            {
                _themeService.ApplyTheme(value);
                StatusMessage = Loc.Tr("Status.Theme").Replace("{0}", value);
            }
        }
    }

    public string SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (!SetProperty(ref _selectedLanguage, value)) return;
            Loc.Instance.CurrentLanguage = value switch
            {
                "English" => "en",
                "Deutsch" => "de",
                _ => "ru"
            };
            var themeIndex = _selectedTheme is "Тёмная" or "Dark" or "Dunkel" ? 1
                : _selectedTheme is "Высокий контраст" or "High contrast" or "Hoher Kontrast" ? 2 : 0;
            AvailableThemes.Clear();
            AvailableThemes.Add(Loc.Tr("Theme.Light"));
            AvailableThemes.Add(Loc.Tr("Theme.Dark"));
            AvailableThemes.Add(Loc.Tr("Theme.HighContrast"));
            _selectedTheme = AvailableThemes[themeIndex];
            OnPropertyChanged(nameof(SelectedTheme));
            _themeService.ApplyTheme(_selectedTheme);
            RefreshLocalizedDemoText();
            StatusMessage = Loc.Tr("Status.Ready");
            ClipboardStatus = Loc.Tr("Status.ClipboardEmpty");
        }
    }

    public string SelectedFontFamily
    {
        get => _selectedFontFamily;
        set => SetProperty(ref _selectedFontFamily, value);
    }

    public double FontSize
    {
        get => _fontSize;
        set => SetProperty(ref _fontSize, value);
    }

    public WorkItem? SelectedSourceRow
    {
        get => _selectedSourceRow;
        set
        {
            if (SetProperty(ref _selectedSourceRow, value))
            {
                RaiseCommandCanExecuteChanged();
            }
        }
    }

    public WorkItem? SelectedDestinationRow
    {
        get => _selectedDestinationRow;
        set
        {
            if (SetProperty(ref _selectedDestinationRow, value))
            {
                RaiseCommandCanExecuteChanged();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string ClipboardStatus
    {
        get => _clipboardStatus;
        set => SetProperty(ref _clipboardStatus, value);
    }

    public string OneWayText
    {
        get => _oneWayText;
        set => SetProperty(ref _oneWayText, value);
    }

    public string TwoWayText
    {
        get => _twoWayText;
        set => SetProperty(ref _twoWayText, value);
    }

    public string OneWayToSourceInput
    {
        get => _oneWayToSourceInput;
        set => SetProperty(ref _oneWayToSourceInput, value);
    }

    public string OneTimeValue
    {
        get => _oneTimeValue;
        set => SetProperty(ref _oneTimeValue, value);
    }

    public string PropertyChangedText
    {
        get => _propertyChangedText;
        set => SetProperty(ref _propertyChangedText, value);
    }

    public string LostFocusText
    {
        get => _lostFocusText;
        set => SetProperty(ref _lostFocusText, value);
    }

    public string DefaultTriggerText
    {
        get => _defaultTriggerText;
        set => SetProperty(ref _defaultTriggerText, value);
    }

    public string ExplicitText
    {
        get => _explicitText;
        set => SetProperty(ref _explicitText, value);
    }

    private void AddSourceRow()
    {
        var item = new WorkItem(_nextId++, Loc.Tr("Table.NewItem"), Loc.Tr("Table.Unspecified"), Loc.Tr("Table.Draft"), Loc.Tr("Table.AddedByUser"));
        SourceRows.Add(item);
        SelectedSourceRow = item;
        StatusMessage = Loc.Tr("Status.SourceAdded");
    }

    private void DeleteSourceRow()
    {
        if (SelectedSourceRow is null) return;
        SourceRows.Remove(SelectedSourceRow);
        SelectedSourceRow = null;
        StatusMessage = Loc.Tr("Status.SourceDeleted");
    }

    private void AddDestinationRow()
    {
        var item = new WorkItem(_nextId++, Loc.Tr("Table.NewItem"), Loc.Tr("Table.Unspecified"), Loc.Tr("Table.Draft"), Loc.Tr("Table.AddedByUser"));
        DestinationRows.Add(item);
        SelectedDestinationRow = item;
        StatusMessage = Loc.Tr("Status.DestinationAdded");
    }

    private void DeleteDestinationRow()
    {
        if (SelectedDestinationRow is null) return;
        DestinationRows.Remove(SelectedDestinationRow);
        SelectedDestinationRow = null;
        StatusMessage = Loc.Tr("Status.DestinationDeleted");
    }

    private void CopySource()
    {
        if (SelectedSourceRow is null) return;
        _clipboardItem = SelectedSourceRow.CopyWithId(SelectedSourceRow.Id);
        ClipboardStatus = Loc.Tr("Status.CopySource").Replace("{0}", _clipboardItem.Name);
        StatusMessage = ClipboardStatus;
        RaiseCommandCanExecuteChanged();
    }

    private void PasteToDestination()
    {
        if (_clipboardItem is null) return;
        var copy = _clipboardItem.CopyWithId(_nextId++);
        DestinationRows.Add(copy);
        SelectedDestinationRow = copy;
        StatusMessage = Loc.Tr("Status.PasteDestination").Replace("{0}", copy.Name);
    }

    private void CopyDestination()
    {
        if (SelectedDestinationRow is null) return;
        _clipboardItem = SelectedDestinationRow.CopyWithId(SelectedDestinationRow.Id);
        ClipboardStatus = Loc.Tr("Status.CopyDestination").Replace("{0}", _clipboardItem.Name);
        StatusMessage = ClipboardStatus;
        RaiseCommandCanExecuteChanged();
    }

    private void PasteToSource()
    {
        if (_clipboardItem is null) return;
        var copy = _clipboardItem.CopyWithId(_nextId++);
        SourceRows.Add(copy);
        SelectedSourceRow = copy;
        StatusMessage = Loc.Tr("Status.PasteSource").Replace("{0}", copy.Name);
    }

    private void CommitExplicitBinding(object? parameter)
    {
        if (parameter is not TextBox textBox) return;

        BindingOperations.GetBindingExpression(textBox, TextBox.TextProperty)?.UpdateSource();
        StatusMessage = Loc.Tr("Status.ManualUpdate");
    }

    private void ResetBindingDemo()
    {
        RefreshLocalizedDemoText();
        StatusMessage = Loc.Tr("Status.Reset");
    }

    private void RefreshLocalizedDemoText()
    {
        OneWayText = Loc.Tr("Demo.OneWay");
        TwoWayText = Loc.Tr("Demo.TwoWay");
        OneWayToSourceInput = string.Empty;
        OneTimeValue = Loc.Tr("Demo.OneTime");
        PropertyChangedText = Loc.Tr("Demo.PropertyChanged");
        LostFocusText = Loc.Tr("Demo.LostFocus");
        DefaultTriggerText = Loc.Tr("Demo.Default");
        ExplicitText = Loc.Tr("Demo.Explicit");
    }

    private void RaiseCommandCanExecuteChanged()
    {
        (DeleteSourceRowCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (CopySourceCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DeleteDestinationRowCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (CopyDestinationCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (PasteToDestinationCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (PasteToSourceCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }
}
