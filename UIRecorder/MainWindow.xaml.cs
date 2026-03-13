
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using WinAppDriverUiRecorder;

namespace WinAppDriverUIRecorder
{
    interface ISupportInnerF6Navigation
    {
        FrameworkElement GetFirstPane();
        FrameworkElement GetLastPane();
    }
    public partial class MainWindow : Window
    {

        const int HOTKEY_ID = 9000; // Any unique ID
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_SHIFT = 0x0004;
        const uint VK_S = 0x53; // Virtual key for 'S'

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;



        public static readonly RoutedCommand ShiftF6Command = new RoutedCommand();
        public static readonly RoutedCommand F6Command = new RoutedCommand();

        public static Dictionary<string, (List<string> List1, UIElementInfo properties)> dictionary = new Dictionary<string, (List<string> List1, UIElementInfo properties)>();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Closing += OnClosing;
           // MainFrame.Navigate(new BrowserPage());
        }
        private HotkeyMessageWindow hotkeyWindow;
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var helper = new WindowInteropHelper(this);
            HwndSource source = HwndSource.FromHwnd(helper.Handle);
            source.AddHook(HwndHook);

            hotkeyWindow = new HotkeyMessageWindow();
            /*hotkeyWindow.HotkeyPressed += () =>
            {
                // Your Stop logic
                StopRecording_Executed();
            };*/
        }
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var helper = new WindowInteropHelper(this);
            HwndSource source = HwndSource.FromHwnd(helper.Handle);
            source.AddHook(HwndHook);
            /*
                        RegisterHotKey(helper.Handle, HOTKEY_ID, MOD_CONTROL | MOD_SHIFT,
                            (uint)KeyInterop.VirtualKeyFromKey(Key.S));*/
        }

        [DllImport("user32.dll")]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);




        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                StopRecording_Executed();
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void StopRecording_Executed()
        {
            // Assuming your Frame is called "MainFrame"
            if (MainFrame.Content is LiveControl currentPage)
            {
                currentPage.StopRecording_Executed(null, null);
            }
        }

        private void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var helper = new WindowInteropHelper(this);
            UnregisterHotKey(helper.Handle, HOTKEY_ID);
            base.OnClosed(e);
        }
        private void btnJsonViewer_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LiveControl());
            /* var liveWindow = new LiveControl();
             liveWindow.Show();*/
        }

        private void btnBrowser_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BrowserPage());
        }

        private void OpenRunJarPage_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BrowserPage());
        }

        private void OpenCapturedProperties_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CapturedPropertiesPage());
        }


    }
}
