namespace CampusAR.Mobile.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        // УБИРАЕМ InitializeComponent() - он уже вызывается автоматически
    }

    private async void OnStartARClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ARViewPage());
    }

    private async void OnViewMapClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CampusMapPage());
    }

    private async void OnBrowseLocationsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LocationsPage());
    }
}