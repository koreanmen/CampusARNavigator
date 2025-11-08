using CampusAR.Mobile.Services;
using CampusAR.Models;
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CampusAR.Mobile.Views;

public partial class CampusMapPage : ContentPage
{
    private readonly ApiService _apiService;
    private List<CampusAR.Models.Location> _allLocations = new();
    private List<CampusAR.Models.Location> _filteredLocations = new();
    private int _currentFloor = 0;
    private CampusAR.Models.Location _selectedLocation;

    public CampusMapPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
        LoadLocations();
    }

    private async void LoadLocations()
    {
        _allLocations = await _apiService.GetLocationsAsync();
        FilterLocationsByFloor(_currentFloor);
        MapCanvas.InvalidateSurface();
    }

    private void FilterLocationsByFloor(int floor)
    {
        _currentFloor = floor;
        _filteredLocations = floor == 0 ?
            _allLocations :
            _allLocations.Where(l => l.Floor == floor).ToList();

        MapCanvas.InvalidateSurface();
    }

    private void OnMapCanvasPaint(object sender, SKPaintSurfaceEventArgs e)
    {
        var surface = e.Surface;
        var canvas = surface.Canvas;
        var info = e.Info;

        // Очищаем canvas
        canvas.Clear(SKColors.White);

        // Рисуем фон карты
        DrawMapBackground(canvas, info);

        // Рисуем маркеры локаций
        foreach (var location in _filteredLocations)
        {
            DrawLocationMarker(canvas, location, info);
        }
    }

    private void DrawMapBackground(SKCanvas canvas, SKImageInfo info)
    {
        // Фон карты
        var backgroundPaint = new SKPaint
        {
            Color = new SKColor(240, 240, 240),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        canvas.DrawRect(0, 0, info.Width, info.Height, backgroundPaint);

        // Сетка
        var gridPaint = new SKPaint
        {
            Color = new SKColor(200, 200, 200),
            StrokeWidth = 1,
            IsAntialias = true
        };

        // Вертикальные линии
        for (int x = 0; x < info.Width; x += 50)
        {
            canvas.DrawLine(x, 0, x, info.Height, gridPaint);
        }

        // Горизонтальные линии
        for (int y = 0; y < info.Height; y += 50)
        {
            canvas.DrawLine(0, y, info.Width, y, gridPaint);
        }

        // Заголовок карты
        var titlePaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 20,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold)
        };

        canvas.DrawText("🗺️ Карта кампуса", info.Width / 2, 30, titlePaint);
    }

    private void DrawLocationMarker(SKCanvas canvas, CampusAR.Models.Location location, SKImageInfo info)
    {
        // Позиционируем маркеры на основе координат
        float x = (float)((location.Longitude - 30.5230) * 10000) + info.Width / 3;
        float y = (float)((location.Latitude - 50.4500) * 10000) + info.Height / 3;

        // Проверяем границы
        x = Math.Clamp(x, 30, info.Width - 30);
        y = Math.Clamp(y, 30, info.Height - 30);

        // Цвет маркера в зависимости от типа локации
        var markerPaint = new SKPaint
        {
            Color = GetLocationColor(location.Type),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        // Рисуем круг маркера
        canvas.DrawCircle(x, y, 12, markerPaint);

        // Обводка маркера
        var outlinePaint = new SKPaint
        {
            Color = SKColors.Black,
            StrokeWidth = 2,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke
        };

        canvas.DrawCircle(x, y, 12, outlinePaint);

        // Текст с номером аудитории
        var textPaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 10,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center
        };

        canvas.DrawText(location.RoomNumber, x, y + 20, textPaint);
    }

    private SKColor GetLocationColor(LocationType type)
    {
        return type switch
        {
            LocationType.LectureHall => new SKColor(255, 107, 107), // Красный
            LocationType.Laboratory => new SKColor(77, 150, 255),   // Синий
            LocationType.Cafeteria => new SKColor(107, 207, 127),   // Зеленый
            LocationType.Library => new SKColor(255, 217, 61),      // Желтый
            LocationType.Administration => new SKColor(155, 93, 229), // Фиолетовый
            LocationType.Restroom => new SKColor(0, 187, 249),      // Голубой
            LocationType.RecreationZone => new SKColor(255, 158, 109), // Оранжевый
            _ => new SKColor(150, 150, 150)                         // Серый
        };
    }

    private void OnMapTouch(object sender, SKTouchEventArgs e)
    {
        if (e.ActionType == SkiaSharp.Views.Maui.SKTouchAction.Pressed)
        {
            var tapX = e.Location.X;
            var tapY = e.Location.Y;

            // Проверяем касание маркеров
            foreach (var location in _filteredLocations)
            {
                float locX = (float)((location.Longitude - 30.5230) * 10000) + MapCanvas.CanvasSize.Width / 3;
                float locY = (float)((location.Latitude - 50.4500) * 10000) + MapCanvas.CanvasSize.Height / 3;

                locX = Math.Clamp(locX, 30, (float)MapCanvas.CanvasSize.Width - 30);
                locY = Math.Clamp(locY, 30, (float)MapCanvas.CanvasSize.Height - 30);

                var distance = Math.Sqrt(Math.Pow(tapX - locX, 2) + Math.Pow(tapY - locY, 2));

                if (distance <= 20) // Радиус касания
                {
                    SelectLocation(location);
                    break;
                }
            }
        }
    }

    private void SelectLocation(CampusAR.Models.Location location)
    {
        _selectedLocation = location;

        SelectedLocationName.Text = location.Name;
        SelectedLocationDetails.Text = $"{location.Building}, этаж {location.Floor}, {location.RoomNumber}";

        LocationInfoFrame.IsVisible = true;
        NavigateToBtn.Text = $"🚀 AR до {location.RoomNumber}";
    }

    private void OnFloorSelected(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is string floorStr)
        {
            FilterLocationsByFloor(int.Parse(floorStr));
        }
    }

    private async void OnNavigateToClicked(object sender, EventArgs e)
    {
        if (_selectedLocation != null)
        {
            await Navigation.PopAsync();
            if (Navigation.NavigationStack.LastOrDefault() is ARViewPage arPage)
            {
                arPage.StartNavigationTo(_selectedLocation);
            }
        }
    }
}