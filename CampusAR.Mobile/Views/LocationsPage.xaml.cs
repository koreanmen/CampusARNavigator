using CampusAR.Mobile.Services;
using CampusAR.Models;

namespace CampusAR.Mobile.Views;

public partial class LocationsPage : ContentPage
{
    private readonly ApiService _apiService;
    private List<CampusAR.Models.Location> _allLocations = new();

    public LocationsPage()
    {
        // УБИРАЕМ InitializeComponent() - он уже вызывается автоматически
        _apiService = new ApiService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadLocations();
    }

    private async void LoadLocations()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        _allLocations = await _apiService.GetLocationsAsync();
        LocationsCollection.ItemsSource = _allLocations;

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue ?? string.Empty;

        if (string.IsNullOrWhiteSpace(searchText))
        {
            LocationsCollection.ItemsSource = _allLocations;
        }
        else
        {
            var filtered = _allLocations.Where(l =>
                l.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                l.RoomNumber.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                l.Building.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

            LocationsCollection.ItemsSource = filtered;
        }
    }

    private async void OnLocationSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CampusAR.Models.Location selectedLocation)
        {
            await DisplayLocationDetails(selectedLocation);
        }

        LocationsCollection.SelectedItem = null;
    }

    private async void OnNavigateToLocation(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is CampusAR.Models.Location location)
        {
            await StartARNavigation(location);
        }
    }

    private async Task DisplayLocationDetails(CampusAR.Models.Location location)
    {
        await DisplayAlert(location.Name,
            $"🏢 Здание: {location.Building}\n" +
            $"🚪 Аудитория: {location.RoomNumber}\n" +
            $"📊 Этаж: {location.Floor}\n" +
            $"📝 Описание: {location.Description}\n" +
            $"⏰ Часы работы: {location.WorkingHours ?? "Не указано"}", "OK");
    }

    private async Task StartARNavigation(CampusAR.Models.Location location)
    {
        var result = await DisplayAlert("AR Навигация",
            $"Запустить AR-навигацию до {location.Name}?", "Да", "Нет");

        if (result)
        {
            await Navigation.PushAsync(new ARViewPage());
            await Task.Delay(500);

            if (Navigation.NavigationStack.LastOrDefault() is ARViewPage arPage)
            {
                arPage.StartNavigationTo(location);
            }
        }
    }
}