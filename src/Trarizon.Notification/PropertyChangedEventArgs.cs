namespace Trarizon.Notification;

public readonly struct PropertyChangedEventArgs(string? propertyName)
{
    public static PropertyChangedEventArgs All => default;

    public string? PropertyName => propertyName;

    public bool Match(string propertyName)
        => string.IsNullOrEmpty(PropertyName) || PropertyName == propertyName;

    public bool Match(ReadOnlySpan<char> propertyName)
        => string.IsNullOrEmpty(PropertyName) || propertyName.SequenceEqual(PropertyName);

    public bool MatchAny(string propertyName0, string propertyName1)
        => string.IsNullOrEmpty(PropertyName) || PropertyName == propertyName0 || PropertyName == propertyName1;

    public bool MatchAny(ReadOnlySpan<char> propertyName0, ReadOnlySpan<char> propertyName1)
        => string.IsNullOrEmpty(PropertyName) || propertyName0.SequenceEqual(PropertyName) || propertyName1.SequenceEqual(PropertyName);

    public bool MatchAny(params ReadOnlySpan<string> propertyNames)
    {
        if (string.IsNullOrEmpty(PropertyName))
            return true;

        foreach (var propertyName in propertyNames)
            if (PropertyName == propertyName)
                return true;
        return false;
    }
}