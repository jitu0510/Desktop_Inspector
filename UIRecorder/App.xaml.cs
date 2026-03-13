
using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;


namespace WinAppDriverUIRecorder
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private HotkeyMessageWindow hotkeyWindow;
        public static LiveControl LiveControlPage { get; private set; }

        private HwndSource _hwndSource;

        private const int WM_HOTKEY = 0x0312;
        private const int WM_RBUTTONDOWN = 0x0204;

        private const int HOTKEY_START = 1;
        private const int HOTKEY_PAUSE = 2;
        private const int HOTKEY_STOP = 3;

        private const uint MOD_CTRL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private DateTime _lastRightClickTime = DateTime.MinValue;


        public static IntPtr windowHandle;
        private static bool _menuOpenedRecently = false;

        protected override void OnStartup(StartupEventArgs e)
        {
           // base.OnStartup(e);
            StartWatchdog();
            // Create and store LiveControl globally
            LiveControlPage = new LiveControl();
            LiveControlPage.btnToggleRecording_Click(null, null);

            LiveControlPage.loadLiveControl();
            LiveControlPage.InitializeRecordingInfrastructure(); // ⬅️ Create and call this method
            /* var window = new Window
             {
                 Content = LiveControlPage,
                 Visibility = Visibility.Visible
             };*/

            var window = new Window
            {
                Content = LiveControlPage,
                Width = 0,
                Height = 0,
                ShowInTaskbar = false,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Opacity = 0
            };

            // Show the window momentarily to initialize the HWND
            window.Show();
            window.Hide();

            // If you want to keep MainWindow accessible (optional)
            this.MainWindow = window;
           
           // windowHandle = new System.Windows.Interop.WindowInteropHelper(window).Handle;
          //  System.Windows.Interop.HwndSource.FromHwnd(windowHandle).AddHook(XmlNodePathRecorder.ProcessMessage);
           
            InitializeTooltipPopup();
            var parameters = new HwndSourceParameters("HiddenWindow")
            {
                Width = 0,
                Height = 0,
                WindowStyle = 0x800000, // WS_POPUP
                ExtendedWindowStyle = 0x00000080, // WS_EX_TOOLWINDOW
            };

            _hwndSource = new HwndSource(parameters);
            _hwndSource.AddHook(WndProc);
            _hwndSource.RootVisual = new Canvas(); // Dummy root visual

            RegisterHotKey(_hwndSource.Handle, HOTKEY_START, MOD_CTRL | MOD_SHIFT, (uint)System.Windows.Forms.Keys.R);
            RegisterHotKey(_hwndSource.Handle, HOTKEY_PAUSE, MOD_CTRL | MOD_SHIFT, (uint)System.Windows.Forms.Keys.P);
            RegisterHotKey(_hwndSource.Handle, HOTKEY_STOP, MOD_CTRL | MOD_SHIFT, (uint)System.Windows.Forms.Keys.S);


            GlobalMouseHook.RightClickDetected += () =>
            {
                if (_menuOpenedRecently) return;

                _menuOpenedRecently = true;

                var now = DateTime.Now;
                if ((now - _lastRightClickTime).TotalMilliseconds < 500) // prevent double trigger within 500ms
                    return;

                _lastRightClickTime = now;

                System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ShowContextMenuAtMouse();
                }, DispatcherPriority.ApplicationIdle);

                // Reset flag after short delay
                Task.Delay(300).ContinueWith(_ =>
                {
                    _menuOpenedRecently = false;
                });
            };

            GlobalMouseHook.Start();
        }

        private void StartWatchdog()
        {
            string watchdogPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Watchdog", "FireflinkCursorWatchdog.exe");

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = watchdogPath,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            try
            {
                Process watchdogProcess = Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to start watchdog: {ex.Message}");
            }
        }

        private System.Windows.Forms.Timer showTimer;
        private System.Windows.Forms.Timer hideTimer;
        private Form popup;
        private void InitializeTooltipPopup()
        {

            Debug.WriteLine("Popup Initialized");
            showTimer = new System.Windows.Forms.Timer { Interval = 10000 }; // Show tooltip every 5s
            hideTimer = new System.Windows.Forms.Timer { Interval = 1000 }; // Tooltip visible for 2s

            showTimer.Tick += (s, e) =>
            {
                
                if (isRightClickMenuOpened != true)
                {
                    ShowTooltipForCursor("Right Click For More Options.");
                    hideTimer.Start(); // Start hiding countdown after showing
                }
            };

            hideTimer.Tick += (s, e) =>
            {
                if (popup != null && !popup.IsDisposed)
                {
                    try
                    {
                        // Ensure it's closed from the right thread
                        if (popup.InvokeRequired)
                        {
                            popup.Invoke((MethodInvoker)(() => popup.Close()));
                        }
                        else
                        {
                            popup.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error closing tooltip: " + ex.Message);
                    }

                    popup = null;
                }

                hideTimer.Stop();
            };

            showTimer.Start(); // Begin the tooltip loop
        }

        private void ShowTooltipForCursor(string message)
        {
            Debug.WriteLine("ShowTooltipForCursor called");
            if (popup != null && !popup.IsDisposed)
            {
                popup.Close(); // Clean up any existing popup
            }

            popup = new Form
            {
                StartPosition = FormStartPosition.Manual,
                Location = new System.Drawing.Point(System.Windows.Forms.Cursor.Position.X + 0, System.Windows.Forms.Cursor.Position.Y + 0),
                Size = new System.Drawing.Size(180, 4),
                FormBorderStyle = FormBorderStyle.None,
                BackColor = Color.White,
                ShowInTaskbar = false,
                TopMost = true
            };

            System.Windows.Forms.Label label = new System.Windows.Forms.Label
            {
                Text = message,
                Font = new Font("Segoe UI", 8),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new System.Drawing.Point(10, 8)
            };

            popup.Controls.Add(label);
            popup.Show();
            hideTimer.Start();
        }


        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                handled = true;

                switch (id)
                {
                    case HOTKEY_START:
                        // Your Start logic
                        LiveControlPage.btnToggleRecording_Click(null, null);
                        break;
                    case HOTKEY_PAUSE:
                        // Your Pause logic
                        LiveControlPage.btnToggleRecording_Click(null, null);
                        break;
                    case HOTKEY_STOP:
                        // Your Stop logic
                        LiveControlPage.RestoreDefaultCursor();
                        System.Windows.Application.Current.Shutdown();

                        break;
                }
            }
            else if (msg == WM_RBUTTONDOWN)
            {
                handled = true;
                System.Windows.Application.Current.Dispatcher.Invoke(ShowCustomContextMenu);
            }

            return IntPtr.Zero;
        }
        public static System.Windows.Controls.ContextMenu _rightClickMenu;
        public static bool isRightClickMenuOpened = false;
        private void ShowContextMenuAtMouse()
        {
            Debug.WriteLine("Got Called");
            if (_rightClickMenu != null)
            {
                _rightClickMenu.IsOpen = false;
                _rightClickMenu = null;
            }

            isRightClickMenuOpened = true;
            _rightClickMenu = new System.Windows.Controls.ContextMenu();

            _rightClickMenu.Closed += (s, e) =>
            {
                isRightClickMenuOpened = false;
                FocusManager.SetFocusedElement(System.Windows.Application.Current.MainWindow, null);
                Keyboard.ClearFocus();
            };

            // Start or Pause Recording menu item
            Debug.WriteLine("Main: "+LiveControlPage.isRecording);
            if (LiveControlPage.isRecording)
            {
                _rightClickMenu.Items.Add(new System.Windows.Controls.MenuItem
                {
                    Header = "Pause Recording    Ctrl+Shift+P",
                    Command = new RelayCommand(async _ =>
                    {
                        _rightClickMenu.IsOpen = false;
                        _rightClickMenu = null;

                        // Remove keyboard/mouse capture
                        FocusManager.SetFocusedElement(System.Windows.Application.Current.MainWindow, null);

                        await Task.Delay(1000); // Give time to release menu capture and complete context closing

                        LiveControlPage.btnToggleRecording_Click(null, null);
                    })
                });
            }
            else
            {
                _rightClickMenu.Items.Add(new System.Windows.Controls.MenuItem
                {
                    Header = "Start Recording    Ctrl+Shift+R",
                    Command = new RelayCommand(_ =>
                    {
                        _rightClickMenu.IsOpen = false;
                        _rightClickMenu = null;

                        LiveControlPage.btnToggleRecording_Click(null, null);
                    })
                });
            }

            // Stop Recording menu item
            _rightClickMenu.Items.Add(new System.Windows.Controls.MenuItem
            {
                Header = "Stop Recording      Ctrl+Shift+S",
                Command = new RelayCommand(_ =>
                {
                    _rightClickMenu.IsOpen = false;
                    _rightClickMenu = null;

                   // LiveControlPage.StopRecording_Executed(null, null);
                   // LiveControlPage.RestoreDefaultCursor();
                    StopRecording_Executed();
                    isRightClickMenuOpened = false;
                  //  System.Windows.Application.Current.Shutdown();
                })
            });

            // Show at mouse position
            System.Drawing.Point winFormsPoint = System.Windows.Forms.Control.MousePosition;
            System.Windows.Point pos = new System.Windows.Point(winFormsPoint.X, winFormsPoint.Y);

            _rightClickMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.AbsolutePoint;
            _rightClickMenu.HorizontalOffset = pos.X;
            _rightClickMenu.VerticalOffset = pos.Y;
            _rightClickMenu.IsOpen = true;
            _rightClickMenu.Focus();
            Keyboard.Focus(_rightClickMenu);
        }






        // window.Show();
        // Optional: Hide main window if you don't want any UI
        // MainWindow = new MainWindow();
        // MainWindow.Hide();

        // Create and run the LiveControl directly
        // Start global mouse & keyboard hooks
        // _globalHook = Hook.GlobalEvents();
        // _globalHook.KeyDown += GlobalHook_KeyDown;

        // Call the toggle method to start recording
        // liveControl.StartRecordingToggle();

        // Keep app running in background
        //  ShutdownMode = ShutdownMode.OnExplicitShutdown;

        // Optionally, if you want to show it in a Window
        protected override void OnExit(ExitEventArgs e)
        {
            GlobalMouseHook.Stop();
            base.OnExit(e);
            Environment.Exit(0);

            base.OnExit(e);

            if (_hwndSource != null)
            {
                UnregisterHotKey(_hwndSource.Handle, HOTKEY_START);
                UnregisterHotKey(_hwndSource.Handle, HOTKEY_PAUSE);
                UnregisterHotKey(_hwndSource.Handle, HOTKEY_STOP);
                _hwndSource.RemoveHook(WndProc);
                _hwndSource.Dispose();
            }

        }
        private void ShowCustomContextMenu()
        {
            var screenPos = System.Windows.Forms.Control.MousePosition;

            var window = new Window
            {
                Width = 0,
                Height = 0,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                ShowInTaskbar = false,
                Topmost = true,
                Left = screenPos.X,
                Top = screenPos.Y
            };

            var contextMenu = new System.Windows.Controls.ContextMenu();

            var startItem = new System.Windows.Controls.MenuItem { Header = "Start / Resume Recording" };
            startItem.Click += (s, e) => System.Windows.MessageBox.Show("Start / Resume Recording");

            var pauseItem = new System.Windows.Controls.MenuItem { Header = "Pause Recording" };
            pauseItem.Click += (s, e) => System.Windows.MessageBox.Show("Pause Recording");

            var stopItem = new System.Windows.Controls.MenuItem { Header = "Stop and Exit" };
            stopItem.Click += (s, e) => Shutdown();

            contextMenu.Items.Add(startItem);
            contextMenu.Items.Add(pauseItem);
            contextMenu.Items.Add(stopItem);

            contextMenu.Closed += (s, e) => window.Close();

            window.Loaded += (s, e) =>
            {
                contextMenu.PlacementTarget = window;
                contextMenu.Placement = PlacementMode.Absolute;
                contextMenu.HorizontalOffset = 0;
                contextMenu.VerticalOffset = 0;
                contextMenu.IsOpen = true;
            };

            window.Show();
        }
        private void StopRecording_Executed()
        {
            LiveControlPage.RestoreDefaultCursor();
            System.Windows.Application.Current.Shutdown();
            
            // Put your real stop logic here
            //MessageBox.Show("Recording stopped from global hotkey!");
        }

        public App()
        {
            // Set up global exception handling
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Console.WriteLine($"Unhandled Exception: {((Exception)e.ExceptionObject).Message}");
            };

            this.DispatcherUnhandledException += (sender, e) =>
            {
                Console.WriteLine($"Dispatcher Exception: {e.Exception.Message}");
                e.Handled = true; // Prevent the application from crashing
            };
        }


    }
}
