using System.Runtime.InteropServices;

namespace AutoTheme;

/// <summary>Ícone na área de notificação via Win32 puro (janela só de mensagens, sem custo de UI).</summary>
sealed class Tray : IDisposable
{
    const uint WM_APP_TRAY = 0x8001, WM_LBUTTONDBLCLK = 0x0203, WM_RBUTTONUP = 0x0205, WM_COMMAND = 0x0111;
    const int ID_SETTINGS = 1, ID_TOGGLE = 2, ID_EXIT = 3;

    readonly Action _settings, _toggle, _exit;
    readonly WndProc _proc;   // mantém o delegate vivo
    readonly IntPtr _hwnd;
    readonly uint _taskbarCreated = RegisterWindowMessage("TaskbarCreated");

    public Tray(Action settings, Action toggle, Action exit)
    {
        (_settings, _toggle, _exit) = (settings, toggle, exit);
        _proc = WindowProc;
        var wc = new WNDCLASS { lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_proc), lpszClassName = "AutoThemeTray", hInstance = GetModuleHandle(null) };
        RegisterClass(ref wc);
        _hwnd = CreateWindowEx(0, wc.lpszClassName, "", 0, 0, 0, 0, 0, new IntPtr(-3) /*HWND_MESSAGE*/, IntPtr.Zero, wc.hInstance, IntPtr.Zero);
        AddIcon();
    }

    void AddIcon()
    {
        var nid = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(), hWnd = _hwnd, uID = 1,
            uFlags = 0x1 | 0x2 | 0x4, uCallbackMessage = WM_APP_TRAY,
            hIcon = ExtractIcon(IntPtr.Zero, Environment.ProcessPath!, 0),
            szTip = "AutoTheme – tema claro/escuro automático"
        };
        Shell_NotifyIcon(0 /*NIM_ADD*/, ref nid);
    }

    IntPtr WindowProc(IntPtr h, uint msg, IntPtr w, IntPtr l)
    {
        if (msg == _taskbarCreated) AddIcon();
        else if (msg == WM_APP_TRAY)
        {
            uint ev = (uint)l;
            if (ev == WM_LBUTTONDBLCLK) _settings();
            else if (ev == WM_RBUTTONUP) ShowMenu();
        }
        else if (msg == WM_COMMAND)
        {
            switch ((int)w & 0xFFFF)
            {
                case ID_SETTINGS: _settings(); break;
                case ID_TOGGLE: _toggle(); break;
                case ID_EXIT: _exit(); break;
            }
        }
        return DefWindowProc(h, msg, w, l);
    }

    void ShowMenu()
    {
        var m = CreatePopupMenu();
        AppendMenu(m, 0, ID_SETTINGS, "Configurações…");
        AppendMenu(m, 0, ID_TOGGLE, "Alternar tema agora");
        AppendMenu(m, 0, ID_EXIT, "Sair");
        GetCursorPos(out var p);
        SetForegroundWindow(_hwnd);
        TrackPopupMenu(m, 0, p.x, p.y, 0, _hwnd, IntPtr.Zero);
        DestroyMenu(m);
    }

    public void Dispose()
    {
        var nid = new NOTIFYICONDATA { cbSize = Marshal.SizeOf<NOTIFYICONDATA>(), hWnd = _hwnd, uID = 1 };
        Shell_NotifyIcon(2 /*NIM_DELETE*/, ref nid);
    }

    delegate IntPtr WndProc(IntPtr h, uint msg, IntPtr w, IntPtr l);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct WNDCLASS { public uint style; public IntPtr lpfnWndProc; public int cbClsExtra, cbWndExtra; public IntPtr hInstance, hIcon, hCursor, hbrBackground; public string? lpszMenuName; public string lpszClassName; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct NOTIFYICONDATA
    {
        public int cbSize; public IntPtr hWnd; public uint uID, uFlags, uCallbackMessage; public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
    }
    struct POINT { public int x, y; }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern ushort RegisterClass(ref WNDCLASS c);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateWindowEx(int ex, string cls, string name, int style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr p);
    [DllImport("user32.dll")] static extern IntPtr DefWindowProc(IntPtr h, uint m, IntPtr w, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint RegisterWindowMessage(string s);
    [DllImport("user32.dll")] static extern IntPtr LoadIcon(IntPtr inst, IntPtr name);
    [DllImport("user32.dll")] static extern IntPtr CreatePopupMenu();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool AppendMenu(IntPtr m, uint flags, int id, string text);
    [DllImport("user32.dll")] static extern bool TrackPopupMenu(IntPtr m, uint f, int x, int y, int r, IntPtr h, IntPtr rc);
    [DllImport("user32.dll")] static extern bool DestroyMenu(IntPtr m);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string? n);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern IntPtr ExtractIcon(IntPtr inst, string file, int idx);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern bool Shell_NotifyIcon(int msg, ref NOTIFYICONDATA d);
}
