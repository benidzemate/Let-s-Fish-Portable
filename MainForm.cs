using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace LetsFishPortable
{
    public sealed class MainForm : Form
    {
        private const string GameUrl = "https://f1.lets-fish.com/";
        private readonly WebView2 browser;
        private readonly string appFolder;
        private readonly string profileFolder;
        private readonly string fixedRuntimeFolder;
        private readonly string logFile;
        private readonly ToolStripMenuItem reloadItem;
        private bool fullScreen;
        private FormWindowState oldWindowState;
        private FormBorderStyle oldBorderStyle;

        public MainForm()
        {
            appFolder = AppDomain.CurrentDomain.BaseDirectory;
            profileFolder = Path.Combine(appFolder, "UserData");
            fixedRuntimeFolder = Path.Combine(appFolder, "FixedRuntime");
            logFile = Path.Combine(profileFolder, "startup.log");

            Text = "Let's Fish Portable";
            Width = 1280;
            Height = 800;
            MinimumSize = new System.Drawing.Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem game = new ToolStripMenuItem("Game");

            reloadItem = new ToolStripMenuItem("Reload");
            reloadItem.ShortcutKeys = Keys.Control | Keys.R;
            reloadItem.Click += delegate { ReloadGame(); };

            ToolStripMenuItem fullscreenItem = new ToolStripMenuItem("Fullscreen");
            fullscreenItem.ShortcutKeys = Keys.F11;
            fullscreenItem.Click += delegate { ToggleFullScreen(); };

            ToolStripMenuItem siteItem = new ToolStripMenuItem("Open official site");
            siteItem.Click += delegate { OpenOfficialSite(); };

            game.DropDownItems.Add(reloadItem);
            game.DropDownItems.Add(fullscreenItem);
            game.DropDownItems.Add(new ToolStripSeparator());
            game.DropDownItems.Add(siteItem);
            game.DropDownItems.Add(new ToolStripSeparator());
            game.DropDownItems.Add("Exit", null, delegate { Close(); });
            menu.Items.Add(game);
            MainMenuStrip = menu;
            Controls.Add(menu);

            browser = new WebView2();
            browser.Dock = DockStyle.Fill;
            Controls.Add(browser);
            browser.BringToFront();

            Shown += OnShown;
            FormClosing += OnFormClosing;
        }

        private async void OnShown(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(profileFolder);
                WriteLog("Application starting.");
                WriteLog("OS: " + Environment.OSVersion);
                WriteLog("64-bit OS: " + Environment.Is64BitOperatingSystem);
                WriteLog("App folder: " + appFolder);

                string browserFolder = File.Exists(
                    Path.Combine(fixedRuntimeFolder, "msedgewebview2.exe"))
                    ? fixedRuntimeFolder
                    : null;
                WriteLog(browserFolder == null
                    ? "Runtime mode: installed Evergreen WebView2 Runtime."
                    : "Runtime mode: FixedRuntime folder.");

                CoreWebView2Environment environment =
                    await CoreWebView2Environment.CreateAsync(
                        browserFolder, profileFolder, null);

                await browser.EnsureCoreWebView2Async(environment);

                browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
                browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
                browser.CoreWebView2.Settings.AreDevToolsEnabled = false;
                browser.CoreWebView2.Settings.IsZoomControlEnabled = true;
                browser.CoreWebView2.NavigationCompleted += OnNavigationCompleted;
                WriteLog("WebView2 initialized successfully.");

                browser.Source = new Uri(GameUrl);
                WriteLog("Navigating to " + GameUrl);
            }
            catch (Exception ex)
            {
                WriteLog("STARTUP ERROR: " + ex);
                MessageBox.Show(
                    "The embedded browser could not start.\r\n\r\n" +
                    "Windows 10/11: install the Microsoft Edge WebView2 Runtime.\r\n" +
                    "Windows 7 SP1/8/8.1: a compatible WebView2 Runtime 109 Fixed Version " +
                    "may work, but is obsolete and the game may not support it.\r\n\r\n" +
                    "Details: " + ex.Message,
                    "Let's Fish Portable - Browser Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                WriteLog("Navigation completed successfully.");
            }
            else
            {
                WriteLog("NAVIGATION ERROR: " + e.WebErrorStatus);
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((Action)delegate
                    {
                        Text = "Let's Fish Portable - Page load issue";
                    });
                }
            }
        }

        private void WriteLog(string message)
        {
            try
            {
                Directory.CreateDirectory(profileFolder);
                File.AppendAllText(logFile,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message +
                    Environment.NewLine);
            }
            catch
            {
                // Diagnostics must never prevent the game from starting.
            }
        }

        // Process shortcuts at the form level so they still work when WebView2
        // has keyboard focus (ToolStrip shortcuts alone are not reliable there).
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.R))
            {
                ReloadGame();
                return true;
            }

            if (keyData == Keys.F11)
            {
                ToggleFullScreen();
                return true;
            }

            if (keyData == Keys.Escape && fullScreen)
            {
                ToggleFullScreen();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ReloadGame()
        {
            if (browser != null && browser.CoreWebView2 != null)
                browser.CoreWebView2.Reload();
        }

        private void OpenOfficialSite()
        {
            try
            {
                Process.Start(GameUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the official site.\r\n" + ex.Message,
                    "Let's Fish Portable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ToggleFullScreen()
        {
            if (!fullScreen)
            {
                oldWindowState = WindowState;
                oldBorderStyle = FormBorderStyle;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                MainMenuStrip.Visible = false;
                fullScreen = true;
            }
            else
            {
                FormBorderStyle = oldBorderStyle;
                WindowState = oldWindowState;
                MainMenuStrip.Visible = true;
                fullScreen = false;
            }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            WriteLog("Application closing.");
            if (browser != null)
                browser.Dispose();
        }
    }
}
