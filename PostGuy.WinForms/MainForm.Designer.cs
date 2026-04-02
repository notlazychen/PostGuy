using System.Drawing;
using System.Windows.Forms;
using Panel = System.Windows.Forms.Panel;
using TabPage = System.Windows.Forms.TabPage;

namespace PostGuy.WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            menuStrip = new MenuStrip();
            menuItemFile = new ToolStripMenuItem();
            menuItemNew = new ToolStripMenuItem();
            menuItemImportCurl = new ToolStripMenuItem();
            menuItemView = new ToolStripMenuItem();
            menuItemDarkMode = new ToolStripMenuItem();
            statusBar = new Panel();
            statusLabel = new Label();
            splitContainer = new SplitContainer();
            crownTreeView = new TreeView();
            rightPanel = new Panel();
            responseContainer = new Panel();
            responseContent = new Panel();
            respBodyInput = new PassThroughRichTextBox();
            respBodyLabel = new Label();
            respHeadersInput = new PassThroughTextBox();
            respHeadersLabel = new Label();
            statusLabelResp = new Label();
            responseToggle = new Button();
            contentTabs = new TabControl();
            headersTabPage = new TabPage();
            headersPanel = new Panel();
            headersGrid = new DataGridView();
            bodyTabPage = new TabPage();
            bodyPanel = new Panel();
            bodyContentPanel = new Panel();
            formDataGrid = new DataGridView();
            fdToolbar = new Panel();
            btnAddFormData = new Button();
            urlEncodedGrid = new DataGridView();
            urlEncToolbar = new Panel();
            btnAddUrlEncoded = new Button();
            bodyInput = new RichTextBox();
            bodyToolbar = new Panel();
            btnFormatJson = new Button();
            contentTypeSelect = new ComboBox();
            bodyLabel = new Label();
            methodUrlPanel = new Panel();
            urlInput = new TextBox();
            btnSend = new Button();
            methodSelect = new ComboBox();
            savePanel = new Panel();
            btnClear = new Button();
            btnSaveArrow = new Button();
            btnSave = new Button();
            lblSavePath = new Label();
            requestTabBar = new FlowLayoutPanel();
            menuStrip.SuspendLayout();
            statusBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            rightPanel.SuspendLayout();
            responseContainer.SuspendLayout();
            responseContent.SuspendLayout();
            contentTabs.SuspendLayout();
            headersTabPage.SuspendLayout();
            headersPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)headersGrid).BeginInit();
            bodyTabPage.SuspendLayout();
            bodyPanel.SuspendLayout();
            bodyContentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)formDataGrid).BeginInit();
            fdToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)urlEncodedGrid).BeginInit();
            urlEncToolbar.SuspendLayout();
            bodyToolbar.SuspendLayout();
            methodUrlPanel.SuspendLayout();
            savePanel.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { menuItemFile, menuItemView });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1248, 25);
            menuStrip.TabIndex = 1;
            // 
            // menuItemFile
            // 
            menuItemFile.DropDownItems.AddRange(new ToolStripItem[] { menuItemNew, menuItemImportCurl });
            menuItemFile.Name = "menuItemFile";
            menuItemFile.Size = new Size(44, 21);
            menuItemFile.Text = "文件";
            // 
            // menuItemNew
            // 
            menuItemNew.Name = "menuItemNew";
            menuItemNew.Size = new Size(123, 22);
            menuItemNew.Text = "新建";
            // 
            // menuItemImportCurl
            // 
            menuItemImportCurl.Name = "menuItemImportCurl";
            menuItemImportCurl.Size = new Size(123, 22);
            menuItemImportCurl.Text = "导入Curl";
            // 
            // menuItemView
            // 
            menuItemView.DropDownItems.AddRange(new ToolStripItem[] { menuItemDarkMode });
            menuItemView.Name = "menuItemView";
            menuItemView.Size = new Size(44, 21);
            menuItemView.Text = "视图";
            // 
            // menuItemDarkMode
            // 
            menuItemDarkMode.Name = "menuItemDarkMode";
            menuItemDarkMode.Size = new Size(165, 22);
            menuItemDarkMode.Text = "☀/🌙 切换主题";
            // 
            // statusBar
            // 
            statusBar.Controls.Add(statusLabel);
            statusBar.Dock = DockStyle.Bottom;
            statusBar.Location = new Point(0, 773);
            statusBar.Name = "statusBar";
            statusBar.Padding = new Padding(8, 5, 8, 5);
            statusBar.Size = new Size(1248, 32);
            statusBar.TabIndex = 2;
            // 
            // statusLabel
            // 
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.Location = new Point(8, 5);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(1232, 22);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "就绪";
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.FixedPanel = FixedPanel.Panel1;
            splitContainer.Location = new Point(0, 25);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(crownTreeView);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(rightPanel);
            splitContainer.Size = new Size(1248, 748);
            splitContainer.SplitterDistance = 121;
            splitContainer.TabIndex = 0;
            // 
            // crownTreeView
            // 
            crownTreeView.Dock = DockStyle.Fill;
            crownTreeView.Location = new Point(0, 0);
            crownTreeView.Name = "crownTreeView";
            crownTreeView.Size = new Size(121, 748);
            crownTreeView.TabIndex = 0;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(responseContainer);
            rightPanel.Controls.Add(contentTabs);
            rightPanel.Controls.Add(methodUrlPanel);
            rightPanel.Controls.Add(savePanel);
            rightPanel.Controls.Add(requestTabBar);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(1123, 748);
            rightPanel.TabIndex = 0;
            // 
            // responseContainer
            // 
            responseContainer.AutoScroll = true;
            responseContainer.Controls.Add(responseContent);
            responseContainer.Controls.Add(responseToggle);
            responseContainer.Dock = DockStyle.Fill;
            responseContainer.Location = new Point(0, 527);
            responseContainer.Name = "responseContainer";
            responseContainer.Size = new Size(1123, 221);
            responseContainer.TabIndex = 0;
            // 
            // responseContent
            // 
            responseContent.AutoSize = true;
            responseContent.Controls.Add(respBodyInput);
            responseContent.Controls.Add(respBodyLabel);
            responseContent.Controls.Add(respHeadersInput);
            responseContent.Controls.Add(respHeadersLabel);
            responseContent.Controls.Add(statusLabelResp);
            responseContent.Dock = DockStyle.Top;
            responseContent.Location = new Point(0, 34);
            responseContent.Name = "responseContent";
            responseContent.Size = new Size(1106, 418);
            responseContent.TabIndex = 0;
            // 
            // respBodyInput
            // 
            respBodyInput.DetectUrls = false;
            respBodyInput.Dock = DockStyle.Top;
            respBodyInput.Location = new Point(0, 192);
            respBodyInput.Name = "respBodyInput";
            respBodyInput.ReadOnly = true;
            respBodyInput.ScrollBars = RichTextBoxScrollBars.None;
            respBodyInput.Size = new Size(1106, 226);
            respBodyInput.TabIndex = 0;
            respBodyInput.Text = "";
            respBodyInput.WordWrap = false;
            // 
            // respBodyLabel
            // 
            respBodyLabel.Dock = DockStyle.Top;
            respBodyLabel.Location = new Point(0, 167);
            respBodyLabel.Name = "respBodyLabel";
            respBodyLabel.Padding = new Padding(2);
            respBodyLabel.Size = new Size(1106, 25);
            respBodyLabel.TabIndex = 1;
            respBodyLabel.Text = "Body:";
            // 
            // respHeadersInput
            // 
            respHeadersInput.Dock = DockStyle.Top;
            respHeadersInput.Location = new Point(0, 54);
            respHeadersInput.Multiline = true;
            respHeadersInput.Name = "respHeadersInput";
            respHeadersInput.ReadOnly = true;
            respHeadersInput.Size = new Size(1106, 113);
            respHeadersInput.TabIndex = 2;
            // 
            // respHeadersLabel
            // 
            respHeadersLabel.Dock = DockStyle.Top;
            respHeadersLabel.Location = new Point(0, 29);
            respHeadersLabel.Name = "respHeadersLabel";
            respHeadersLabel.Padding = new Padding(2);
            respHeadersLabel.Size = new Size(1106, 25);
            respHeadersLabel.TabIndex = 3;
            respHeadersLabel.Text = "Headers:";
            // 
            // statusLabelResp
            // 
            statusLabelResp.Dock = DockStyle.Top;
            statusLabelResp.Location = new Point(0, 0);
            statusLabelResp.Name = "statusLabelResp";
            statusLabelResp.Padding = new Padding(4, 5, 4, 5);
            statusLabelResp.Size = new Size(1106, 29);
            statusLabelResp.TabIndex = 4;
            statusLabelResp.Text = "Status: --";
            // 
            // responseToggle
            // 
            responseToggle.Dock = DockStyle.Top;
            responseToggle.FlatAppearance.BorderSize = 0;
            responseToggle.FlatStyle = FlatStyle.Flat;
            responseToggle.Location = new Point(0, 0);
            responseToggle.Name = "responseToggle";
            responseToggle.Size = new Size(1106, 34);
            responseToggle.TabIndex = 1;
            responseToggle.Text = "▼ Response";
            responseToggle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // contentTabs
            // 
            contentTabs.Controls.Add(headersTabPage);
            contentTabs.Controls.Add(bodyTabPage);
            contentTabs.Dock = DockStyle.Top;
            contentTabs.Location = new Point(0, 130);
            contentTabs.Name = "contentTabs";
            contentTabs.SelectedIndex = 0;
            contentTabs.Size = new Size(1123, 397);
            contentTabs.TabIndex = 1;
            // 
            // headersTabPage
            // 
            headersTabPage.Controls.Add(headersPanel);
            headersTabPage.Location = new Point(4, 26);
            headersTabPage.Name = "headersTabPage";
            headersTabPage.Size = new Size(1115, 367);
            headersTabPage.TabIndex = 0;
            headersTabPage.Text = "Headers";
            // 
            // headersPanel
            // 
            headersPanel.Controls.Add(headersGrid);
            headersPanel.Dock = DockStyle.Fill;
            headersPanel.Location = new Point(0, 0);
            headersPanel.Name = "headersPanel";
            headersPanel.Size = new Size(1115, 367);
            headersPanel.TabIndex = 0;
            // 
            // headersGrid
            // 
            headersGrid.Dock = DockStyle.Fill;
            headersGrid.Location = new Point(0, 0);
            headersGrid.Name = "headersGrid";
            headersGrid.Size = new Size(1115, 367);
            headersGrid.TabIndex = 0;
            // 
            // bodyTabPage
            // 
            bodyTabPage.Controls.Add(bodyPanel);
            bodyTabPage.Location = new Point(4, 26);
            bodyTabPage.Name = "bodyTabPage";
            bodyTabPage.Size = new Size(1115, 367);
            bodyTabPage.TabIndex = 1;
            bodyTabPage.Text = "Body";
            // 
            // bodyPanel
            // 
            bodyPanel.Controls.Add(bodyContentPanel);
            bodyPanel.Controls.Add(bodyToolbar);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 0);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Size = new Size(1115, 367);
            bodyPanel.TabIndex = 0;
            // 
            // bodyContentPanel
            // 
            bodyContentPanel.Controls.Add(formDataGrid);
            bodyContentPanel.Controls.Add(fdToolbar);
            bodyContentPanel.Controls.Add(urlEncodedGrid);
            bodyContentPanel.Controls.Add(urlEncToolbar);
            bodyContentPanel.Controls.Add(bodyInput);
            bodyContentPanel.Dock = DockStyle.Fill;
            bodyContentPanel.Location = new Point(0, 39);
            bodyContentPanel.Name = "bodyContentPanel";
            bodyContentPanel.Size = new Size(1115, 328);
            bodyContentPanel.TabIndex = 0;
            // 
            // formDataGrid
            // 
            formDataGrid.Dock = DockStyle.Fill;
            formDataGrid.Location = new Point(0, 68);
            formDataGrid.Name = "formDataGrid";
            formDataGrid.Size = new Size(1115, 260);
            formDataGrid.TabIndex = 0;
            formDataGrid.Visible = false;
            // 
            // fdToolbar
            // 
            fdToolbar.Controls.Add(btnAddFormData);
            fdToolbar.Dock = DockStyle.Top;
            fdToolbar.Location = new Point(0, 34);
            fdToolbar.Name = "fdToolbar";
            fdToolbar.Padding = new Padding(2);
            fdToolbar.Size = new Size(1115, 34);
            fdToolbar.TabIndex = 1;
            fdToolbar.Visible = false;
            // 
            // btnAddFormData
            // 
            btnAddFormData.FlatStyle = FlatStyle.Flat;
            btnAddFormData.Location = new Point(4, 2);
            btnAddFormData.Name = "btnAddFormData";
            btnAddFormData.Size = new Size(80, 29);
            btnAddFormData.TabIndex = 0;
            btnAddFormData.Text = "+ 添加行";
            // 
            // urlEncodedGrid
            // 
            urlEncodedGrid.Dock = DockStyle.Fill;
            urlEncodedGrid.Location = new Point(0, 34);
            urlEncodedGrid.Name = "urlEncodedGrid";
            urlEncodedGrid.Size = new Size(1115, 294);
            urlEncodedGrid.TabIndex = 2;
            urlEncodedGrid.Visible = false;
            // 
            // urlEncToolbar
            // 
            urlEncToolbar.Controls.Add(btnAddUrlEncoded);
            urlEncToolbar.Dock = DockStyle.Top;
            urlEncToolbar.Location = new Point(0, 0);
            urlEncToolbar.Name = "urlEncToolbar";
            urlEncToolbar.Padding = new Padding(2);
            urlEncToolbar.Size = new Size(1115, 34);
            urlEncToolbar.TabIndex = 3;
            urlEncToolbar.Visible = false;
            // 
            // btnAddUrlEncoded
            // 
            btnAddUrlEncoded.FlatStyle = FlatStyle.Flat;
            btnAddUrlEncoded.Location = new Point(4, 2);
            btnAddUrlEncoded.Name = "btnAddUrlEncoded";
            btnAddUrlEncoded.Size = new Size(80, 29);
            btnAddUrlEncoded.TabIndex = 0;
            btnAddUrlEncoded.Text = "+ 添加行";
            // 
            // bodyInput
            // 
            bodyInput.DetectUrls = false;
            bodyInput.Dock = DockStyle.Fill;
            bodyInput.Location = new Point(0, 0);
            bodyInput.Name = "bodyInput";
            bodyInput.ScrollBars = RichTextBoxScrollBars.Vertical;
            bodyInput.Size = new Size(1115, 328);
            bodyInput.TabIndex = 4;
            bodyInput.Text = "";
            bodyInput.Visible = false;
            bodyInput.WordWrap = false;
            // 
            // bodyToolbar
            // 
            bodyToolbar.Controls.Add(btnFormatJson);
            bodyToolbar.Controls.Add(contentTypeSelect);
            bodyToolbar.Controls.Add(bodyLabel);
            bodyToolbar.Dock = DockStyle.Top;
            bodyToolbar.Location = new Point(0, 0);
            bodyToolbar.Name = "bodyToolbar";
            bodyToolbar.Padding = new Padding(2);
            bodyToolbar.Size = new Size(1115, 39);
            bodyToolbar.TabIndex = 1;
            // 
            // btnFormatJson
            // 
            btnFormatJson.FlatStyle = FlatStyle.Flat;
            btnFormatJson.Location = new Point(344, 3);
            btnFormatJson.Name = "btnFormatJson";
            btnFormatJson.Size = new Size(70, 25);
            btnFormatJson.TabIndex = 0;
            btnFormatJson.Text = "格式化";
            btnFormatJson.Visible = false;
            // 
            // contentTypeSelect
            // 
            contentTypeSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            contentTypeSelect.Items.AddRange(new object[] { "none", "application/json", "application/x-www-form-urlencoded", "multipart/form-data" });
            contentTypeSelect.Location = new Point(96, 3);
            contentTypeSelect.Name = "contentTypeSelect";
            contentTypeSelect.Size = new Size(240, 25);
            contentTypeSelect.TabIndex = 1;
            // 
            // bodyLabel
            // 
            bodyLabel.Location = new Point(4, 5);
            bodyLabel.Name = "bodyLabel";
            bodyLabel.Size = new Size(90, 32);
            bodyLabel.TabIndex = 2;
            bodyLabel.Text = "Content-Type:";
            bodyLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // methodUrlPanel
            // 
            methodUrlPanel.Controls.Add(urlInput);
            methodUrlPanel.Controls.Add(btnSend);
            methodUrlPanel.Controls.Add(methodSelect);
            methodUrlPanel.Dock = DockStyle.Top;
            methodUrlPanel.Location = new Point(0, 74);
            methodUrlPanel.Name = "methodUrlPanel";
            methodUrlPanel.Padding = new Padding(2);
            methodUrlPanel.Size = new Size(1123, 56);
            methodUrlPanel.TabIndex = 2;
            // 
            // urlInput
            // 
            urlInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            urlInput.Font = new Font("Microsoft YaHei UI", 11F);
            urlInput.Location = new Point(98, 0);
            urlInput.Name = "urlInput";
            urlInput.PlaceholderText = "输入URL...";
            urlInput.Size = new Size(965, 26);
            urlInput.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.BackColor = SystemColors.Highlight;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Microsoft YaHei UI", 9F);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(1069, -3);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(51, 29);
            btnSend.TabIndex = 1;
            btnSend.Text = "发送";
            btnSend.UseVisualStyleBackColor = false;
            // 
            // methodSelect
            // 
            methodSelect.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            methodSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            methodSelect.Items.AddRange(new object[] { "GET", "POST", "PUT", "DELETE", "PATCH" });
            methodSelect.Location = new Point(2, 0);
            methodSelect.Name = "methodSelect";
            methodSelect.Size = new Size(90, 25);
            methodSelect.TabIndex = 2;
            // 
            // savePanel
            // 
            savePanel.Controls.Add(btnClear);
            savePanel.Controls.Add(btnSaveArrow);
            savePanel.Controls.Add(btnSave);
            savePanel.Controls.Add(lblSavePath);
            savePanel.Dock = DockStyle.Top;
            savePanel.Location = new Point(0, 41);
            savePanel.Name = "savePanel";
            savePanel.Padding = new Padding(4, 5, 4, 5);
            savePanel.Size = new Size(1123, 33);
            savePanel.TabIndex = 3;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(921, 0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(54, 29);
            btnClear.TabIndex = 0;
            btnClear.Text = "清除";
            // 
            // btnSaveArrow
            // 
            btnSaveArrow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveArrow.FlatStyle = FlatStyle.Flat;
            btnSaveArrow.Location = new Point(981, 0);
            btnSaveArrow.Name = "btnSaveArrow";
            btnSaveArrow.Size = new Size(69, 29);
            btnSaveArrow.TabIndex = 1;
            btnSaveArrow.Text = "另存为";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(1056, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(60, 29);
            btnSave.TabIndex = 2;
            btnSave.Text = "保存";
            // 
            // lblSavePath
            // 
            lblSavePath.Location = new Point(6, 5);
            lblSavePath.Name = "lblSavePath";
            lblSavePath.Size = new Size(400, 29);
            lblSavePath.TabIndex = 3;
            lblSavePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // requestTabBar
            // 
            requestTabBar.Dock = DockStyle.Top;
            requestTabBar.Location = new Point(0, 0);
            requestTabBar.Name = "requestTabBar";
            requestTabBar.Size = new Size(1123, 41);
            requestTabBar.TabIndex = 4;
            requestTabBar.WrapContents = false;
            // 
            // MainForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1248, 805);
            Controls.Add(splitContainer);
            Controls.Add(menuStrip);
            Controls.Add(statusBar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            Text = "PostGuy";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusBar.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            responseContainer.ResumeLayout(false);
            responseContainer.PerformLayout();
            responseContent.ResumeLayout(false);
            responseContent.PerformLayout();
            contentTabs.ResumeLayout(false);
            headersTabPage.ResumeLayout(false);
            headersPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)headersGrid).EndInit();
            bodyTabPage.ResumeLayout(false);
            bodyPanel.ResumeLayout(false);
            bodyContentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)formDataGrid).EndInit();
            fdToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)urlEncodedGrid).EndInit();
            urlEncToolbar.ResumeLayout(false);
            bodyToolbar.ResumeLayout(false);
            methodUrlPanel.ResumeLayout(false);
            methodUrlPanel.PerformLayout();
            savePanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Menu bar
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuItemFile;
        private ToolStripMenuItem menuItemNew;
        private ToolStripMenuItem menuItemImportCurl;
        private ToolStripMenuItem menuItemView;
        private ToolStripMenuItem menuItemDarkMode;

        // Status bar
        private Panel statusBar;
        private Label statusLabel;

        // Layout
        private SplitContainer splitContainer;
        private TreeView crownTreeView;
        private Panel rightPanel;

        // Request tabs
        private FlowLayoutPanel requestTabBar;

        // Save bar
        private Panel savePanel;
        private Button btnSave;
        private Button btnSaveArrow;
        private Button btnClear;
        private Label lblSavePath;

        // Method / URL row
        private Panel methodUrlPanel;
        private ComboBox methodSelect;
        private TextBox urlInput;
        private Button btnSend;

        // Content tabs
        private TabControl contentTabs;
        private TabPage headersTabPage;
        private TabPage bodyTabPage;

        // Headers
        private Panel headersPanel;
        private DataGridView headersGrid;

        // Body
        private Panel bodyPanel;
        private Panel bodyToolbar;
        private Label bodyLabel;
        private ComboBox contentTypeSelect;
        private Button btnFormatJson;
        private Panel bodyContentPanel;
        private RichTextBox bodyInput;
        private DataGridView urlEncodedGrid;
        private Button btnAddUrlEncoded;
        private Panel urlEncToolbar;
        private DataGridView formDataGrid;
        private Button btnAddFormData;
        private Panel fdToolbar;

        // Response
        private Panel responseContainer;
        private Button responseToggle;
        private Panel responseContent;
        private Label statusLabelResp;
        private Label respHeadersLabel;
        private PassThroughTextBox respHeadersInput;
        private Label respBodyLabel;
        private PassThroughRichTextBox respBodyInput;
    }
}
