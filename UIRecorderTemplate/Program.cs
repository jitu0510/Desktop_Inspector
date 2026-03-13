using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
//using OpenQA.Selenium;

namespace UIXPathLib
{
    public class MyDesktopSession
    {
        private const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723/";
        public static WindowsDriver<WindowsElement> DesktopSession;

        public static void Setup()
        {
            if (DesktopSession == null)
            {
                // Use AppiumOptions for setting capabilities
                var appCapabilities = new AppiumOptions();
                appCapabilities.AddAdditionalCapability("app", "Root");
                appCapabilities.AddAdditionalCapability("deviceName", "WindowsPC");

                try
                {
                    DesktopSession = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), appCapabilities);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error creating session: " + ex.Message);
                }
            }
        }

        public static void TearDown()
        {
            if (DesktopSession != null)
            {
                DesktopSession.Quit();
                DesktopSession = null;
            }
        }

        public static WindowsElement FindElementByXPath(string xPath)
        {
            WindowsElement uiTarget = null;
            int nTryCount = 10;

            while (nTryCount-- > 0)
            {
                try
                {
                    uiTarget = MyDesktopSession.DesktopSession.FindElementByXPath(xPath);
                }
                catch
                {
                    // Handle exception if needed
                }

                if (uiTarget != null)
                {
                    System.Threading.Thread.Sleep(500); // default delay
                    break;
                }
                else
                {
                    System.Threading.Thread.Sleep(2000);
                }
            }

            return uiTarget;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MyDesktopSession.Setup();
            System.Threading.Thread.Sleep(2000);

            // Paste generated code here

            MyDesktopSession.TearDown();
        }
    }
}