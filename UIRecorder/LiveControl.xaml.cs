using Castle.Core.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Text.Json;
using System.Collections.Generic;
using Forms = System.Windows.Forms;     // To access Forms.Cursor.Position


namespace WinAppDriverUIRecorder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LiveControl : Page
    {
        const double tabCodeHeight = 250;
        public static IntPtr windowHandle;
        static LiveControl s_mainWin;
       // public static List<RecordedUiTask> s_listRecordedUi = new List<RecordedUiTask>();
        System.Timers.Timer timer = null;
        const string strStopRecording = "Stop Recording";
        public bool isRecording = false;
        public static readonly RoutedCommand StopRecordingCommand = new RoutedCommand();



        public LiveControl()
        {
           

        }

        public void loadLiveControl()
        {
            InitializeComponent();
            this.Loaded += Page_Loaded;
            this.Unloaded += Page_Closed;
            // s_listRecordedUi.Clear();

            this.Focusable = true;
            this.Focus();

            //  btnToggleRecording_Click(btnToggleRecording, null);
            //  btnToggleRecording_Click(null, null);
            //  windowHandle = new System.Windows.Interop.WindowInteropHelper(Application.Current.MainWindow).Handle;
            //  System.Windows.Interop.HwndSource.FromHwnd(windowHandle).AddHook(XmlNodePathRecorder.ProcessMessage);
            //  Add command binding 
            CommandBindings.Add(new CommandBinding(StopRecordingCommand, StopRecording_Executed));
            InputBindings.Add(new KeyBinding(StopRecordingCommand, new KeyGesture(Key.S, ModifierKeys.Control | ModifierKeys.Shift)));
           
        }
        public void InitializeRecordingInfrastructure()
        {
            gridXPath.RowDefinitions[2].Height = new GridLength(TabCodeHeight);
           // windowHandle = new System.Windows.Interop.WindowInteropHelper(Application.Current.MainWindow).Handle;
           // System.Windows.Interop.HwndSource.FromHwnd(windowHandle).AddHook(XmlNodePathRecorder.ProcessMessage);

            s_mainWin = this;
            ConstVariables.InitVk2StringMap();

            timer = new System.Timers.Timer(100) { Enabled = true, AutoReset = false };
            timer.Elapsed += InitMouseKeyboard;
            timer.Start();

            if (btnToggleRecording.Content.ToString() == "Start Recording")
            {
                btnToggleRecording_Click(btnToggleRecording, null);
            }
        }

        private void MainGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainGrid.ContextMenu.IsOpen = true;
            e.Handled = true;
        }

        /* private void StartRecording_Click(object sender, RoutedEventArgs e)
         {
             if (btnToggleRecording.Content.ToString() == "Start Recording")
                 btnToggleRecording_Click(btnToggleRecording, null);
         }

         private void StopRecording_Click(object sender, RoutedEventArgs e)
         {
             if (btnToggleRecording.Content.ToString() == "Stop Recording")
                 btnToggleRecording_Click(btnToggleRecording, null);
         }

         private void ResumeRecording_Click(object sender, RoutedEventArgs e)
         {
             if (btnToggleRecording.Content.ToString() == "Start Recording")
                 btnToggleRecording_Click(btnToggleRecording, null);


         }*/

        /* private void RecordingContextMenu_Opened(object sender, RoutedEventArgs e)
         {
             var isRecording = btnToggleRecording.Content.ToString() == "Stop Recording";
             menuStart.Visibility = isRecording ? Visibility.Collapsed : Visibility.Visible;
             menuStop.Visibility = isRecording ? Visibility.Visible : Visibility.Collapsed;
             menuResume.Visibility = Visibility.Collapsed; // Update as needed
         }*/


        public void StopRecording_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            // If recording is currently active, trigger the stop
            if (btnToggleRecording.Content.ToString() == "Stop Recording")
            {
                btnToggleRecording_Click(btnToggleRecording, null);

            }
        }

        public double TabCodeHeight
        {
            get { return tabCodeHeight; }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            gridXPath.RowDefinitions[2].Height = new GridLength(TabCodeHeight);
            windowHandle = new System.Windows.Interop.WindowInteropHelper(System.Windows.Application.Current.MainWindow).Handle;
            System.Windows.Interop.HwndSource.FromHwnd(windowHandle).AddHook(XmlNodePathRecorder.ProcessMessage);

            s_mainWin = this;
            ConstVariables.InitVk2StringMap();

            timer = new System.Timers.Timer(100) { Enabled = true, AutoReset = false };
            timer.Elapsed += InitMouseKeyboard;
            timer.Start();

            if (btnToggleRecording.Content.ToString() == "Start Recording")
            {
                btnToggleRecording_Click(btnToggleRecording, null);
            }
        }

        public void btnToggleRecording_Click(object sender, RoutedEventArgs e)
        {

           // Debug.WriteLine(" btnToggleRecording_Click called");
            App.isRightClickMenuOpened = false;
            Debug.WriteLine(isRecording);
            if (!isRecording)
            {
                ApplyMoveCursor();
                NativeMethods.SetCaptureOnlyMode(true);

            /*    NativeMethods.InitUiTreeWalk();
                MouseKeyboardEventHandler.Init();*/

                StartRecording();
                
                //btnToggleRecording.Content = "Stop Recording";
                // btnToggleRecording.Background = new SolidColorBrush(Colors.Red);
            }
            else
            {
                NativeMethods.SetCaptureOnlyMode(false);

               /* NativeMethods.UnInitUiTreeWalk();
                MouseKeyboardEventHandler.UnInit();*/

                RestoreDefaultCursor();
                StopRecording();
                
                // btnToggleRecording.Content = "Start Recording";
                // btnToggleRecording.Background = new SolidColorBrush(Colors.Green);
            }
            isRecording = !isRecording;
        }

        public static List<UIElementInfo> ParseXPath(string xpath)
        {
            var elements = new List<UIElementInfo>();
            var parts = xpath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            var info = new UIElementInfo();
            foreach (var part in parts)
            {
                // ControlType
                var typeMatch = Regex.Match(part, @"^([a-zA-Z0-9]+)");
                if (typeMatch.Success)
                {
                    info.ControlType = typeMatch.Groups[1].Value;
                }

                // Match all attributes and overwrite if repeated (keeps last one)
                var attrMatches = Regex.Matches(part, @"@([a-zA-Z0-9]+)='([^']*)'");
                foreach (Match match in attrMatches)
                {
                    string attr = match.Groups[1].Value;
                    string value = match.Groups[2].Value;

                    switch (attr)
                    {
                        case "Name":
                            info.Name = value;
                            break;
                        case "AutomationId":
                            info.AutomationId = value;
                            break;
                        case "ClassName":
                            info.ClassName = value;
                            break;
                    }
                }
            }
            elements.Add(info);

            return elements;
        }
        public static List<string> GenerateXPathVariants(string inputXPath)
        {
            var xpathVariants = new List<string>();

            // Split into nodes
            var matches = Regex.Matches(inputXPath, @"\/(?<tag>[^\/\[\]]+)(?<attributes>(\[@[^=]+='[^']*'\]|\[starts-with\(@[^=]+,'[^']*'\)\])*)");

            if (matches.Count == 0)
                return xpathVariants;

            var last = matches[matches.Count - 1];
            var lastTag = last.Groups["tag"].Value;
            var lastAttrs = last.Groups["attributes"].Value;

            // Handle: if last node has multiple attributes
            if (Regex.Matches(lastAttrs, @"\[@[^=]+='[^']*'\]").Count > 1)
            {
                xpathVariants.Add($"//{lastTag}{lastAttrs}");
            }

            // Parse attributes from last node
            var attrMatches = Regex.Matches(lastAttrs, @"\[@(?<name>[^=]+)='(?<value>[^']*)'\]|\[starts-with\(@(?<sname>[^=]+),'(?<svalue>[^']*)'\)\]");

            string nameValue = null;
            string automationId = null;
            string startsWithAutomationId = null;
            string className = null;

            foreach (Match attr in attrMatches)
            {
                string attrName = attr.Groups["name"].Success ? attr.Groups["name"].Value : attr.Groups["sname"].Value;
                string attrValue = attr.Groups["value"].Success ? attr.Groups["value"].Value : attr.Groups["svalue"].Value;

                if (attrName == "Name")
                    nameValue = attrValue;

                if (attrName == "AutomationId")
                {
                    if (attr.ToString().Contains("starts-with"))
                        startsWithAutomationId = attrValue;
                    else
                        automationId = attrValue;
                }
                if (attrName == "ClassName")
                {
                    className = attrValue;
                }
            }

            // Logic i: Add //*[@Name='...'] if available
            if (!string.IsNullOrWhiteSpace(nameValue))
            {
                // Only remove trailing metadata, not core part like numbers in the middle
                string cleanedName = Regex.Replace(
                    nameValue,
                    @"([,:\-–\s\u200E]*\d{1,2}:\d{2}(:\d{2})?|[,:\-–\s\u200E]*\d{1,2}-\d{1,2}-\d{4}|[,:\-–\s\u200E]*\d+%?)$",
                    ""
                ).Trim(' ', ',', '-', ':', '–', '\u200E');

                // Check for safe length and valid partial match
                if (
                    cleanedName != nameValue &&
                    !string.IsNullOrWhiteSpace(cleanedName) &&
                    cleanedName.Length >= 5 &&
                    !Regex.IsMatch(nameValue, @"\d") // If original name had digits, skip partial
                )
                {
                    xpathVariants.Add($"//*[contains(@Name, '{cleanedName}')]");
                }

                // Always add the exact match (full match)
                xpathVariants.Add($"//*[@Name='{nameValue}']");
            }


            // Logic ii: Add //*[@AutomationId='...'] if full match is available
            if (!string.IsNullOrEmpty(automationId))
            {
                xpathVariants.Add($"//*[@AutomationId='{automationId}']");
            }

            // Logic iii: Add starts-with() only XPath with Name and AutomationId if found
            if (!string.IsNullOrEmpty(startsWithAutomationId) && !string.IsNullOrEmpty(nameValue))
            {
                xpathVariants.Add($"//{lastTag}[starts-with(@AutomationId,'{startsWithAutomationId}')][@Name='{nameValue}']");
            }
            if (!string.IsNullOrEmpty(className))
            {
                xpathVariants.Add($"//*[@ClassName='{className}']");
            }

            // Logic iv: Second last node stripping "ClassName" if exists
            if (matches.Count >= 2)
            {
                var secondLast = matches[matches.Count - 2];
                var secondTag = secondLast.Groups["tag"].Value;
                var secondAttrs = secondLast.Groups["attributes"].Value;

                var secondAttrMatches = Regex.Matches(secondAttrs, @"\[@(?<name>[^=]+)='(?<value>[^']*)'\]");

                if (secondAttrMatches.Count > 0)
                {
                    var rebuiltAttrs = new List<string>();
                    bool hasClassName = false;

                    foreach (Match attr in secondAttrMatches)
                    {
                        var attrName = attr.Groups["name"].Value;
                        var attrVal = attr.Groups["value"].Value;

                        if (attrName == "ClassName")
                        {
                            hasClassName = true;
                            continue;
                        }

                        rebuiltAttrs.Add($"[@{attrName}='{attrVal}']");
                    }

                    string rebuiltAttrStr = string.Join("", rebuiltAttrs);
                    if (hasClassName)
                        xpathVariants.Add($"//{secondTag}{rebuiltAttrStr}/{lastTag}{lastAttrs}");
                    else
                        xpathVariants.Add($"//{secondTag}{secondAttrs}/{lastTag}{lastAttrs}");
                }
            }

            return xpathVariants.Distinct().ToList();
        }



        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
           // s_listRecordedUi.Clear();
            TextRange tr = new TextRange(rtbXPath.Document.ContentStart, rtbXPath.Document.ContentEnd);
            tr.Text = "";
        }

        private void StartRecording()
        {
            NativeMethods.SetProcessDPIAware();

            NativeMethods.InitUiTreeWalk();
            MouseKeyboardEventHandler.Init();
           // Debug.WriteLine("Recording started");
        }

        private void StopRecording()
        {
            NativeMethods.UnInitUiTreeWalk();
            MouseKeyboardEventHandler.UnInit();
           // Debug.WriteLine("Recording stopped");
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr LoadCursorFromFile(string fileName);

        [DllImport("user32.dll")]
        private static extern IntPtr CopyIcon(IntPtr hIcon);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetSystemCursor(IntPtr hcur, uint id);
        private const uint OCR_NORMAL = 32512;
        private const uint SPI_SETCURSORS = 0x0057;
        private const uint SPIF_SENDCHANGE = 0x02;
        private void ApplyMoveCursor()
        {  //"C:\Users\Jitu\Downloads\cursor-cross.cur"
           // Reset to default system cursors to force refresh
           // Debug.WriteLine("Move Cursor Applied");
            string cursorPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cursors", "Move.cur");

            Debug.WriteLine(AppDomain.CurrentDomain.BaseDirectory);
            SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_SENDCHANGE);

            // Then set the cross cursor as the system default
            if (System.IO.File.Exists(cursorPath))
            {
                IntPtr MoveCursor = LoadCursorFromFile(cursorPath);
                if (MoveCursor != IntPtr.Zero)
                {
                    MoveCursor = CopyIcon(MoveCursor); // Clone it to avoid invalidation
                    SetSystemCursor(MoveCursor, OCR_NORMAL);
                    return; // success, exit early
                }
                else
                {
                    SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_SENDCHANGE);

                    // Then set the cross cursor as the system default
                    /* IntPtr cross = LoadCursor(IntPtr.Zero, OCR_CROSS);
                     SetSystemCursor(cross, OCR_NORMAL);*/
                }
            }
            else
            {
                SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_SENDCHANGE);
                // Then set the cross cursor as the system default
                /*IntPtr cross = LoadCursor(IntPtr.Zero, OCR_CROSS);
                SetSystemCursor(cross, OCR_NORMAL);*/
            }
        }

        public void RestoreDefaultCursor()
        {
            SystemParametersInfo(0x0057, 0, IntPtr.Zero, 0); // SPI_SETCURSORS as fallback
            
        }

        private void InitMouseKeyboard(Object source, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();
            timer.Elapsed -= InitMouseKeyboard;
            timer = null;

            this.Dispatcher.Invoke(new Action(() =>
            {
                MouseKeyboardEventHandler.Init();
            }), System.Windows.Threading.DispatcherPriority.Normal);
        }

        private void Page_Closed(object sender, EventArgs e)
        {
            MouseKeyboardEventHandler.UnInit();
            MouseKeyboardHook.StopHook();

            System.Windows.Interop.HwndSource.FromHwnd(windowHandle).RemoveHook(XmlNodePathRecorder.ProcessMessage);
            s_mainWin = null;
        }


        public static string CleanWinAppDriverXPath(string rawXPath)
        {
            return rawXPath.Replace("\\\"", "'"); // Replace escaped quotes with single quotes
        }

        public static string lastUi = "lastui";
        public static void UpdateLastUi(RecordedUiTask uiTask)
        {
            Debug.WriteLine("UpdateLatUi Called");
            if (uiTask != null &&  uiTask.ToString() != lastUi)
            {
                lastUi = uiTask.ToString();
                s_mainWin.Dispatcher.Invoke(new Action(() =>
                {
                    TextRange xpathsText = new TextRange(s_mainWin.rtbXPath.Document.ContentStart, s_mainWin.rtbXPath.Document.ContentEnd);
                    TextRange propertiesText = new TextRange(s_mainWin.props.Document.ContentStart, s_mainWin.props.Document.ContentEnd);
                    if (uiTask != null)
                    {
                        string xpathRaw = uiTask.GetXPath();
                        string xpath = CleanWinAppDriverXPath(xpathRaw);
                        List<UIElementInfo> properties = ParseXPath(xpath);
                        StringBuilder propertiesToPrintBuilder = new StringBuilder();
                        foreach (UIElementInfo item in properties)
                        {
                            propertiesToPrintBuilder.AppendLine(item.ToString());
                        }
                        string propertiesToPrint = propertiesToPrintBuilder.ToString();
                        propertiesText.Text = propertiesToPrint;
                        UIElementInfo uIElementInfo = properties.First();
                        string propertyName = properties.First().Name;
                        List<string> xpaths = GenerateXPathVariants(xpath);
                        StringBuilder validXPathsToPrintBuilder = new StringBuilder();
                        Validator validator = new Validator();
                        foreach (string validXpath in xpaths)
                        {
                           /* bool result = true; //Validator.XPathValidator(validXpath);
                            if (result)
                            {*/
                                validXPathsToPrintBuilder.AppendLine(validXpath);
                           // }
                            
                        }

                        MainWindow.dictionary[propertyName] = (xpaths, properties.First());
                        Debug.WriteLine(MainWindow.dictionary.Count);
                        if (MainWindow.dictionary.Count > 0)
                        {
                            var lastEntry = MainWindow.dictionary.Last();
                            MainWindow.dictionary.Clear();
                            Guid uuid = Guid.NewGuid();
                            var xpathDict = new Dictionary<string, string>();
                            var xpathList = lastEntry.Value.List1;
                            for (int i = 0; i < xpathList.Count; i++)
                            {
                                xpathDict[$"xpath{i + 1}"] = xpathList[i];
                            }
                            var options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping

                            };
                            // Serialize to JSON string
                            string xpathsToStore = JsonSerializer.Serialize(xpathDict, options);
                            //string xpathsToStore = string.Join(", ", lastEntry.Value.List1);
                            string propertiesToStore = lastEntry.Value.properties?.ToString();
                            string name = "";
                            try
                            {
                                name = lastEntry.Value.properties.Name;
                                if (name.IsNullOrEmpty())
                                {
                                    name = ShowMandatoryInputDialog("Please enter a name for the selected element:", "Name Required");
                                    while (name.IsNullOrEmpty())
                                    {
                                        name = ShowMandatoryInputDialog("Please enter a name for the selected element:", "Name Required");
                                    }
                                }
                            }
                            catch (Exception ex) 
                            {
                                name = ShowMandatoryInputDialog("Please enter a name for the selected element:", "Name Required");
                                while (name.IsNullOrEmpty())
                                {
                                    name = ShowMandatoryInputDialog("Please enter a name for the selected element:", "Name Required");
                                }
                            }
                            SQLiteHelper.InsertProperty(uuid.ToString(),name,xpathsToStore, propertiesToStore);
                            MouseKeyboardEventHandler.ShowCapturedPopup();
                            //System.Windows.MessageBox.Show("Completed");
                            // Debug.WriteLine(xpathsToStore);
                            // string validXPathsToPrint = validXPathsToPrintBuilder.ToString();
                            // xpathsText.Text = validXPathsToPrint;

                        }
                    }

                }), System.Windows.Threading.DispatcherPriority.ContextIdle);
            }
        }

        public static string ShowMandatoryInputDialog(string message, string caption)
        {
            string result = string.Empty;
           // _mainFormInstance.isPromptOpen = true;

            Form prompt = new Form()
            {
                Width = 400,
                Height = 160,
                Text = caption,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                ControlBox = false,
                TopMost = true
            };

            System.Windows.Forms.Label textLabel = new System.Windows.Forms.Label() { Left = 20, Top = 20, Text = message, Width = 340 };
            System.Windows.Forms.TextBox inputBox = new System.Windows.Forms.TextBox() { Left = 20, Top = 50, Width = 340 };
            System.Windows.Forms.Button okButton = new System.Windows.Forms.Button() { Text = "Submit", Left = 280, Width = 80, Top = 85, Enabled = false };

            inputBox.TextChanged += (sender, e) =>
            {
                okButton.Enabled = !string.IsNullOrWhiteSpace(inputBox.Text);
            };

            okButton.Click += (sender, e) =>
            {
                result = inputBox.Text.Trim();
                prompt.Close();
            };
            prompt.FormClosed += (sender, e) =>
            {
               // _mainFormInstance.isPromptOpen = false;
            };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(okButton);
            prompt.AcceptButton = okButton;

            prompt.ShowDialog();

            return result;
        }

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        public static void ShowTooltipLikePopup(string message)
        {
            var popup = new Window
            {
                Width = 200,
                Height = 40,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.LightYellow,
                ShowInTaskbar = false,
                Topmost = true,
                ResizeMode = ResizeMode.NoResize,
                ShowActivated = false,
                Content = new TextBlock
                {
                    Text = message,
                    FontFamily = new System.Windows.Media.FontFamily("Segoe UI"),
                    FontSize = 12,
                    Margin = new Thickness(10, 5, 10, 5),
                    Background = System.Windows.Media.Brushes.Transparent
                }
            };

            var mousePos = Forms.Cursor.Position;
            popup.Left = mousePos.X;
            popup.Top = mousePos.Y;

            popup.SourceInitialized += (s, e) =>
            {
                IntPtr hwnd = new WindowInteropHelper(popup).Handle;
                int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
                SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
            };

            popup.Show();

            Task.Delay(1500).ContinueWith(_ =>
            {
                popup.Dispatcher.Invoke(() =>
                {
                    if (popup.IsVisible)
                        popup.Close();
                });
            });
        }



        public static void AddRecordedUi(RecordedUiTask uiTask)
        {
            if (!s_mainWin.isRecording) return;

            /*if (uiTask.GetTask() != UiTaskName.Inspect)
            {
                LiveControl.s_listRecordedUi.Add(uiTask);
            }*/

            s_mainWin.Dispatcher.Invoke(() =>
            {
                if (uiTask.GetTask() == UiTaskName.Inspect)
                {
                   Debug.WriteLine("Updating UI");
                    UpdateLastUi(uiTask);
                }
            });
        }


        private void comboBoxRecordedUi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        /* private void btnClear_Click(object sender, RoutedEventArgs e)
         {
             s_listRecordedUi.Clear();
             TextRange tr = new TextRange(rtbXPath.Document.ContentStart, rtbXPath.Document.ContentEnd);
             tr.Text = "";

         }*/

      /*  private void btnWinAppDriverCode_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            int nOrder = 0;
            int nOrderFocused = 0;
            foreach (var uiTask in s_listRecordedUi)
            {
                nOrder++;
                if (uiTask.GetTask() == UiTaskName.LeftClick)
                {
                    nOrderFocused = nOrder;
                }

                sb.AppendLine(uiTask.GetCSCode(nOrder, nOrderFocused));
            }

            if (sb.Length > 0)
            {
                Clipboard.SetText(sb.ToString());

                this.Dispatcher.Invoke(new Action(() =>
                {
                    timer = new System.Timers.Timer(2000) { Enabled = true, AutoReset = false };
                    timer.Elapsed += ResetToolTip;
                    timer.Start();
                }), System.Windows.Threading.DispatcherPriority.ContextIdle);
            }
        }*/

        private void ResetToolTip(Object source, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();
            timer.Elapsed -= ResetToolTip;
            timer = null;

            this.Dispatcher.Invoke(new Action(() =>
            {
            }), System.Windows.Threading.DispatcherPriority.ContextIdle);
        }

        private void HideTabXmlCode(bool bHide)
        {
            if (bHide == true)
            {
                if (gridXPath.RowDefinitions[2].ActualHeight < TabCodeHeight + 1)
                {
                    bHide = false;
                }
            }

            if (bHide == false)
            {
                gridXPath.RowDefinitions[2].Height = new GridLength(gridXPath.ActualHeight * 0.667);
            }
            else
            {
                gridXPath.RowDefinitions[2].Height = new GridLength(TabCodeHeight);
            }
        }



        private void MenuCopy(object sender, RoutedEventArgs e)
        {
            var tr = new TextRange(rtbXPath.Document.ContentStart, rtbXPath.Document.ContentEnd);
            if (tr != null)
            {
                System.Windows.Clipboard.Clear();
                System.Windows.Clipboard.SetText(tr.Text);
            }
        }

        private void PropertiesCopy(object sender, RoutedEventArgs e)
        {

            var tr = new TextRange(props.Document.ContentStart, props.Document.ContentEnd);
            if (tr != null)
            {
                System.Windows.Clipboard.Clear();
                System.Windows.Clipboard.SetText(tr.Text);
            }
        }
        
        string StringFromRichTextBox(System.Windows.Controls.RichTextBox rtb)
        {
            TextRange tr = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
            return tr.Text;
        }
    }
}
