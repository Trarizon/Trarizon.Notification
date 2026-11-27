namespace Trarizon.Library.Notification.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class BindingRulesAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class BindingRuleAttribute<TControl, TValue>(string controlValuePropertyName, string controlValueChangedEventName) : Attribute
{
    public string ControlValuePropertyName { get; } = controlValuePropertyName;
    public string ControlValueChangedEventName { get; } = controlValueChangedEventName;
}

[AttributeUsage(AttributeTargets.Method)]
public class BindingRuleAttribute: Attribute
{
}