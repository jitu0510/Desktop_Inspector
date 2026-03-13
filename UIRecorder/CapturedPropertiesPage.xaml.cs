using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using WinAppDriverUIRecorder;

namespace WinAppDriverUiRecorder
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    /// 
    public class ButtonParamConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Any(v => v == DependencyProperty.UnsetValue || v == null))
            {
                Debug.WriteLine("Binding failed - one or more values are unset.");
                return null;
            }

            return new Tuple<string, string>(values[0]?.ToString(), values[1]?.ToString());
        }


        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public partial class CapturedPropertiesPage : Page
    {
        public CapturedPropertiesPage()
        {
            InitializeComponent();
            LoadCapturedElements();
            OptionsComboBox.ItemsSource = MainWindow.dictionary.Keys;
        }

        private void LoadCapturedElements()
        {
            // Assuming the dictionary is already populated from another page

            // Convert the dictionary to a list of anonymous objects for binding
            string XPathsToStore = String.Empty;
            string propertiesToStore = String.Empty;
            var capturedElements = MainWindow.dictionary.Select(kvp => new
            {
                Name = kvp.Key,
                XPaths = string.Join("\n", kvp.Value.List1),
                Properties = kvp.Value.properties
            }).ToList();

            foreach (var kvp in MainWindow.dictionary)
            {
                string name = kvp.Key;
                string xpaths = string.Join("\n", kvp.Value.List1);
                UIElementInfo prop = kvp.Value.properties;

                string properties = $"Name: {prop.Name}, Type: {prop.GetType()}, AutomatioId: {prop.AutomationId}, ClassName: {prop.ClassName}";

                // SQLiteHelper.InsertProperty("", xpaths, properties);
            }



            // Set the DataContext of the DataGrid
            dataGridCapturedElements.ItemsSource = capturedElements;
        }

        private void ValidateButton_Click(object sender, RoutedEventArgs e)
        {
            // Get the button that was clicked
            Button button = sender as Button;

            // Get the XPaths from the button's CommandParameter
            string propertyName = button.CommandParameter as string;

            // Call your method with the xpath
            ValidateXPath(propertyName);
        }
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string xpath = InputTextBox.Text;
            string propertyName = OptionsComboBox.SelectedItem as string;

            if (!string.IsNullOrEmpty(xpath) && !string.IsNullOrEmpty(propertyName))
            {
                HandleFormSubmission(xpath, propertyName);
            }
        }


        private void HandleFormSubmission(string xpath, string propertyName)
        {
            // Replace this with your actual business logic
            // MessageBox.Show($"Text: {xpath}\nDropdown: {propertyName}", "Submitted Data");

            List<string> xpaths = null;
            UIElementInfo uIElementInfo = null;
            Debug.WriteLine("Add");
            if (MainWindow.dictionary.TryGetValue(propertyName, out var value))
            {
                xpaths = value.List1;
                uIElementInfo = value.properties;

            }
            if (xpaths != null)
            {

                if (!xpaths.Contains(xpath.Trim()))
                    xpaths.Add(xpath);
                else
                    MessageBox.Show($"XPath: {xpath} already added");
            }
            MainWindow.dictionary[propertyName] = (xpaths, uIElementInfo);
            LoadCapturedElements();
        }

        private void AddXpathManually_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("Add AddXpathManually_Click executed ");
            /*Button button = sender as Button;
            var parameters = button?.CommandParameter as string;
            string propertyName = null;
            string userDefinedXPath = null;*/
            if (sender is Button button && button.CommandParameter is Tuple<string, string> parameters)
            {
                string name = parameters.Item1;
                string userDefinedXPath = parameters.Item2;
                Debug.WriteLine($"----> " + userDefinedXPath);
                // Your validation logic here
                MessageBox.Show($"Name: {name}\nXPath: {userDefinedXPath}");

            }

            /* if (parameters != null)
             {
                 var parts = parameters.Split(',');
                 propertyName = parts[0];
                 userDefinedXPath = parts.Length > 1 ? parts[1] : string.Empty;
             }

             Debug.WriteLine($"----> :{propertyName} {userDefinedXPath}");
             if(propertyName != null && !userDefinedXPath.IsNullOrEmpty())
             {
                 AddXPath(propertyName, userDefinedXPath);
             }*/


        }

        public void AddXPath(string propertyName, string xpath)
        {
            Debug.WriteLine("AddXPath called");
            List<string> xpaths = null;
            UIElementInfo uIElementInfo = null;
            Debug.WriteLine("Add");
            if (MainWindow.dictionary.TryGetValue(propertyName, out var value))
            {
                xpaths = value.List1;
                uIElementInfo = value.properties;

            }
            if (xpaths != null)
            {
                xpaths.Add(xpath);
            }
            MainWindow.dictionary[propertyName] = (xpaths, uIElementInfo);

            LoadCapturedElements();
        }



        private void ValidateXPath(string propertyName)
        {
            // Implement your validation logic here
            ValidationPopup validationPopup = new ValidationPopup();
            validationPopup.Show();
            List<string> xpaths = null;
            UIElementInfo uIElementInfo = null;
            if (MainWindow.dictionary.TryGetValue(propertyName, out var value))
            {
                xpaths = value.List1;
                uIElementInfo = value.properties;
            }
            Guid uuid = Guid.NewGuid();
            Debug.WriteLine("UUID--->" + uuid.ToString());
            //  SQLiteHelper.InsertProperty(uuid.ToString(), xpaths.ToString(), uIElementInfo.ToString());
            List<string> validatedXPaths = new List<string>();
            if (xpaths != null)
            {
                foreach (var xpath in xpaths)
                {
                    bool result = Validator.XPathValidator(xpath);
                    if (result)
                    {
                        validatedXPaths.Add(xpath);
                    }
                }

                MainWindow.dictionary[propertyName] = (validatedXPaths, uIElementInfo);
                LoadCapturedElements();
            }

            validationPopup.Close();
        }
    }
}