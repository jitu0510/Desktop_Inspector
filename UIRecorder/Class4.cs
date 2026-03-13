using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

public class HotkeyMessageWindow : IDisposable
{
    private readonly IntPtr _hwnd;
    private readonly HwndSource _source;

    public event Action StopPressed;
    public event Action StartPressed;
    public event Action PausePressed;

    private const int WM_HOTKEY = 0x0312;

    private const int HOTKEY_ID_STOP = 9000;
    private const int HOTKEY_ID_START = 9001;
    private const int HOTKEY_ID_PAUSE = 9002;

    private const int MOD_CONTROL = 0x0002;
    private const int MOD_SHIFT = 0x0004;

    private const int VK_S = 0x53;
    private const int VK_R = 0x52;
    private const int VK_P = 0x50;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public HotkeyMessageWindow()
    {
        var parameters = new HwndSourceParameters("HiddenHotkeyWindow")
        {
            Width = 0,
            Height = 0,
            PositionX = 0,
            PositionY = 0,
            WindowStyle = 0x800000,
            ParentWindow = IntPtr.Zero
        };

        _source = new HwndSource(parameters);
        _source.AddHook(HwndHook);
        _hwnd = _source.Handle;

        RegisterHotKey(_hwnd, HOTKEY_ID_STOP, MOD_CONTROL | MOD_SHIFT, VK_S);
        RegisterHotKey(_hwnd, HOTKEY_ID_START, MOD_CONTROL | MOD_SHIFT, VK_R);
        RegisterHotKey(_hwnd, HOTKEY_ID_PAUSE, MOD_CONTROL | MOD_SHIFT, VK_P);
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY)
        {
            int id = wParam.ToInt32();

            switch (id)
            {
                case HOTKEY_ID_STOP:
                    StopPressed?.Invoke();
                    handled = true;
                    break;
                case HOTKEY_ID_START:
                    StartPressed?.Invoke();
                    handled = true;
                    break;
                case HOTKEY_ID_PAUSE:
                    PausePressed?.Invoke();
                    handled = true;
                    break;
            }
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        UnregisterHotKey(_hwnd, HOTKEY_ID_STOP);
        UnregisterHotKey(_hwnd, HOTKEY_ID_START);
        UnregisterHotKey(_hwnd, HOTKEY_ID_PAUSE);
        _source.Dispose();
    }
}
