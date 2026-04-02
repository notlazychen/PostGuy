using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MaterialDesignThemes.Wpf;
using PostGuy.Wpf.Services;
using PostGuy.Wpf.ViewModels;

namespace PostGuy.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new MainViewModel();
            DataContext = _vm;
            _vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(_vm.IsDarkMode))
                    ApplyTheme(_vm.IsDarkMode);
            };
            Loaded += (s, e) => ApplyTheme(false);
            DragEnter += (_, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effects = DragDropEffects.Copy;
            };
            Drop += OnDrop;
        }

        private void ApplyTheme(bool isDark)
        {
            var paletteHelper = new PaletteHelper();
            var theme = paletteHelper.GetTheme();
            theme.SetBaseTheme(isDark ? BaseTheme.Dark : BaseTheme.Light);
            paletteHelper.SetTheme(theme);
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
            return;
            var file = files[0];
            try
            {
                var ext = Path.GetExtension(file).ToLowerInvariant();
                var content = File.ReadAllText(file);
                if (ext == ".txt")
                {
                    var result = Services.CurlParser.Parse(content);
                    _vm.Method = result.Method;
                    _vm.Url = result.Url;
                    _vm.Body = result.Body;
                    _vm.ContentTypeIndex = string.IsNullOrEmpty(result.Body) ? 0 : 1;
                    _vm.StatusText = $"已导入curl: {Path.GetFileName(file)}";
                }
                else if (ext == ".json")
                {
                    _vm.StatusText = $"已导入: {Path.GetFileName(file)}";
                }
            }
            catch (Exception ex) { _vm.StatusText = $"导入失败: {ex.Message}"; }
        }

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is CollectionNode node)
                _vm.SelectedTreeItem = node;
        }

        private void TreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _vm.LoadRequestCommand.Execute(null);
        }
    }
}
