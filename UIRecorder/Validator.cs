using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using System;

namespace WinAppDriverUIRecorder
{
    public class Validator
    {
        public static bool XPathValidator(string xPath)
        {
            using (var automation = new UIA3Automation())
            {
                // 1. Get the desktop root element (entire screen)
                var desktop = automation.GetDesktop();
                try
                {
                    System.Diagnostics.Debug.WriteLine("XPath is:" + xPath);

                    var element = desktop.FindFirstByXPath(xPath);

                    if (element != null)
                    {
                        // Debug.WriteLine($"Element found: {element.Name}");
                        System.Diagnostics.Debug.WriteLine($"Element found: {element.Name}");
                        // 4. Highlight it visually
                        element.DrawHighlight();
                        // element.DoubleClick();

                        // element.Focus();

                        // 5. Move the mouse to the element
                        /*  var bounds = element.BoundingRectangle;
                          var center = new Point((int)(bounds.Left + bounds.Width / 2), (int)(bounds.Top + bounds.Height / 2));
                          Mouse.MoveTo(center);*/
                        return true;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("No element found with given XPath.");
                        return false;
                    }
                }
                catch (NullReferenceException ex)
                {

                    return false;
                    /* var taskbarWindow = desktop.FindFirstDescendant(cf =>
                     cf.ByClassName("Shell_TrayWnd"));
                     if (taskbarWindow != null)
                     {
                         var taskbarElement = taskbarWindow.FindFirstByXPath(xPath);
                         if (taskbarElement != null)
                         {
                             System.Diagnostics.Debug.WriteLine($"Element found: {taskbarElement.Name}");
                             return true;
                         }
                         else
                         {
                             System.Diagnostics.Debug.WriteLine("No element found with given XPath: " + xPath);
                             return false;
                         }
                     }
                     else
                     {
                         return false;
                     }*/

                }
            }
        }
    }
}
