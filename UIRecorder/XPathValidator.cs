using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Diagnostics;

namespace WinAppDriverUIRecorder
{
    public class XPathValidator : IDisposable
    {
        private WindowsDriver<WindowsElement> _driver;

        public XPathValidator(string port)
        {
            AppiumOptions options = new AppiumOptions();
            options.AddAdditionalCapability("appium:app", "Root"); // Attach to desktop/root
                                                                   //  options.AddAdditionalCapability("deviceName", "WindowsPC");
            options.AddAdditionalCapability("appium:automationName", "Windows");
            options.AddAdditionalCapability("platformName", "Windows");
            options.AddAdditionalCapability("appium:newCommandTimeout", 0);



            Debug.WriteLine(options.ToString());

            _driver = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:" + port), options);
        }

        public bool IsXPathValid(string xpath)
        {
            try
            {
                var element = _driver.FindElementByXPath(xpath);
                return element != null;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while validating XPath: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _driver?.Quit();
        }

        public string getSessionId()
        {
            return _driver.SessionId.ToString();
        }
    }
}
