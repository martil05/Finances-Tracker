using System.Collections.ObjectModel;

namespace Finances_AppAndroitd_
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        async void OnAdder(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new Add());
        }
        async void OnShower(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new Show());
        }


    }
}
