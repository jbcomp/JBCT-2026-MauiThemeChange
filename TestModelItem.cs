namespace MauiThemeChange;

public partial class TestModelItem : BindableObject
{
    public static readonly BindableProperty TextProperty
        = BindableProperty.Create(nameof(Text), typeof(string), typeof(TestModelItem), string.Empty, BindingMode.OneWay);

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}
