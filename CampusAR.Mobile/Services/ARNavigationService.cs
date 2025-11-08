using CampusAR.Models;

namespace CampusAR.Mobile.Services;

public class ARNavigationService
{
    private CampusAR.Models.Location _currentTargetLocation;
    private readonly CampusAR.Models.Location _userCurrentLocation;

    public bool IsNavigating => _currentTargetLocation != null;

    public ARNavigationService()
    {
        // Имитация текущего местоположения пользователя
        _userCurrentLocation = new CampusAR.Models.Location
        {
            Latitude = 50.4501,
            Longitude = 30.5234,
            Floor = 1
        };
    }

    public void StartNavigationTo(CampusAR.Models.Location targetLocation)
    {
        _currentTargetLocation = targetLocation;
    }

    public void StopNavigation()
    {
        _currentTargetLocation = null;
    }

    public (double distance, string direction, int floorDifference) GetNavigationInfo()
    {
        if (_currentTargetLocation == null)
            return (0, "No active navigation", 0);

        double distance = CalculateDistance(
            _userCurrentLocation.Latitude, _userCurrentLocation.Longitude,
            _currentTargetLocation.Latitude, _currentTargetLocation.Longitude
        );

        string direction = CalculateDirection(
            _userCurrentLocation.Latitude, _userCurrentLocation.Longitude,
            _currentTargetLocation.Latitude, _currentTargetLocation.Longitude
        );

        int floorDiff = _currentTargetLocation.Floor - _userCurrentLocation.Floor;

        return (distance, direction, floorDiff);
    }

    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Упрощенный расчет расстояния в метрах
        const double R = 6371000;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }

    private string CalculateDirection(double lat1, double lon1, double lat2, double lon2)
    {
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var y = Math.Sin(dLon) * Math.Cos(lat2 * Math.PI / 180);
        var x = Math.Cos(lat1 * Math.PI / 180) * Math.Sin(lat2 * Math.PI / 180) -
                Math.Sin(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) * Math.Cos(dLon);

        var bearing = (Math.Atan2(y, x) * 180 / Math.PI + 360) % 360;

        return bearing switch
        {
            >= 337.5 or < 22.5 => "⬆️ Север",
            >= 22.5 and < 67.5 => "↗️ Северо-восток",
            >= 67.5 and < 112.5 => "➡️ Восток",
            >= 112.5 and < 157.5 => "↘️ Юго-восток",
            >= 157.5 and < 202.5 => "⬇️ Юг",
            >= 202.5 and < 247.5 => "↙️ Юго-запад",
            >= 247.5 and < 292.5 => "⬅️ Запад",
            _ => "↖️ Северо-запад"
        };
    }
}