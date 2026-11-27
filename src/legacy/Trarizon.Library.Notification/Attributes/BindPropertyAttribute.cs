namespace Trarizon.Library.Notification.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class BindPropertyAttribute(string propertyExpression) : Attribute
{
    public string PropertyExpression { get; set; } = propertyExpression;
    public BindingMode Mode { get; set; } = BindingMode.OneWay;
    public string ToSourceHandler { get; set; } = "";
    public string FromSourceHandler { get; set; } = "";
}

public enum BindingMode
{
    OneWay,
    TwoWay,
    OneWayToSource,
}