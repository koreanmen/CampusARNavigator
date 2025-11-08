using System.Text.Json.Serialization;

namespace CampusAR.Models;
public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LocationType Type { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Floor { get; set; }
    public string Building { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? WorkingHours { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum LocationType
{
    LectureHall,
    Laboratory,
    Cafeteria,
    Library,
    Administration,
    Restroom,
    RecreationZone
}

public class ARNote
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int LocationId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Author { get; set; } = "Anonymous";
}