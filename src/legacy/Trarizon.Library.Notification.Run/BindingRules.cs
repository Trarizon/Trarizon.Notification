using Trarizon.Library.Notification.Attributes;

namespace Trarizon.Library.Notification.Run;

[BindingRules]
[BindingRule<TextBox, string>(nameof(TextBox.Text), nameof(TextBox.TextChanged))]
static partial class BindingRules;

// Generated
partial class BindingRules
{
    // public static void BindsFromSource(TextBox textBox, string value)
    // {
    //     textBox.Text = value;
    // }

    // public static void BindsToSource(TextBox textBox, Action<string> setter)
    // {
    //     textBox.TextChanged += setter;
    // }

    public static void UnbindToSource(TextBox textBox, Action<string> setter)
    {
        textBox.TextChanged -= setter;
    }

    [BindingRule]
    public static void BindsFromSource(TextBox textBox, float value)
    {
        textBox.Text = value.ToString();
    }
}
