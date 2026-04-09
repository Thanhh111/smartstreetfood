using SmartFoodStreet.Mobile.Views;

namespace SmartFoodStreet.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MapPage());
    }
}