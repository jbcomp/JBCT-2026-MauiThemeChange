using System.Collections.ObjectModel;

namespace MauiThemeChange;

public partial class TestModel : BindableObject
{
    public static readonly BindableProperty ItemsProperty
        = BindableProperty.Create(nameof(Items), typeof(ObservableCollection<TestModelItem>), typeof(TestModel), new ObservableCollection<TestModelItem>(), BindingMode.OneWay);

    public ObservableCollection<TestModelItem> Items
    {
        get => (ObservableCollection<TestModelItem>)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

}
