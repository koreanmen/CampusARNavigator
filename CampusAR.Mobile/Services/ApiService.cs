using System.Text.Json;
using CampusAR.Models;

namespace CampusAR.Mobile.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    // ПУБЛИЧНЫЙ БЕСПЛАТНЫЙ API URL
    private const string BaseUrl = "https://localhost:7000/api"; // Используем локальный для тестирования

    public ApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(30);

        // Игнорируем SSL ошибки для разработки
#if DEBUG
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
        _httpClient = new HttpClient(handler);
#endif

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<List<CampusAR.Models.Location>> GetLocationsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/locations");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var locations = JsonSerializer.Deserialize<List<CampusAR.Models.Location>>(json, _jsonOptions);
                return locations ?? GetDemoLocations();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"API Error: {ex.Message}");
        }

        // Возвращаем демо-данные если API недоступно
        return GetDemoLocations();
    }

    public async Task<List<CampusAR.Models.Location>> SearchLocationsAsync(string query)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/locations/search?query={query}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<CampusAR.Models.Location>>(json, _jsonOptions) ?? new List<CampusAR.Models.Location>();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Search Error: {ex.Message}");
        }

        return new List<CampusAR.Models.Location>();
    }

    public async Task<bool> AddARNoteAsync(ARNote note)
    {
        try
        {
            var json = JsonSerializer.Serialize(note, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BaseUrl}/arnotes", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Add Note Error: {ex.Message}");
            return false;
        }
    }

    // Демо-данные на случай если API недоступно
    private List<CampusAR.Models.Location> GetDemoLocations()
    {
        return new List<CampusAR.Models.Location>
        {
            new CampusAR.Models.Location
            {
                Id = 1,
                Name = "Главная лекционная",
                Description = "Самая большая аудитория в главном корпусе",
                Type = LocationType.LectureHall,
                Building = "Главный корпус",
                RoomNumber = "A101",
                Floor = 1,
                Latitude = 50.4501,
                Longitude = 30.5234,
                WorkingHours = "8:00-20:00"
            },
            new CampusAR.Models.Location
            {
                Id = 2,
                Name = "Студенческая столовая",
                Description = "Основная зона питания студентов",
                Type = LocationType.Cafeteria,
                Building = "Центральный кампус",
                RoomNumber = "CC201",
                Floor = 2,
                Latitude = 50.4502,
                Longitude = 30.5235,
                WorkingHours = "9:00-18:00"
            }
        };
    }
}