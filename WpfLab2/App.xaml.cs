using System.Windows;
using System.IO;
using CodingSeb.Localization;
using CodingSeb.Localization.Loaders;

namespace WpfLab2;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        LocalizationLoader.Instance.FileLanguageLoaders.Add(new JsonFileLoader());
        LocalizationLoader.Instance.AddFile(Path.Combine(AppContext.BaseDirectory, "Localization", "WpfLab2.loc.json"));
        Loc.Instance.FallbackLanguage = "ru"; //резервный язык(если не будет перевода, будет русский)
        Loc.Instance.CurrentLanguage = "ru";

        base.OnStartup(e);
        MainWindow = new MainWindow();
        MainWindow.Show();
    }
}
