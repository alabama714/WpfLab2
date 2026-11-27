using CodingSeb.Localization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using WpfLab2.Services;
using WpfLab2.ViewModels;

namespace WpfLab2;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new ThemeService());
        UpdateRichTextTranslations();
        Loc.Instance.CurrentLanguageChanged += (_, _) => UpdateRichTextTranslations();
    }

    private void UpdateRichTextTranslations()
    {
        //программа получает все абзацы из документа RichTextBox и сохраняет их в массив
        var paragraphs = RichTextDemo.Document.Blocks.OfType<Paragraph>().ToArray();
        if (paragraphs.Length < 2) return;

        if (paragraphs[0].Inlines.FirstInline is Run formattedRun)
            formattedRun.Text = Loc.Tr("Rich.Formatted");
        if (paragraphs[1].Inlines.FirstInline is Run accentRun)
            accentRun.Text = Loc.Tr("Rich.Accent");
    }
}
