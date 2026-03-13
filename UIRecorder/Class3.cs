using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using WinAppDriverUIRecorder;

public class GlobalMouseHook
{
    private const int WH_MOUSE_LL = 14;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_LBUTTONDOWN = 0x0201;
    private static LowLevelMouseProc _proc = HookCallback;
    private static IntPtr _hookID = IntPtr.Zero;

    [DllImport("user32.dll")] private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);
    [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll")] private static extern IntPtr GetModuleHandle(IntPtr lpModuleName);
    public static event Action RightClickDetected;

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct MSLLHOOKSTRUCT
    {
        public POINT pt;
        public int mouseData;
        public int flags;
        public int time;
        public IntPtr dwExtraInfo;
    }

    public static void Start()
    {
        _hookID = SetHook(_proc);
    }

    public static void Stop()
    {
        _hookID = SetWindowsHookEx(WH_MOUSE_LL, _proc, GetModuleHandle(IntPtr.Zero), 0);
    }

    private static IntPtr SetHook(LowLevelMouseProc proc)
    {
        using (Process curProcess = Process.GetCurrentProcess())
        using (ProcessModule curModule = curProcess.MainModule)
        {
            return SetWindowsHookEx(WH_MOUSE_LL, proc, IntPtr.Zero, 0);

        }
    }

    private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

    private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {



        /*if (nCode >= 0 && wParam == (IntPtr)WM_RBUTTONDOWN)
        {
            MSLLHOOKSTRUCT hookStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
            Application.Current.Dispatcher.Invoke(() =>
            {
              //  ShowContextMenu(hookStruct.pt.x, hookStruct.pt.y);
            });
        }*/

        const int WM_RBUTTONDOWN = 0x0204;

        if (nCode >= 0 && wParam == (IntPtr)WM_RBUTTONDOWN)
        {
            /*   MessageBox.Show("Called");*/
            RightClickDetected?.Invoke();
        }
        /*else if(nCode >= 0 && wParam == (IntPtr)WM_LBUTTONDOWN && App.isRightClickMenuOpened && App._rightClickMenu != null)
        {
            App._rightClickMenu.IsOpen = false;
            App._rightClickMenu = null;
        }*/

        return CallNextHookEx(_hookID, nCode, wParam, lParam);
    }
    Rect GetMenuScreenBounds(ContextMenu menu)
    {
        if (menu == null || !menu.IsOpen)
            return Rect.Empty;

        var popup = (System.Windows.Controls.Primitives.Popup)typeof(ContextMenu)
                        .GetProperty("Popup", BindingFlags.NonPublic | BindingFlags.Instance)
                        .GetValue(menu);

        if (popup == null || !popup.IsOpen)
            return Rect.Empty;

        var placementTarget = popup.PlacementTarget;
        var transform = placementTarget.TransformToAncestor(Application.Current.MainWindow);
        var point = transform.Transform(new System.Windows.Point(0, 0));

        return new Rect(point.X, point.Y, menu.ActualWidth, menu.ActualHeight);
    }

    private static void ShowContextMenu(int x, int y)
    {
        var menu = new System.Windows.Controls.ContextMenu();

        var startPauseItem = new System.Windows.Controls.MenuItem
        {
            Header = "Start / Pause Recording"
        };
        startPauseItem.Click += (s, e) =>
        {
            App.LiveControlPage?.btnToggleRecording_Click(null, null);
        };

        var stopItem = new System.Windows.Controls.MenuItem
        {
            Header = "Stop Recording"
        };
        stopItem.Click += (s, e) =>
        {
            App.LiveControlPage?.StopRecording_Executed(null, null);
        };

        menu.Items.Add(startPauseItem);
        menu.Items.Add(stopItem);

        var dummy = new System.Windows.Controls.Control(); // Needed to anchor the menu
        menu.PlacementTarget = dummy;
        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Absolute;
        menu.HorizontalOffset = x;
        menu.VerticalOffset = y;
        menu.IsOpen = true;
    }


    /*private static void ShowContextMenu(int screenX, int screenY)
    {

        var menu = new ContextMenu();

        var start = new MenuItem { Header = "Start Recording" };
        start.Click += (s, e) => MessageBox.Show("Start Recording clicked");

        var stop = new MenuItem { Header = "Stop Recording" };
        stop.Click += (s, e) => MessageBox.Show("Stop Recording clicked");

        var resume = new MenuItem { Header = "Resume Recording" };
        resume.Click += (s, e) => MessageBox.Show("Resume Recording clicked");

        menu.Items.Add(start);
        menu.Items.Add(stop);
        menu.Items.Add(resume);

        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.AbsolutePoint;
        menu.HorizontalOffset = screenX;
        menu.VerticalOffset = screenY;
        menu.IsOpen = true;
    }*/



    /* [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
     private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn,
         IntPtr hMod, uint dwThreadId);*/

    /*  [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool UnhookWindowsHookEx(IntPtr hhk);

      [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
      private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
          IntPtr wParam, IntPtr lParam);

      [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
      private static extern IntPtr GetModuleHandle(string lpModuleName);*/
}

