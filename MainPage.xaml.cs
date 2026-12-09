namespace MauiThemeChange
{
    public partial class MainPage : ContentPage
    {
        public MainPage(TestModel model)
        {
            BindingContext = model;
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            var model = (TestModel)BindingContext;

            model.Items.Add(new() { Text = "Item 1" });
            model.Items.Add(new() { Text = "Item 2" });
            model.Items.Add(new() { Text = "Item 3" });

            base.OnAppearing();
        }

        private void ThemeButton_Clicked(object sender, EventArgs e)
             => Application.Current!.UserAppTheme = Application.Current!.UserAppTheme == AppTheme.Dark
                                                    ? AppTheme.Light : AppTheme.Dark;

        private void ScrollButton_Clicked(object sender, EventArgs e)
             => MyCollectionView.ScrollTo(0, animate: false);
    }
}
