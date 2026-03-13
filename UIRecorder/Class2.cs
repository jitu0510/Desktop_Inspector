public class CapturedElementModel
{
    public string Name { get; set; }
    public string XPaths { get; set; }
    public UIElementInfo Properties { get; set; }
    public string ValidatedXPaths { get; set; }
    public string ManualXPath { get; set; } // User-entered XPath
}
