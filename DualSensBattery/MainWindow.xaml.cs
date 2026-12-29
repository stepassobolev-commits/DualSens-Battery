using System.Windows;
using Forms = System.Windows.Forms;
namespace DualSensBattery;
public partial class MainWindow : Window
{
    private Forms.NotifyIcon? trayIcon;
    public MainWindow()
    {
        InitializeComponent();
        trayIcon = new Forms.NotifyIcon
        {
            Text = "DualSens Battery",
            Icon = System.Drawing.SystemIcons.Application,
            Visible = true
        };
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Открыть", null, (_, _) => ShowWindow());
        menu.Items.Add("Выход", null, (_, _) => CloseApplication());
        trayIcon.ContextMenuStrip = menu;
        trayIcon.DoubleClick += (_, _) => ShowWindow();
    }
    private void ShowWindow()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }
    private void CloseApplication()
    {
        if (trayIcon is not null) { trayIcon.Visible = false; trayIcon.Dispose(); }
        System.Windows.Application.Current.Shutdown();
    }
    protected override void OnClosed(EventArgs e)
    {
        if (trayIcon is not null) { trayIcon.Visible = false; trayIcon.Dispose(); }
        base.OnClosed(e);
    }
}