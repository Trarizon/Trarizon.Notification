namespace Trarizon.Library.Notification.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class BindToSourceAttribute(string controlPropertyName, string propertyExpression) : Attribute
{
    public string ControlPropertyName => controlPropertyName;
    public string PropertyExpression => propertyExpression;
}

[AttributeUsage(AttributeTargets.Method)]
public class BindFromSourceAttribute(string controlPropertyName, string propertyExpression) : Attribute
{
    public string ControlPropertyName => controlPropertyName;
    public string PropertyExpression => propertyExpression;
}
