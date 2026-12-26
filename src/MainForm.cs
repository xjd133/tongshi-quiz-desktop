using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace TongshiQuiz;

public sealed class MainForm : Form
{
    private const string AppUrl = "https://4mmm92n8y4ej.doubaoapps.com/app/app_17mquuca3qz";
    private static readonly Color BoardColor = Color.FromArgb(18, 38, 31);
    private readonly WebView2 _webView;

    public MainForm()
    {
        Text = "通识随堂练";
        Width = 520;
        Height = 900;
        MinimumSize = new Size(380, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = BoardColor;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        _webView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = BoardColor,
        };
        Controls.Add(_webView);

        Load += async (_, _) => await InitAsync();
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F5)
            {
                _webView.Reload();
                e.Handled = true;
            }
        };
    }

    private async Task InitAsync()
    {
        try
        {
            var userData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TongshiQuiz",
                "WebView2");
            var env = await CoreWebView2Environment.CreateAsync(null, userData);
            await _webView.EnsureCoreWebView2Async(env);

            var core = _webView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.NewWindowRequested += (_, e) =>
            {
                e.Handled = true;
                OpenExternal(e.Uri);
            };

            _webView.Source = new Uri(AppUrl);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "未能启动内置浏览器（WebView2 运行时可能未安装）。将用系统浏览器打开。\n\n" + ex.Message,
                "通识随堂练",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            OpenExternal(AppUrl);
            Close();
        }
    }

    private static void OpenExternal(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // ignore
        }
    }
}
