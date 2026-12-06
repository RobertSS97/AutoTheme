using Microsoft.Win32;

namespace AutoTheme;

/// <summary>Configuração guardada em HKCU\Software\AutoTheme (minutos desde as 00:00).</summary>
static class Settings
{
    const string Key = @"Software\AutoTheme";
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static bool IsConfigured { get { using var k = Registry.CurrentUser.OpenSubKey(Key); return k != null; } }

    public static int LightStart { get => Get("LightStart", 7 * 60); set => Set("LightStart", value); }
    public static int DarkStart  { get => Get("DarkStart", 19 * 60); set => Set("DarkStart", value); }

    public static bool RunAtStartup
    {
        get { using var k = Registry.CurrentUser.OpenSubKey(RunKey); return k?.GetValue("AutoTheme") != null; }
        set
        {
            using var k = Registry.CurrentUser.CreateSubKey(RunKey);
            if (value) k.SetValue("AutoTheme", $"\"{Environment.ProcessPath}\"");
            else k.DeleteValue("AutoTheme", false);
        }
    }

    static int Get(string n, int d) { using var k = Registry.CurrentUser.OpenSubKey(Key); return k?.GetValue(n) is int v ? v : d; }
    static void Set(string n, int v) { using var k = Registry.CurrentUser.CreateSubKey(Key); k.SetValue(n, v, RegistryValueKind.DWord); }
}
