namespace Trarizon.Library.Notification.Run;

// TextBox
public class TextBox
{
    public string Text
    {
        get;
        set
        {
            field = value ?? "";
            TextChanged?.Invoke(field);
        }
    } = "";

    public event Action<string>? TextChanged;
    
    public void SetTextNonNotify(string text)
    {
        Text = text;
    }

}

// Button
public class Button
{
    public event Action? Clicked;
    public void Click()
    {
        Clicked?.Invoke();
    }
}
