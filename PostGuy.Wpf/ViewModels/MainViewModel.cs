using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using PostGuy.Wpf.Models;
using PostGuy.Wpf.Services;

namespace PostGuy.Wpf.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly string _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

    public string[] ContentTypes { get; } = ["none", "application/json", "application/x-www-form-urlencoded", "multipart/form-data"];
    public string[] Methods { get; } = ["GET", "POST", "PUT", "DELETE", "PATCH"];
    public ObservableCollection<HeaderEntry> Headers { get; } = [];
    public ObservableCollection<FormDataEntry> FormDataRows { get; } = [];
    public ObservableCollection<CollectionNode> Collections { get; } = [];

    private string _method = "GET";
    public string Method { get => _method; set { _method = value; OnPropertyChanged(); } }

    private string _url = "";
    public string Url { get => _url; set { _url = value; OnPropertyChanged(); } }

    private int _contentTypeIndex;
    public int ContentTypeIndex
    {
        get => _contentTypeIndex;
        set { _contentTypeIndex = value; OnPropertyChanged(); UpdateBodyVisibility(); }
    }

    private string _body = "";
    public string Body { get => _body; set { _body = value; OnPropertyChanged(); } }

    private string _respStatus = "Status: --";
    public string RespStatus { get => _respStatus; set { _respStatus = value; OnPropertyChanged(); } }

    private string _respHeaders = "";
    public string RespHeaders { get => _respHeaders; set { _respHeaders = value; OnPropertyChanged(); } }

    private string _respBody = "";
    public string RespBody { get => _respBody; set { _respBody = value; OnPropertyChanged(); } }

    private string _respTime = "";
    public string RespTime { get => _respTime; set { _respTime = value; OnPropertyChanged(); } }

    private string _statusText = "就绪";
    public string StatusText { get => _statusText; set { _statusText = value; OnPropertyChanged(); } }

    private bool _isSending;
    public bool IsSending { get => _isSending; set { _isSending = value; OnPropertyChanged(); } }

    private bool _isDarkMode;
    public bool IsDarkMode { get => _isDarkMode; set { _isDarkMode = value; OnPropertyChanged(); } }

    private bool _showJsonBody;
    public bool ShowJsonBody { get => _showJsonBody; set { _showJsonBody = value; OnPropertyChanged(); } }

    private bool _showUrlEncBody;
    public bool ShowUrlEncBody { get => _showUrlEncBody; set { _showUrlEncBody = value; OnPropertyChanged(); } }

    private bool _showFormBody;
    public bool ShowFormBody { get => _showFormBody; set { _showFormBody = value; OnPropertyChanged(); } }

    private bool _showNoneHint = true;
    public bool ShowNoneHint { get => _showNoneHint; set { _showNoneHint = value; OnPropertyChanged(); } }

    private CollectionNode? _selectedTreeItem;
    public CollectionNode? SelectedTreeItem
    {
        get => _selectedTreeItem;
        set { _selectedTreeItem = value; OnPropertyChanged(); }
    }

    public ICommand SendCommand { get; }
    public ICommand AddHeaderCommand { get; }
    public ICommand RemoveHeaderCommand { get; }
    public ICommand AddFormDataCommand { get; }
    public ICommand RemoveFormDataCommand { get; }
    public ICommand FormatJsonCommand { get; }
    public ICommand ImportCurlCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand NewFolderCommand { get; }
    public ICommand ToggleDarkCommand { get; }
    public ICommand LoadRequestCommand { get; }
    public ICommand DeleteTreeItemCommand { get; }

    public MainViewModel()
    {
        Directory.CreateDirectory(_dataDir);

        SendCommand = new RelayCommand(async _ => await SendRequest());
        AddHeaderCommand = new RelayCommand(_ => Headers.Add(new HeaderEntry()));
        RemoveHeaderCommand = new RelayCommand(p => { if (p is HeaderEntry h) Headers.Remove(h); });
        AddFormDataCommand = new RelayCommand(_ => FormDataRows.Add(new FormDataEntry()));
        RemoveFormDataCommand = new RelayCommand(p => { if (p is FormDataEntry f) FormDataRows.Remove(f); });
        FormatJsonCommand = new RelayCommand(_ => Body = HttpService.FormatJson(Body));
        ImportCurlCommand = new RelayCommand(_ => ImportCurl());
        SaveCommand = new RelayCommand(_ => SaveRequest());
        NewFolderCommand = new RelayCommand(_ => NewFolder());
        ToggleDarkCommand = new RelayCommand(_ => IsDarkMode = !IsDarkMode);
        LoadRequestCommand = new RelayCommand(_ => LoadSelectedRequest());
        DeleteTreeItemCommand = new RelayCommand(_ => DeleteSelectedTreeItem());

        Headers.Add(new HeaderEntry());
        FormDataRows.Add(new FormDataEntry());
        LoadCollections();
    }

    private void UpdateBodyVisibility()
    {
        var ct = ContentTypeIndex >= 0 && ContentTypeIndex < ContentTypes.Length
            ? ContentTypes[ContentTypeIndex] : "none";
        ShowJsonBody = ct == "application/json";
        ShowUrlEncBody = ct == "application/x-www-form-urlencoded";
        ShowFormBody = ct == "multipart/form-data";
        ShowNoneHint = ct == "none";
    }

    private async Task SendRequest()
    {
        var url = Url?.Trim() ?? "";
        if (string.IsNullOrEmpty(url)) { StatusText = "请输入URL"; return; }

        IsSending = true;
        StatusText = "发送中...";
        try
        {
            var ct = ContentTypeIndex >= 0 ? ContentTypes[ContentTypeIndex] : "none";
            var headerDict = Headers
                .Where(h => h.Enabled && !string.IsNullOrWhiteSpace(h.Key))
                .ToDictionary(h => h.Key, h => h.Value);
            var fd = (ct == "application/x-www-form-urlencoded" || ct == "multipart/form-data")
                ? FormDataRows.Where(f => f.Enabled && !string.IsNullOrWhiteSpace(f.Key)).ToList() : null;

            var (status, headers, body, ms) = await HttpService.SendAsync(
                Method, url, headerDict, Body, ct, fd);

            RespStatus = $"Status: {status}";
            RespHeaders = headers;
            RespBody = body;
            RespTime = $"{ms}ms";
            StatusText = $"完成 — {status}";
        }
        catch (OperationCanceledException) { StatusText = "请求超时"; }
        catch (Exception ex) { StatusText = $"错误: {ex.Message}"; }
        finally { IsSending = false; }
    }

    private void ImportCurl()
    {
        var dlg = new Views.ImportCurlDialog { Owner = Application.Current.MainWindow };
        if (dlg.ShowDialog() == true && dlg.Result != null)
        {
            var r = dlg.Result;
            Method = r.Method;
            Url = r.Url;
            Headers.Clear();
            foreach (var (k, v) in r.Headers)
                Headers.Add(new HeaderEntry { Key = k, Value = v });
            if (Headers.Count == 0) Headers.Add(new HeaderEntry());
            if (!string.IsNullOrEmpty(r.Body)) { Body = r.Body; ContentTypeIndex = 1; }
            else { Body = ""; ContentTypeIndex = 0; }
            UpdateBodyVisibility();
            StatusText = "Curl命令已导入";
        }
    }

    private void SaveRequest()
    {
        var dlg = new Views.SaveDialog(_dataDir) { Owner = Application.Current.MainWindow };
        if (dlg.ShowDialog() == true)
        {
            var (collection, name) = dlg.GetResult();
            var dir = Path.Combine(_dataDir, collection);
            Directory.CreateDirectory(dir);
            var data = new RequestData
            {
                Name = name,
                Method = Method,
                Url = Url ?? "",
                Body = Body ?? "",
                BodyContentType = ContentTypeIndex >= 0 ? ContentTypes[ContentTypeIndex] : "none",
                Headers = Headers.Where(h => !string.IsNullOrWhiteSpace(h.Key)).ToList(),
                FormData = FormDataRows.Where(f => !string.IsNullOrWhiteSpace(f.Key)).ToList()
            };
            File.WriteAllText(Path.Combine(dir, name + ".json"),
                JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            StatusText = $"已保存: {collection}/{name}";
            LoadCollections();
        }
    }

    private void NewFolder()
    {
        var name = Microsoft.VisualBasic.Interaction.InputBox("文件夹名称：", "新建文件夹");
        if (string.IsNullOrWhiteSpace(name)) return;
        Directory.CreateDirectory(Path.Combine(_dataDir, name.Trim()));
        LoadCollections();
        StatusText = $"已创建: {name.Trim()}";
    }

    private void LoadSelectedRequest()
    {
        if (SelectedTreeItem?.FilePath == null || !File.Exists(SelectedTreeItem.FilePath)) return;
        try
        {
            var data = JsonSerializer.Deserialize<RequestData>(File.ReadAllText(SelectedTreeItem.FilePath));
            if (data == null) return;
            Method = data.Method;
            Url = data.Url;
            Body = data.Body ?? "";
            Headers.Clear();
            foreach (var h in data.Headers) Headers.Add(h);
            if (Headers.Count == 0) Headers.Add(new HeaderEntry());
            FormDataRows.Clear();
            foreach (var f in data.FormData ?? []) FormDataRows.Add(f);
            if (FormDataRows.Count == 0) FormDataRows.Add(new FormDataEntry());
            ContentTypeIndex = Math.Max(0, Array.IndexOf(ContentTypes, data.BodyContentType));
            UpdateBodyVisibility();
            StatusText = $"已加载: {data.Name}";
        }
        catch (Exception ex) { StatusText = $"加载失败: {ex.Message}"; }
    }

    private void DeleteSelectedTreeItem()
    {
        if (SelectedTreeItem?.FilePath == null) return;
        if (MessageBox.Show($"确定删除 {SelectedTreeItem.Name}？", "确认删除",
            MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        try
        {
            if (File.Exists(SelectedTreeItem.FilePath)) File.Delete(SelectedTreeItem.FilePath);
            else if (Directory.Exists(SelectedTreeItem.FilePath))
                Directory.Delete(SelectedTreeItem.FilePath, true);
            LoadCollections();
            StatusText = "已删除";
        }
        catch (Exception ex) { StatusText = $"删除失败: {ex.Message}"; }
    }

    public void LoadCollections()
    {
        Collections.Clear();
        if (!Directory.Exists(_dataDir)) return;
        foreach (var dir in Directory.GetDirectories(_dataDir).OrderBy(d => d))
        {
            var node = new CollectionNode { Name = Path.GetFileName(dir), FilePath = dir, IsFolder = true };
            foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
                node.Children.Add(new CollectionNode
                {
                    Name = Path.GetFileNameWithoutExtension(file),
                    FilePath = file,
                    IsFolder = false
                });
            Collections.Add(node);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? n = null)
        => PropertyChanged?.Invoke(this, new(n));
}

public class CollectionNode
{
    public string Name { get; set; } = "";
    public string? FilePath { get; set; }
    public bool IsFolder { get; set; }
    public ObservableCollection<CollectionNode> Children { get; } = [];
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _exec;
    private readonly Func<object?, bool>? _canExec;
    public RelayCommand(Action<object?> exec, Func<object?, bool>? canExec = null)
    { _exec = exec; _canExec = canExec; }
    public bool CanExecute(object? p) => _canExec?.Invoke(p) ?? true;
    public void Execute(object? p) => _exec(p);
    public event EventHandler? CanExecuteChanged { add { } remove { } }
}
