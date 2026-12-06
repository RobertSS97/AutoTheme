using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace AutoTheme;

/// <summary>Aplica o tema certo à hora certa. Temporizador único (zero CPU entre transições).</summary>
sealed class Scheduler : IDisposable
{
    const string Personalize = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    readonly Timer _timer;

    public Scheduler()
    {
        _timer = new Timer(_ => Tick());
        SystemEvents.PowerModeChanged += (_, e) => { if (e.Mode == PowerModes.Resume) Tick(); };
        SystemEvents.TimeChanged += (_, _) => Tick();
    }

    public void Start() => Tick();
    public void Dispose() => _timer.Dispose();

    /// <summary>Recalcula e aplica (chamar depois de mudar as horas).</summary>
    public void Tick()
    {
        var now = DateTime.Now;
        Apply(ShouldBeLight(now));
        var next = NextTransition(now);
        _timer.Change(Math.Max(1000, (long)(next - DateTime.Now).TotalMilliseconds + 500), Timeout.Infinite);
    }

    public void Toggle() => Apply(!IsLight());

    static bool ShouldBeLight(DateTime t)
    {
        int m = t.Hour * 60 + t.Minute, l = Settings.LightStart, d = Settings.DarkStart;
        return l <= d ? m >= l && m < d : m >= l || m < d;
    }

    static DateTime NextTransition(DateTime now)
    {
        DateTime At(int mins, int addDays) => now.Date.AddDays(addDays).AddMinutes(mins);
        var c = new[] { At(Settings.LightStart, 0), At(Settings.DarkStart, 0), At(Settings.LightStart, 1), At(Settings.DarkStart, 1) };
        return c.Where(x => x > now).Min();
    }

    public static bool IsLight()
    {
        using var k = Registry.CurrentUser.OpenSubKey(Personalize);
        return k?.GetValue("AppsUseLightTheme") is not 0;
    }

    static void Apply(bool light)
    {
        if (IsLight() == light) return;
        using (var k = Registry.CurrentUser.CreateSubKey(Personalize))
        {
            k.SetValue("AppsUseLightTheme", light ? 1 : 0, RegistryValueKind.DWord);
            k.SetValue("SystemUsesLightTheme", light ? 1 : 0, RegistryValueKind.DWord);
        }
        SendMessageTimeout((IntPtr)0xFFFF, 0x001A /*WM_SETTINGCHANGE*/, IntPtr.Zero, "ImmersiveColorSet", 2, 1000, out _);
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr SendMessageTimeout(IntPtr h, uint msg, IntPtr w, string l, uint flags, uint timeout, out IntPtr res);
}
