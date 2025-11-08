using CampusAR.Models;

namespace CampusAR.Mobile.Converters;

public class LocationTypeToIconConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is LocationType locationType)
        {
            return locationType switch
            {
                LocationType.LectureHall => "🏫",
                LocationType.Laboratory => "💻",
                LocationType.Cafeteria => "🍕",
                LocationType.Library => "📚",
                LocationType.Administration => "🏢",
                LocationType.Restroom => "🚻",
                LocationType.RecreationZone => "🎮",
                _ => "📍"
            };
        }
        return "📍";
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}