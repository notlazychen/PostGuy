using System.IO;
using System.Windows;

namespace PostGuy.Wpf.Views;

public partial class SaveDialog : Window
{
    private readonly string _dataDir;

    public SaveDialog(string dataDir)
    {
        InitializeComponent();
        _dataDir = dataDir;
        Loaded += (_, _) =>
        {
            if (Directory.Exists(_dataDir))
                foreach (var d in Directory.GetDirectories(_dataDir).OrderBy(d => d))
                    CollectionCombo.Items.Add(Path.GetFileName(d));
        };
    }

    public (string collection, string name) GetResult()
        => (CollectionCombo.Text?.Trim() ?? "", NameInput.Text?.Trim() ?? "");

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CollectionCombo.Text) ||
            string.IsNullOrWhiteSpace(NameInput.Text))
        { MessageBox.Show("集合和名称不能为空"); return; }
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
