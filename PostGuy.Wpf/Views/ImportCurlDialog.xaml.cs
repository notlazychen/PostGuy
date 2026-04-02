using System.Windows;
using PostGuy.Wpf.Services;

namespace PostGuy.Wpf.Views;

public partial class ImportCurlDialog : Window
{
    public CurlResult? Result { get; private set; }

    public ImportCurlDialog()
    {
        InitializeComponent();
        CurlInput.Focus();
    }

    private void Parse_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Result = CurlParser.Parse(CurlInput.Text ?? "");
            if (string.IsNullOrEmpty(Result.Url))
            { MessageBox.Show("未能解析出URL", "解析错误"); return; }
            DialogResult = true;
        }
        catch (Exception ex)
        { MessageBox.Show($"解析失败: {ex.Message}", "错误"); }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    { DialogResult = false; }
}
