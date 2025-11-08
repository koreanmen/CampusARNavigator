using Microsoft.AspNetCore.Mvc;
using CampusAR.Models;

namespace CampusAR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private static readonly List<CampusAR.Models.Location> _locations = new()
    {
        new CampusAR.Models.Location
        {
            Id = 1,
            Name = "Главная лекционная аудитория",
            Description = "Самая большая аудитория с современным оборудованием",
            Type = LocationType.LectureHall,
            Building = "Главный корпус",
            RoomNumber = "A101",
            Floor = 1,
            Latitude = 50.4501,
            Longitude = 30.5234,
            WorkingHours = "8:00-20:00",
            ImageUrl = "https://via.placeholder.com/300x200/512BD4/FFFFFF?text=Lecture+Hall"
        },
        new CampusAR.Models.Location
        {
            Id = 2,
            Name = "Студенческая столовая",
            Description = "Основная зона питания с горячими обедами",
            Type = LocationType.Cafeteria,
            Building = "Центральный кампус",
            RoomNumber = "CC201",
            Floor = 2,
            Latitude = 50.4502,
            Longitude = 30.5235,
            WorkingHours = "9:00-18:00",
            ImageUrl = "https://via.placeholder.com/300x200/00FF00/FFFFFF?text=Cafeteria"
        },
        new CampusAR.Models.Location
        {
            Id = 3,
            Name = "Компьютерная лаборатория",
            Description = "Лаборатория для программирования и IT-проектов",
            Type = LocationType.Laboratory,
            Building = "IT корпус",
            RoomNumber = "IT305",
            Floor = 3,
            Latitude = 50.4503,
            Longitude = 30.5236,
            WorkingHours = "10:00-22:00",
            ImageUrl = "https://via.placeholder.com/300x200/0000FF/FFFFFF?text=Computer+Lab"
        },
        new CampusAR.Models.Location
        {
            Id = 4,
            Name = "Научная библиотека",
            Description = "Главная библиотека с читальными залами",
            Type = LocationType.Library,
            Building = "Библиотечный корпус",
            RoomNumber = "LIB101",
            Floor = 1,
            Latitude = 50.4504,
            Longitude = 30.5237,
            WorkingHours = "8:00-22:00",
            ImageUrl = "https://via.placeholder.com/300x200/FFA500/FFFFFF?text=Library"
        },
        new CampusAR.Models.Location
        {
            Id = 5,
            Name = "Спортивный зал",
            Description = "Тренажерный зал и площадки для спорта",
            Type = LocationType.RecreationZone,
            Building = "Спортивный комплекс",
            RoomNumber = "GYM001",
            Floor = 1,
            Latitude = 50.4505,
            Longitude = 30.5238,
            WorkingHours = "7:00-23:00",
            ImageUrl = "https://via.placeholder.com/300x200/FF00FF/FFFFFF?text=Gym"
        }
    };

    [HttpGet]
    public IActionResult GetLocations()
    {
        return Ok(_locations);
    }

    [HttpGet("{id}")]
    public IActionResult GetLocation(int id)
    {
        var location = _locations.FirstOrDefault(l => l.Id == id);
        if (location == null) return NotFound();
        return Ok(location);
    }

    [HttpGet("search")]
    public IActionResult SearchLocations([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("Query parameter is required");

        var results = _locations.Where(l =>
            l.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            l.RoomNumber.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            l.Building.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            l.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(results);
    }

    [HttpGet("building/{building}")]
    public IActionResult GetByBuilding(string building)
    {
        var locations = _locations.Where(l =>
            l.Building.Equals(building, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(locations);
    }
}