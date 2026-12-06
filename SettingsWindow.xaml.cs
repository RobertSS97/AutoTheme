using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace AutoTheme;

public sealed partial class SettingsWindow : Window
{
    readonly Scheduler _scheduler;

    internal SettingsWindow(Scheduler scheduler)
    {
        _scheduler = scheduler;
        InitializeComponent();
        AppWindow.Resize(new Windows.Graphics.SizeInt32(400, 560));
        var ico = Path.Combine(AppContext.BaseDirectory, "AutoTheme.ico");
        if (File.Exists(ico)) AppWindow.SetIcon(ico);
        // Fechar = esconder (a app vive na área de notificação).
        AppWindow.Closing += (_, a) => { a.Cancel = true; AppWindow.Hide(); };
        SaveButton.Click += (_, _) =>
        {
            Settings.LightStart = (int)LightPicker.Time.TotalMinutes;
            Settings.DarkStart = (int)DarkPicker.Time.TotalMinutes;
            Settings.RunAtStartup = StartupSwitch.IsOn;
            _scheduler.Tick();
            AppWindow.Hide();
        };
    }

    public void Show()
    {
        LightPicker.Time = TimeSpan.FromMinutes(Settings.LightStart);
        DarkPicker.Time = TimeSpan.FromMinutes(Settings.DarkStart);
        StartupSwitch.IsOn = Settings.RunAtStartup;
        AppWindow.Show();
        Activate();
    }
}
