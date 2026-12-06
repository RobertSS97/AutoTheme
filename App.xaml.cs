using Microsoft.UI.Xaml;

namespace AutoTheme;

public partial class App : Application
{
    private Tray? _tray;
    private Scheduler? _scheduler;
    private SettingsWindow? _settings;

    public App() => InitializeComponent();

    // Sem janela na inicialização: só ícone na área de notificação + temporizador.
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _scheduler = new Scheduler();
        _tray = new Tray(ShowSettings, () => _scheduler.Toggle(), Exit);
        _scheduler.Start();

        // Primeira execução: mostra logo as definições para escolher os horários.
        if (!Settings.IsConfigured || Environment.GetCommandLineArgs().Contains("--settings")) ShowSettings();

        // Abrir o programa de novo (2.ª instância) mostra as definições.
        var dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        new Thread(() =>
        {
            while (_showEvent.WaitOne()) dq.TryEnqueue(ShowSettings);
        }) { IsBackground = true }.Start();
    }

    private static readonly EventWaitHandle _showEvent = new(false, EventResetMode.AutoReset, "AutoTheme.Show");
    private static Mutex? _mutex;

    private void ShowSettings()
    {
        _settings ??= new SettingsWindow(_scheduler!);
        _settings.Show();
    }

    private new void Exit()
    {
        _tray?.Dispose();
        _scheduler?.Dispose();
        Environment.Exit(0);
    }

    [STAThread]
    private static void Main()
    {
        _mutex = new Mutex(true, "AutoTheme.Single", out bool first);
        if (!first) { _showEvent.Set(); return; }
        WinRT.ComWrappersSupport.InitializeComWrappers();
        Application.Start(p =>
        {
            var ctx = new Microsoft.UI.Dispatching.DispatcherQueueSynchronizationContext(
                Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread());
            SynchronizationContext.SetSynchronizationContext(ctx);
            _ = new App();
        });
    }
}
