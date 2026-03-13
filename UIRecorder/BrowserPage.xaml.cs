using System;
using System.Windows.Controls;

namespace WinAppDriverUiRecorder
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class BrowserPage : Page
    {
        public BrowserPage()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            await WebViewer.EnsureCoreWebView2Async();
            // Optionally navigate to a URL
            WebViewer.Source = new Uri("https://www.google.com");
        }
    }
}
