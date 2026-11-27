using System.ComponentModel;
using Trarizon.Library.Notification.Attributes;

namespace Trarizon.Library.Notification.Run;

[BindNotifications]
public partial class View
{
    public int Hahaha { get; }
    [BindProperty(nameof(CombinedText), Mode = BindingMode.OneWay)]
    public TextBox TextBox { get; } = new TextBox();

    [BindProperty("Model.Number", ToSourceHandler = nameof(FloatTextChanged), FromSourceHandler = nameof(FromSourceHandler))]
    public TextBox TextBox2 { get; } = new TextBox();

    [BindProperty("Model.Text", Mode = BindingMode.TwoWay)]
    public TextBox TextBox3 { get; } = new TextBox();
    [BindProperty("Model.Project.Name", Mode = BindingMode.TwoWay)]
    public TextBox TextBox4 { get; } = new TextBox();

    public Model Model { get; } = new Model();

    private string CombinedText => Model.Text + Model.Number.ToString();

    [BindFromSource(nameof(TextBox2), "Model.Number")]
    private static void FromSourceHandler(TextBox textBox, float value)
    {
        textBox.SetTextNonNotify(value.ToString("F3"));
    }

    [BindToSource(nameof(TextBox2), "Model.Number")]
    private void FloatTextChanged(string value)
    {
        if (float.TryParse(value, out var number))
        {
            Model.Number = number;
        }
        TextBox2.SetTextNonNotify(Model.Number.ToString());
    }

    private void FloatTextChanged(TextBox textBox, Action<float> setter, Func<float> getter, string value)
    {
        if (float.TryParse(value, out var number))
        {
            setter(number);
        }
        textBox.SetTextNonNotify(getter().ToString("F3"));
    }
}

public class Model : INotifyPropertyChanged
{
    public string Text { get; set; } = "";
    public Project Project { get; set; } = new Project();
    public float Number { get; set; } = 0;

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class Project : INotifyPropertyChanged
{
    public string Name { get; set; } = "";
    public event PropertyChangedEventHandler? PropertyChanged;
}

// Generated bindings
partial class View
{
    private void InitializeBindings()
    {
        this.TextBox2.TextChanged += FloatTextChanged;
        BindingRules.BindsToSource(TextBox3, value => Model.Text = value);

        this.Model.PropertyChanged += Model_PropertyChanged;
        Model_PropertyChanged(Model, new PropertyChangedEventArgs(null));
    }

    private void DisposeBindings()
    {
        this.TextBox2.TextChanged -= FloatTextChanged;
        BindingRules.UnbindToSource(TextBox3, value => Model.Text = value);
        this.Model.PropertyChanged -= Model_PropertyChanged;
    }

    private Project? __inpc_cache__Model_Project;

    private void Model_PropertyChanged(object? s, PropertyChangedEventArgs e)
    {
        if (s is null) return;

        var sender = (Model)s;

        if (e.PropertyName == nameof(Model.Text))
        {
            BindingRules.BindsFromSource(TextBox, sender.Text);
        }
        if (e.PropertyName == nameof(Model.Number))
        {
            FromSourceHandler(TextBox2, sender.Number);
        }
        if (e.PropertyName == nameof(Model.Text))
        {
            BindingRules.BindsFromSource(TextBox3, sender.Text);
        }
        if (e.PropertyName == nameof(Model.Project))
        {
            __inpc_cache__Model_Project?.PropertyChanged -= Model_Project_PropertyChanged;
            __inpc_cache__Model_Project = sender.Project;
            __inpc_cache__Model_Project?.PropertyChanged += Model_Project_PropertyChanged;
            Model_Project_PropertyChanged(__inpc_cache__Model_Project, new PropertyChangedEventArgs(null));
        }
    }

    private void Model_Project_PropertyChanged(object? s, PropertyChangedEventArgs e)
    {
        if (s is null) return;

        var sender = (Project)s;

        if (e.PropertyName == nameof(Project.Name))
        {
            BindingRules.BindsFromSource(TextBox4, sender.Name);
        }
    }
}
