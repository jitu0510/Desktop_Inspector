public class UIElementInfo
{
    public string ControlType { get; set; }
    public string Name { get; set; }
    public string AutomationId { get; set; }
    public string ClassName { get; set; }

    public override string ToString()
    {
        return $"ControlType: {ControlType}, Name: {Name}, AutomationId: {AutomationId}, ClassName: {ClassName}";
    }
}
