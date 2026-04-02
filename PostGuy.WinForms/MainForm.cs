using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using PostGuy.WinForms.Components;
using PostGuy.WinForms.Models;
using PostGuy.WinForms.Services;
using Panel = System.Windows.Forms.Panel;

namespace PostGuy.WinForms;

public partial class MainForm : Form
{
    private readonly string _dataDir;
    private bool _isDarkMode = false;

    #region Tab state

    private class TabState
    {
        public string Method = "GET";
        public string Url = "";
        public string BodyContentType = "none";
        public string Body = "";
        public List<(bool Enabled, string Key, string Value)> Headers = [];
        public List<FormDataEntry> FormData = [];
        public string? FilePath;
        public string TabTitle = "<新建>";
        public string RespStatusText = "Status: --";
        public string RespHeaders = "";
        public string RespBody = "";
    }

    private readonly List<TabState> _tabs = [];
    private readonly List<BorderPanel> _tabButtons = [];
    private TabState _currentTab = null!;

    #endregion

    private static readonly string[] ContentTypes = ["none", "application/json", "application/x-www-form-urlencoded", "multipart/form-data"];
    private static readonly string[] Methods = ["GET", "POST", "PUT", "DELETE", "PATCH"];

    private TreeNode? _selectedTreeNode;

    public MainForm()
    {
        InitializeComponent();

        _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        Directory.CreateDirectory(_dataDir);

        Shown += (_, _) => { };

        SetupTables();
        SetupEvents();

        LoadCollections();
        AddNewTab();
    }

    #region Theme

    private void ApplyTheme(bool dark)
    {
        var bg = dark ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
        var fg = dark ? Color.White : SystemColors.ControlText;
        var inputBg = dark ? Color.FromArgb(45, 45, 45) : SystemColors.Window;
        ApplyThemeRecursive(this, bg, fg, inputBg);
    }

    private void ApplyThemeRecursive(Control control, Color bg, Color fg, Color inputBg)
    {
        if (control is TextBox or RichTextBox or ComboBox or DataGridView or TreeView)
            control.BackColor = inputBg;
        else
            control.BackColor = bg;
        control.ForeColor = fg;
        foreach (Control child in control.Controls)
            ApplyThemeRecursive(child, bg, fg, inputBg);
    }

    #endregion

    #region Table & Event setup

    private void SetupTables()
    {
        // ── Headers grid ──
        headersGrid.AutoGenerateColumns = false;
        headersGrid.AllowUserToAddRows = true;
        headersGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        headersGrid.Columns.AddRange(
            new DataGridViewCheckBoxColumn { Name = "colEnabled", HeaderText = "✓", Width = 40, TrueValue = true, FalseValue = false },
            new DataGridViewTextBoxColumn { Name = "colKey", HeaderText = "Key", Width = 200 },
            new DataGridViewTextBoxColumn { Name = "colValue", HeaderText = "Value", Width = 300 },
            new DataGridViewButtonColumn { Name = "colDelete", HeaderText = "", Text = "×", UseColumnTextForButtonValue = true, Width = 40 }
        );
        headersGrid.CellContentClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var colName = headersGrid.Columns[e.ColumnIndex].Name;
            if (colName == "colEnabled")
                headersGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            else if (colName == "colDelete" && !headersGrid.Rows[e.RowIndex].IsNewRow)
                headersGrid.Rows.RemoveAt(e.RowIndex);
        };

        // ── URL-encoded grid ──
        urlEncodedGrid.AutoGenerateColumns = false;
        urlEncodedGrid.AllowUserToAddRows = true;
        urlEncodedGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        urlEncodedGrid.Columns.AddRange(
            new DataGridViewCheckBoxColumn { Name = "colUrlEnabled", HeaderText = "✓", Width = 40, TrueValue = true, FalseValue = false },
            new DataGridViewTextBoxColumn { Name = "colUrlKey", HeaderText = "Key", Width = 200 },
            new DataGridViewTextBoxColumn { Name = "colUrlValue", HeaderText = "Value", Width = 300 },
            new DataGridViewButtonColumn { Name = "colUrlDelete", HeaderText = "", Text = "×", UseColumnTextForButtonValue = true, Width = 40 }
        );
        urlEncodedGrid.CellContentClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var colName = urlEncodedGrid.Columns[e.ColumnIndex].Name;
            if (colName == "colUrlEnabled")
                urlEncodedGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            else if (colName == "colUrlDelete" && !urlEncodedGrid.Rows[e.RowIndex].IsNewRow)
                urlEncodedGrid.Rows.RemoveAt(e.RowIndex);
        };

        // ── Form-data grid ──
        formDataGrid.AutoGenerateColumns = false;
        formDataGrid.AllowUserToAddRows = true;
        formDataGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        formDataGrid.Columns.AddRange(
            new DataGridViewCheckBoxColumn { Name = "colFdEnabled", HeaderText = "✓", Width = 35, TrueValue = true, FalseValue = false },
            new DataGridViewTextBoxColumn { Name = "colFdKey", HeaderText = "Key", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "colFdValue", HeaderText = "Value", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "colFdType", HeaderText = "Type", Width = 60 },
            new DataGridViewTextBoxColumn { Name = "colFdFilePath", HeaderText = "FilePath", Width = 160 },
            new DataGridViewButtonColumn { Name = "colFdBrowse", HeaderText = "", Text = "...", UseColumnTextForButtonValue = true, Width = 40 },
            new DataGridViewButtonColumn { Name = "colFdDelete", HeaderText = "", Text = "×", UseColumnTextForButtonValue = true, Width = 40 }
        );
        formDataGrid.CellContentClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var colName = formDataGrid.Columns[e.ColumnIndex].Name;
            if (colName == "colFdEnabled")
                formDataGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            else if (colName == "colFdDelete" && !formDataGrid.Rows[e.RowIndex].IsNewRow)
                formDataGrid.Rows.RemoveAt(e.RowIndex);
            else if (colName == "colFdBrowse" && !formDataGrid.Rows[e.RowIndex].IsNewRow)
            {
                using var dlg = new OpenFileDialog { Title = "选择文件" };
                if (dlg.ShowDialog() == DialogResult.OK)
                    formDataGrid.Rows[e.RowIndex].Cells["colFdFilePath"].Value = dlg.FileName;
            }
        };
    }

    private void SetupEvents()
    {
        // Dark mode toggle
        menuItemDarkMode.Click += (_, _) =>
        {
            _isDarkMode = !_isDarkMode;
            ApplyTheme(_isDarkMode);
        };

        // Toolbar
        menuItemNew.Click += btnNew_Click;
        menuItemImportCurl.Click += btnImportCurl_Click;

        // Save bar
        btnSave.Click += btnSave_Click;
        btnSaveArrow.Click += (_, _) => ShowSaveDialog();
        btnClear.Click += btnClear_Click;

        // Send
        btnSend.Click += btnSend_Click;

        // Content type changed
        contentTypeSelect.SelectedIndexChanged += (_, _) =>
        {
            var idx = contentTypeSelect.SelectedIndex;
            var ct = idx >= 0 && idx < ContentTypes.Length ? ContentTypes[idx] : "none";
            UpdateBodyVisibility(ct);
        };

        // Format JSON
        btnFormatJson.Click += btnFormatJson_Click;

        // Add row buttons
        btnAddUrlEncoded.Click += (_, _) => urlEncodedGrid.Rows.Add(true, "", "");
        btnAddFormData.Click += (_, _) => formDataGrid.Rows.Add(true, "", "", "text", "");

        // Response toggle
        responseToggle.Click += (_, _) =>
        {
            responseContent.Visible = !responseContent.Visible;
            responseToggle.Text = responseContent.Visible ? "▼ Response" : "▶ Response";
        };

        // Tree events
        crownTreeView.DoubleClick += Tree_DoubleClick;
        crownTreeView.AfterSelect += Tree_AfterSelect;
        crownTreeView.MouseDown += Tree_MouseDown;

        // Tree context menu
        var treeContextMenu = new ContextMenuStrip();
        var menuNewFolder = new ToolStripMenuItem { Text = "新建文件夹" };
        var menuNewRequest = new ToolStripMenuItem { Text = "新建请求" };
        var menuDelete = new ToolStripMenuItem { Text = "删除" };
        var menuRename = new ToolStripMenuItem { Text = "重命名" };
        treeContextMenu.Items.AddRange(new ToolStripItem[] { menuNewFolder, menuNewRequest, menuDelete, menuRename });
        crownTreeView.ContextMenuStrip = treeContextMenu;

        menuNewFolder.Click += (_, _) => MenuNewFolder();
        menuNewRequest.Click += (_, _) => MenuNewRequest();
        menuDelete.Click += (_, _) => MenuDelete();
        menuRename.Click += (_, _) => MenuRename();

        // Drag-drop
        DragEnter += MainForm_DragEnter;
        DragDrop += MainForm_DragDrop;
    }

    #endregion

    // ================================================================
    // Tab management
    // ================================================================

    private void AddNewTab()
    {
        var state = new TabState();
        _tabs.Add(state);

        var tabBtn = new BorderPanel
        {
            Height = 32,
            Width = 140,
            Margin = new Padding(2, 3, 2, 3),
            BackColor = Color.Transparent,
            BorderStyle = BorderStyle.None,
        };

        // Close button on the RIGHT
        var tabClose = new Button
        {
            Text = "×",
            Size = new Size(24, 24),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(tabBtn.Width - 28, 4),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 9f),
        };
        tabClose.FlatAppearance.BorderSize = 0;
        tabClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 200, 200);
        tabClose.Click += (_, _) => CloseTab(state);

        // Label takes remaining space (leave room for close button)
        var tabLabel = new Label
        {
            Text = state.TabTitle,
            Location = new Point(4, 4),
            Size = new Size(tabBtn.Width - 40, 24),
            TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true,
        };
        tabLabel.Click += (_, _) => SwitchToTab(state);

        tabBtn.Controls.Add(tabClose);
        tabBtn.Controls.Add(tabLabel);
        requestTabBar.Controls.Add(tabBtn);
        _tabButtons.Add(tabBtn);

        SwitchToTab(state);
    }

    private void SwitchToTab(TabState target)
    {
        if (_currentTab != null && _currentTab != target) SaveCurrentTabState();
        _currentTab = target;
        LoadTabState(target);

        var idx = _tabs.IndexOf(target);
        HighlightActiveTab(idx);
    }

    private void SaveCurrentTabState()
    {
        var s = _currentTab;
        s.Method = methodSelect.Text ?? "GET";
        s.Url = urlInput.Text ?? "";
        s.BodyContentType = GetSelectedContentType();
        s.Body = bodyInput.Text ?? "";
        s.Headers = GetHeadersList();
        s.FormData = GetActiveFormData();
        s.TabTitle = s.FilePath != null
            ? Path.GetFileNameWithoutExtension(s.FilePath)
            : "<新建>";
        s.RespStatusText = statusLabelResp.Text ?? "";
        s.RespHeaders = respHeadersInput.Text ?? "";
        s.RespBody = respBodyInput.Text ?? "";
    }

    private void LoadTabState(TabState s)
    {
        var mIdx = Array.IndexOf(Methods, s.Method);
        if (mIdx >= 0) methodSelect.SelectedIndex = mIdx;

        urlInput.Text = s.Url;
        SetHeadersToGrid(s.Headers);

        var ctIdx = Array.IndexOf(ContentTypes, s.BodyContentType);
        contentTypeSelect.SelectedIndex = ctIdx >= 0 ? ctIdx : 0;
        UpdateBodyVisibility(ctIdx >= 0 ? s.BodyContentType : "none");

        bodyInput.Text = s.Body;
        LoadFormDataToGrids(s.FormData, s.BodyContentType);

        lblSavePath.Text = s.FilePath != null
            ? $"📂 {Path.GetDirectoryName(s.FilePath)?.Replace(_dataDir, "data")} / {Path.GetFileNameWithoutExtension(s.FilePath)}"
            : "";
        contentTabs.SelectedIndex = 1;

        statusLabelResp.Text = s.RespStatusText;
        respHeadersInput.Text = s.RespHeaders;
        respBodyInput.Text = s.RespBody;
        AutoSizeTextBoxToContent(respHeadersInput);
        AutoSizeTextBoxToContent(respBodyInput);

        UpdateTabTitle();
    }

    private void CloseTab(TabState tab)
    {
        if (_tabs.Count <= 1)
        {
            btnClear_Click(null, EventArgs.Empty);
            return;
        }

        var idx = _tabs.IndexOf(tab);
        _tabs.Remove(tab);

        if (idx >= 0 && idx < _tabButtons.Count)
        {
            requestTabBar.Controls.RemoveAt(idx);
            _tabButtons.RemoveAt(idx);
        }

        if (_currentTab == tab)
        {
            var newIdx = Math.Min(idx, _tabs.Count - 1);
            _currentTab = _tabs[newIdx];
            LoadTabState(_tabs[newIdx]);
            HighlightActiveTab(newIdx);
        }
    }

    private void UpdateTabTitle()
    {
        var idx = _tabs.IndexOf(_currentTab);
        if (idx >= 0 && idx < _tabButtons.Count)
        {
            var label = _tabButtons[idx].Controls.OfType<Label>().FirstOrDefault();
            if (label != null) label.Text = _currentTab.TabTitle;
        }
    }

    private void HighlightActiveTab(int activeIdx)
    {
        for (int i = 0; i < _tabButtons.Count; i++)
        {
            var isActive = i == activeIdx;
            var tabBtn = _tabButtons[i];

            // Active: white background (like a browser tab), inactive: light gray
            //tabBtn.BackColor = isActive
            //    ? Color.White
            //    : Color.FromArgb(225, 225, 225);

            var label = tabBtn.Controls.OfType<Label>().FirstOrDefault();
            if (label != null)
            {
                label.ForeColor = isActive ? Color.FromArgb(0, 90, 180) : Color.FromArgb(100, 100, 100);
                label.Font = new Font("Segoe UI", 9f, isActive ? FontStyle.Bold : FontStyle.Regular);
            }

            var closeBtn = tabBtn.Controls.OfType<Button>().FirstOrDefault();
            if (closeBtn != null)
            {
                closeBtn.ForeColor = isActive ? Color.FromArgb(0, 90, 180) : Color.FromArgb(150, 150, 150);
                closeBtn.FlatAppearance.MouseOverBackColor = isActive
                    ? Color.FromArgb(230, 230, 230)
                    : Color.FromArgb(255, 220, 220);
            }
            tabBtn.DrawBottom = isActive ? true: false;

            tabBtn.Invalidate(); // Trigger repaint for the border
        }
    }

    private void btnNew_Click(object? sender, EventArgs e) => AddNewTab();

    // ================================================================
    // Send request
    // ================================================================

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        var url = (urlInput.Text ?? "").Trim();
        if (string.IsNullOrEmpty(url)) { statusLabel.Text = "请输入URL"; return; }

        var method = methodSelect.Text ?? "GET";
        var headers = GetHeadersDict(true);
        var bodyContentType = GetSelectedContentType();
        var body = bodyContentType == "application/json" ? (bodyInput.Text ?? "") : "";
        var formData = GetActiveFormData(true);

        statusLabel.Text = "发送中...";
        btnSend.Enabled = false;

        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(100));
            var (statusCode, respHeaders, respBody) = await HttpService.SendAsync(
                method, url, headers, body, bodyContentType, formData, cts.Token);

            statusLabelResp.Text = $"Status: {statusCode}";
            respHeadersInput.Text = respHeaders;
            respBodyInput.Text = respBody;
            AutoSizeTextBoxToContent(respHeadersInput);
            AutoSizeTextBoxToContent(respBodyInput);
            statusLabel.Text = $"完成 — {statusCode}";
        }
        catch (OperationCanceledException) { statusLabel.Text = "请求超时"; }
        catch (Exception ex) { statusLabel.Text = $"错误: {ex.Message}"; }
        finally { btnSend.Enabled = true; }
    }

    // ================================================================
    // Curl import
    // ================================================================

    private void btnImportCurl_Click(object? sender, EventArgs e)
    {
        using var dialog = new Forms.ImportCurlDialog();
        if (dialog.ShowDialog(this) == DialogResult.OK && dialog.ParsedResult != null)
        {
            var r = dialog.ParsedResult;
            PopulateEditorFromCurl(r.Method, r.Url, r.Headers, r.Body);
            statusLabel.Text = "Curl命令已导入";
        }
    }

    private void PopulateEditorFromCurl(string method, string url, Dictionary<string, string> headers, string body)
    {
        var mIdx = Array.IndexOf(Methods, method);
        if (mIdx >= 0) methodSelect.SelectedIndex = mIdx;

        urlInput.Text = url;
        SetHeadersToGrid(headers.Select(h => (true, h.Key, h.Value)).ToList());
        bodyInput.Text = body;

        var ct = headers.FirstOrDefault(h =>
            h.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)).Value ?? "";

        string contentType;
        if (ct.Contains("application/json"))
            contentType = "application/json";
        else if (ct.Contains("application/x-www-form-urlencoded"))
            contentType = "application/x-www-form-urlencoded";
        else if (ct.Contains("multipart/form-data"))
            contentType = "multipart/form-data";
        else if (!string.IsNullOrEmpty(body))
            contentType = "application/json";
        else
            contentType = "none";

        var ctIdx = Array.IndexOf(ContentTypes, contentType);
        contentTypeSelect.SelectedIndex = ctIdx >= 0 ? ctIdx : 0;
        UpdateBodyVisibility(contentType);

        _currentTab.FilePath = null;
        lblSavePath.Text = "";
        _currentTab.TabTitle = "<新建>";
        UpdateTabTitle();
    }

    // ================================================================
    // Clear
    // ================================================================

    private void btnClear_Click(object? sender, EventArgs e)
    {
        methodSelect.SelectedIndex = 0;
        urlInput.Text = "";
        headersGrid.Rows.Clear();
        contentTypeSelect.SelectedIndex = 0;
        UpdateBodyVisibility("none");
        bodyInput.Text = "";
        urlEncodedGrid.Rows.Clear();
        formDataGrid.Rows.Clear();
        statusLabelResp.Text = "Status: --";
        respHeadersInput.Text = "";
        respBodyInput.Text = "";
        AutoSizeTextBoxToContent(respHeadersInput);
        AutoSizeTextBoxToContent(respBodyInput);
        _currentTab.FilePath = null;
        _currentTab.TabTitle = "<新建>";
        lblSavePath.Text = "";
        UpdateTabTitle();
        statusLabel.Text = "已清除";
    }

    // ================================================================
    // Save / Save As
    // ================================================================

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_currentTab.FilePath != null)
        {
            SaveRequestToFile(_currentTab.FilePath);
            statusLabel.Text = $"已保存: {Path.GetFileName(_currentTab.FilePath)}";
        }
        else
        {
            ShowSaveDialog();
        }
    }

    private void ShowSaveDialog()
    {
        using var form = new Form
        {
            Text = "保存请求",
            Size = new Size(400, 210),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            Padding = new Padding(8)
        };

        var lblCollection = new Label { Text = "集合：", Dock = DockStyle.Top, Height = 28, Padding = new Padding(8, 6, 0, 0) };
        var collectionSelect = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        if (Directory.Exists(_dataDir))
            foreach (var d in Directory.GetDirectories(_dataDir).OrderBy(d => d))
                collectionSelect.Items.Add(Path.GetFileName(d));

        var lblName = new Label { Text = "名称：", Dock = DockStyle.Top, Height = 28, Padding = new Padding(8, 6, 0, 0) };
        var nameInput = new TextBox
        {
            Dock = DockStyle.Top,
            Text = _currentTab.TabTitle == "<新建>" ? "" : _currentTab.TabTitle
        };

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(8) };
        var okBtn = new Button { Text = "保存", Size = new Size(80, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        okBtn.Location = new Point(panel.Width - 180, 8);
        okBtn.BackColor = SystemColors.Highlight;
        okBtn.ForeColor = Color.White;
        okBtn.FlatStyle = FlatStyle.Flat;
        var cancelBtn = new Button { Text = "取消", Size = new Size(80, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        cancelBtn.Location = new Point(panel.Width - 90, 8);
        cancelBtn.FlatStyle = FlatStyle.Flat;
        cancelBtn.FlatAppearance.BorderSize = 0;
        cancelBtn.Click += (_, _) => { form.DialogResult = DialogResult.Cancel; form.Close(); };
        okBtn.Click += (_, _) => { form.DialogResult = DialogResult.OK; };

        panel.Controls.Add(cancelBtn);
        panel.Controls.Add(okBtn);

        form.Controls.Add(nameInput);
        form.Controls.Add(lblName);
        form.Controls.Add(collectionSelect);
        form.Controls.Add(lblCollection);
        form.Controls.Add(panel);

        if (form.ShowDialog(this) != DialogResult.OK) return;

        var collection = collectionSelect.Text?.Trim() ?? "";
        var name = nameInput.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(collection) || string.IsNullOrEmpty(name))
        {
            statusLabel.Text = "集合和名称不能为空";
            return;
        }

        var dir = Path.Combine(_dataDir, collection);
        Directory.CreateDirectory(dir);
        var filePath = Path.Combine(dir, name + ".json");
        SaveRequestToFile(filePath);
        _currentTab.FilePath = filePath;
        _currentTab.TabTitle = name;
        lblSavePath.Text = $"📂 data/{collection} / {name}";
        UpdateTabTitle();
        LoadCollections();
        statusLabel.Text = $"已保存: {collection}/{name}";
    }

    private void SaveRequestToFile(string filePath)
    {
        var headersList = GetHeadersList();
        var data = new RequestData
        {
            Name = Path.GetFileNameWithoutExtension(filePath),
            Method = methodSelect.Text ?? "GET",
            Url = urlInput.Text ?? "",
            Headers = headersList.Select(h => new HeaderEntry { Enabled = h.Enabled, Key = h.Key, Value = h.Value }).ToList(),
            Body = bodyInput.Text ?? "",
            BodyContentType = GetSelectedContentType(),
            FormData = GetActiveFormData()
        };
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    // ================================================================
    // Headers helpers
    // ================================================================

    private List<(bool Enabled, string Key, string Value)> GetHeadersList(bool onlyEnabled = false)
    {
        var list = new List<(bool, string, string)>();
        foreach (DataGridViewRow row in headersGrid.Rows)
        {
            if (row.IsNewRow) continue;
            var enabled = Convert.ToBoolean(row.Cells["colEnabled"].Value ?? true);
            var key = row.Cells["colKey"].Value?.ToString() ?? "";
            if (onlyEnabled && !enabled) continue;
            if (!string.IsNullOrEmpty(key))
                list.Add((enabled, key, row.Cells["colValue"].Value?.ToString() ?? ""));
        }
        return list;
    }

    private Dictionary<string, string> GetHeadersDict(bool onlyEnabled = false)
    {
        var dict = new Dictionary<string, string>();
        foreach (var (enabled, key, value) in GetHeadersList(onlyEnabled))
            dict[key] = value;
        return dict;
    }

    private void SetHeadersToGrid(List<(bool Enabled, string Key, string Value)> headers)
    {
        headersGrid.Rows.Clear();
        foreach (var (enabled, key, value) in headers)
            headersGrid.Rows.Add(enabled, key, value);
    }

    // ================================================================
    // Body mode switching
    // ================================================================

    private string GetSelectedContentType()
    {
        var idx = contentTypeSelect.SelectedIndex;
        return idx >= 0 && idx < ContentTypes.Length ? ContentTypes[idx] : "none";
    }

    private void UpdateBodyVisibility(string contentType)
    {
        bodyInput.Visible = contentType == "application/json";
        urlEncodedGrid.Visible = contentType == "application/x-www-form-urlencoded";
        urlEncToolbar.Visible = contentType == "application/x-www-form-urlencoded";
        formDataGrid.Visible = contentType == "multipart/form-data";
        fdToolbar.Visible = contentType == "multipart/form-data";
        btnFormatJson.Visible = contentType == "application/json";
    }

    private void btnFormatJson_Click(object? sender, EventArgs e)
    {
        try
        {
            var json = (bodyInput.Text ?? "").Trim();
            if (string.IsNullOrEmpty(json)) return;
            var doc = JsonDocument.Parse(json);
            bodyInput.Text = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (JsonException ex)
        {
            MessageBox.Show($"JSON格式错误: {ex.Message}", "格式化失败",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ================================================================
    // FormData helpers
    // ================================================================

    private List<FormDataEntry> GetActiveFormData(bool onlyEnabled = false)
    {
        var ct = GetSelectedContentType();

        if (ct == "application/x-www-form-urlencoded")
        {
            var list = new List<FormDataEntry>();
            foreach (DataGridViewRow row in urlEncodedGrid.Rows)
            {
                if (row.IsNewRow) continue;
                var enabled = Convert.ToBoolean(row.Cells["colUrlEnabled"].Value ?? true);
                if (onlyEnabled && !enabled) continue;
                var key = row.Cells["colUrlKey"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(key))
                    list.Add(new FormDataEntry { Enabled = enabled, Key = key, Value = row.Cells["colUrlValue"].Value?.ToString() ?? "" });
            }
            return list;
        }

        if (ct == "multipart/form-data")
        {
            var list = new List<FormDataEntry>();
            foreach (DataGridViewRow row in formDataGrid.Rows)
            {
                if (row.IsNewRow) continue;
                var enabled = Convert.ToBoolean(row.Cells["colFdEnabled"].Value ?? true);
                if (onlyEnabled && !enabled) continue;
                var key = row.Cells["colFdKey"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(key))
                    list.Add(new FormDataEntry
                    {
                        Enabled = enabled,
                        Key = key,
                        Value = row.Cells["colFdValue"].Value?.ToString() ?? "",
                        Type = row.Cells["colFdType"].Value?.ToString() ?? "text",
                        FilePath = row.Cells["colFdFilePath"].Value?.ToString() ?? ""
                    });
            }
            return list;
        }

        return [];
    }

    private void LoadFormDataToGrids(List<FormDataEntry> entries, string contentType)
    {
        urlEncodedGrid.Rows.Clear();
        formDataGrid.Rows.Clear();

        if (contentType == "application/x-www-form-urlencoded")
        {
            foreach (var entry in entries)
                urlEncodedGrid.Rows.Add(entry.Enabled, entry.Key, entry.Value);
        }
        else if (contentType == "multipart/form-data")
        {
            foreach (var entry in entries)
                formDataGrid.Rows.Add(entry.Enabled, entry.Key, entry.Value, entry.Type, entry.FilePath);
        }
    }

    // ================================================================
    // Tree - Collections
    // ================================================================

    private void LoadCollections()
    {
        crownTreeView.Nodes.Clear();
        if (Directory.Exists(_dataDir))
        {
            foreach (var dir in Directory.GetDirectories(_dataDir).OrderBy(d => d))
            {
                var rootNode = new TreeNode(Path.GetFileName(dir));
                rootNode.Tag = dir;
                foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
                {
                    var childNode = new TreeNode(Path.GetFileNameWithoutExtension(file));
                    childNode.Tag = file;
                    rootNode.Nodes.Add(childNode);
                }
                rootNode.Expand();
                crownTreeView.Nodes.Add(rootNode);
            }
        }
    }

    private void Tree_DoubleClick(object? sender, EventArgs e)
    {
        if (_selectedTreeNode?.Tag is not string path) return;
        if (!File.Exists(path)) return;
        try
        {
            var json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<RequestData>(json);
            if (data == null) return;
            LoadRequestData(data, path);
            statusLabel.Text = $"已加载: {data.Name}";
        }
        catch (Exception ex) { statusLabel.Text = $"加载失败: {ex.Message}"; }
    }

    private void Tree_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        _selectedTreeNode = e.Node;
    }

    private void Tree_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
        {
            var hitNode = crownTreeView.GetNodeAt(e.X, e.Y);
            if (hitNode != null)
            {
                _selectedTreeNode = hitNode;
                crownTreeView.SelectedNode = hitNode;
            }

            var isFolder = _selectedTreeNode?.Tag is string tag && Directory.Exists(tag);
            var isFile = _selectedTreeNode?.Tag is string tag2 && File.Exists(tag2);

            if (crownTreeView.ContextMenuStrip is ContextMenuStrip menu)
            {
                menu.Items[1].Enabled = isFolder;       // 新建请求
                menu.Items[2].Enabled = isFolder || isFile; // 删除
                menu.Items[3].Enabled = isFolder || isFile; // 重命名
                menu.Show(crownTreeView, e.Location);
            }
        }
    }

    private void MenuNewFolder()
    {
        var name = PromptForInput("新建文件夹", "文件夹名称：");
        if (string.IsNullOrEmpty(name)) return;
        Directory.CreateDirectory(Path.Combine(_dataDir, name));
        LoadCollections();
        statusLabel.Text = $"已创建文件夹: {name}";
    }

    private void MenuNewRequest()
    {
        if (_selectedTreeNode?.Tag is not string dirPath || !Directory.Exists(dirPath)) return;
        var name = PromptForInput("新建请求", "请求名称：");
        if (string.IsNullOrEmpty(name)) return;
        var filePath = Path.Combine(dirPath, name + ".json");
        SaveRequestToFile(filePath);
        _currentTab.FilePath = filePath;
        _currentTab.TabTitle = name;
        lblSavePath.Text = $"📂 {Path.GetDirectoryName(filePath)?.Replace(_dataDir, "data")} / {name}";
        UpdateTabTitle();
        LoadCollections();
        statusLabel.Text = $"已保存: {name}";
    }

    private void MenuDelete()
    {
        if (_selectedTreeNode?.Tag is not string path) return;
        if (MessageBox.Show($"确定删除 {Path.GetFileName(path)}？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
            else if (File.Exists(path)) File.Delete(path);
            if (_currentTab.FilePath == path)
            {
                _currentTab.FilePath = null;
                _currentTab.TabTitle = "<新建>";
                lblSavePath.Text = "";
                UpdateTabTitle();
            }
            LoadCollections();
            statusLabel.Text = "已删除";
        }
        catch (Exception ex) { statusLabel.Text = $"删除失败: {ex.Message}"; }
    }

    private void MenuRename()
    {
        if (_selectedTreeNode?.Tag is not string path) return;
        var oldName = Path.GetFileNameWithoutExtension(path);
        var newName = PromptForInput("重命名", "新名称：", oldName);
        if (string.IsNullOrEmpty(newName) || newName == oldName) return;
        try
        {
            string newPath;
            if (Directory.Exists(path))
            {
                newPath = Path.Combine(Path.GetDirectoryName(path)!, newName);
                Directory.Move(path, newPath);
            }
            else
            {
                newPath = Path.Combine(Path.GetDirectoryName(path)!, newName + ".json");
                File.Move(path, newPath);
            }
            if (_currentTab.FilePath == path)
            {
                _currentTab.FilePath = newPath;
                _currentTab.TabTitle = newName;
                lblSavePath.Text = $"📂 {Path.GetDirectoryName(newPath)?.Replace(_dataDir, "data")} / {newName}";
                UpdateTabTitle();
            }
            LoadCollections();
            statusLabel.Text = "已重命名";
        }
        catch (Exception ex) { statusLabel.Text = $"重命名失败: {ex.Message}"; }
    }

    private void LoadRequestData(RequestData data, string? filePath)
    {
        var mIdx = Array.IndexOf(Methods, data.Method);
        if (mIdx >= 0) methodSelect.SelectedIndex = mIdx;

        urlInput.Text = data.Url;
        SetHeadersToGrid(data.Headers.Select(h => (h.Enabled, h.Key, h.Value)).ToList());

        var ctIdx = Array.IndexOf(ContentTypes, string.IsNullOrEmpty(data.BodyContentType) ? "none" : data.BodyContentType);
        contentTypeSelect.SelectedIndex = ctIdx >= 0 ? ctIdx : 0;
        bodyInput.Text = data.Body;

        var ct = ctIdx >= 0 ? ContentTypes[ctIdx] : "none";
        UpdateBodyVisibility(ct);
        LoadFormDataToGrids(data.FormData ?? [], ct);

        _currentTab.FilePath = filePath;
        _currentTab.TabTitle = data.Name;
        lblSavePath.Text = filePath != null
            ? $"📂 {Path.GetDirectoryName(filePath)?.Replace(_dataDir, "data")} / {data.Name}"
            : "";
        UpdateTabTitle();
    }

    // ================================================================
    // File Drag-and-Drop
    // ================================================================

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            e.Effect = DragDropEffects.Copy;
    }

    private void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) != true) return;
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0) return;
        var file = files[0];
        try
        {
            var ext = Path.GetExtension(file).ToLowerInvariant();
            var content = File.ReadAllText(file);
            if (ext == ".txt")
            {
                var result = CurlParser.Parse(content);
                PopulateEditorFromCurl(result.Method, result.Url, result.Headers, result.Body);
                statusLabel.Text = $"已导入curl: {Path.GetFileName(file)}";
            }
            else if (ext == ".json")
            {
                var data = JsonSerializer.Deserialize<RequestData>(content);
                if (data != null)
                {
                    LoadRequestData(data, null);
                    statusLabel.Text = $"已导入JSON: {Path.GetFileName(file)}";
                }
            }
        }
        catch (Exception ex) { statusLabel.Text = $"导入失败: {ex.Message}"; }
    }

    // ================================================================
    // Helpers
    // ================================================================

    private void AutoSizeTextBoxToContent(TextBox textBox, int maxHeight = 600)
    {
        if (string.IsNullOrEmpty(textBox.Text))
        {
            textBox.Height = 30;
            return;
        }
        var lineCount = textBox.Lines.Length;
        var lineHeight = TextRenderer.MeasureText("Ay", textBox.Font).Height + 2;
        var needed = Math.Min(lineCount * lineHeight + 8, maxHeight);
        textBox.Height = Math.Max(needed, 30);
    }

    private void AutoSizeTextBoxToContent(RichTextBox textBox, int maxHeight = 600)
    {
        if (string.IsNullOrEmpty(textBox.Text))
        {
            textBox.Height = 30;
            return;
        }
        var lineCount = textBox.Lines.Length;
        var lineHeight = TextRenderer.MeasureText("Ay", textBox.Font).Height + 2;
        var needed = Math.Min(lineCount * lineHeight + 8, maxHeight);
        textBox.Height = Math.Max(needed, 30);
    }

    private string? PromptForInput(string title, string label, string defaultValue = "")
    {
        using var form = new Form
        {
            Text = title,
            Size = new Size(380, 150),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };
        var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 30, Padding = new Padding(8, 6, 0, 0) };
        var txt = new TextBox { Text = defaultValue, Dock = DockStyle.Top };
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(8) };
        var okBtn = new Button { Text = "确定", Size = new Size(80, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        okBtn.Location = new Point(form.ClientSize.Width - 180, 8);
        okBtn.BackColor = SystemColors.Highlight;
        okBtn.ForeColor = Color.White;
        okBtn.FlatStyle = FlatStyle.Flat;
        var cancelBtn = new Button { Text = "取消", Size = new Size(80, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        cancelBtn.Location = new Point(form.ClientSize.Width - 90, 8);
        cancelBtn.FlatStyle = FlatStyle.Flat;
        cancelBtn.FlatAppearance.BorderSize = 0;
        cancelBtn.Click += (_, _) => { form.DialogResult = DialogResult.Cancel; form.Close(); };
        okBtn.Click += (_, _) => { form.DialogResult = DialogResult.OK; };
        panel.Controls.Add(cancelBtn);
        panel.Controls.Add(okBtn);
        form.Controls.Add(txt);
        form.Controls.Add(lbl);
        form.Controls.Add(panel);
        return form.ShowDialog(this) == DialogResult.OK ? txt.Text?.Trim() : null;
    }
}

public class PassThroughTextBox : TextBox
{
    private const int WM_MOUSEWHEEL = 0x020A;
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_MOUSEWHEEL && Parent != null)
        {
            var container = (ScrollableControl?)Parent;
            while (container != null && !container.AutoScroll)
                container = container.Parent as ScrollableControl;
            if (container != null)
            {
                var pt = PointToScreen(new Point(m.LParam.ToInt32()));
                var containerPt = container.PointToClient(pt);
                var m2 = Message.Create(container.Handle, m.Msg, m.WParam,
                    (IntPtr)((containerPt.Y << 16) | (containerPt.X & 0xFFFF)));
                base.WndProc(ref m2);
                return;
            }
        }
        base.WndProc(ref m);
    }
}

public class PassThroughRichTextBox : RichTextBox
{
    private const int WM_MOUSEWHEEL = 0x020A;
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_MOUSEWHEEL && Parent != null)
        {
            var container = (ScrollableControl?)Parent;
            while (container != null && !container.AutoScroll)
                container = container.Parent as ScrollableControl;
            if (container != null)
            {
                var pt = PointToScreen(new Point(m.LParam.ToInt32()));
                var containerPt = container.PointToClient(pt);
                var m2 = Message.Create(container.Handle, m.Msg, m.WParam,
                    (IntPtr)((containerPt.Y << 16) | (containerPt.X & 0xFFFF)));
                base.WndProc(ref m2);
                return;
            }
        }
        base.WndProc(ref m);
    }
}
