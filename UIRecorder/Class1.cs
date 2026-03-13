using System.ComponentModel;

public class UserDefinedXPathModel : INotifyPropertyChanged
{
    private string _userDefinedXPath;

    public string UserDefinedXPath
    {
        get => _userDefinedXPath;
        set
        {
            if (_userDefinedXPath != value)
            {
                _userDefinedXPath = value;
                OnPropertyChanged(nameof(UserDefinedXPath));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

