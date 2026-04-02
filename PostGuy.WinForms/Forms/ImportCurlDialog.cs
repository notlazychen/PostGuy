using PostGuy.WinForms.Services;
using Panel = System.Windows.Forms.Panel;

namespace PostGuy.WinForms.Forms;

public class ImportCurlDialog : Form
{
    public CurlResult? ParsedResult { get; private set; }

    private readonly Label label1;
    private readonly TextBox txtCurl;
    private readonly Button btnParse;
    private readonly Button btnCancel;

    public ImportCurlDialog()
    {
        Text = "导入Curl命令";
        Size = new Size(600, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        MaximizeBox = false;
        MinimumSize = new Size(400, 300);

        label1 = new Label
        {
            Text = "粘贴curl命令：",
            Dock = DockStyle.Top,
            Height = 30,
            Padding = new Padding(6, 6, 0, 0)
        };

        txtCurl = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            MaxLength = int.MaxValue,
            WordWrap = false,
        };

        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            Padding = new Padding(8, 8, 8, 8)
        };

        btnCancel = new Button
        {
            Text = "取消",
            Size = new Size(80, 32),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 }
        };
        btnCancel.Location = new Point(bottomPanel.ClientSize.Width - 90, 9);
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        btnParse = new Button
        {
            Text = "解析",
            Size = new Size(80, 32),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = SystemColors.Highlight,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
        };
        btnParse.Location = new Point(bottomPanel.ClientSize.Width - 180, 9);
        btnParse.Click += btnParse_Click;

        bottomPanel.Controls.Add(btnCancel);
        bottomPanel.Controls.Add(btnParse);

        Controls.Add(txtCurl);
        Controls.Add(label1);
        Controls.Add(bottomPanel);
    }

    public ImportCurlDialog(string initialText) : this()
    {
        txtCurl.Text = initialText;
    }

    private void btnParse_Click(object? sender, EventArgs e)
    {
        try
        {
            ParsedResult = CurlParser.Parse(txtCurl.Text ?? "");
            if (string.IsNullOrEmpty(ParsedResult.Url))
            {
                MessageBox.Show("未能解析出URL，请检查curl命令格式", "解析错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"解析失败：{ex.Message}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
