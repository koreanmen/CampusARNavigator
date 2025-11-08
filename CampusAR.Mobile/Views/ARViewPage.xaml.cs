using CampusAR.Mobile.Services;
using CampusAR.Models;
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CampusAR.Mobile.Views;

public partial class ARViewPage : ContentPage
{
    private readonly ARNavigationService _arService;
    private readonly ApiService _apiService;
    private CampusAR.Models.Location _currentTarget;

    public ARViewPage()
    {
        InitializeComponent();
        _arService = new ARNavigationService();
        _apiService = new ApiService();
    }

    public void StartNavigationTo(CampusAR.Models.Location location)
    {
        _currentTarget = location;
        _arService.StartNavigationTo(location);

        TargetNameLabel.Text = $"🎯 Цель: {location.Name}";
        StopNavigationBtn.IsVisible = true;

        UpdateNavigationDisplay();
    }

    private void UpdateNavigationDisplay()
    {
        if (_currentTarget == null) return;

        var (distance, direction, floorDiff) = _arService.GetNavigationInfo();

        NavigationInfoLabel.Text = $"Расстояние: {distance:F1}м | Направление: {direction}";

        if (floorDiff != 0)
        {
            NavigationInfoLabel.Text += $" | Этаж: {GetFloorText(floorDiff)}";
        }

        ARCanvas.InvalidateSurface();
    }

    private string GetFloorText(int floorDiff)
    {
        return floorDiff switch
        {
            > 0 => $"↑ на {floorDiff} этаж выше",
            < 0 => $"↓ на {Math.Abs(floorDiff)} этаж ниже",
            _ => "на этом же этаже"
        };
    }

    private void OnARCanvasPaint(object sender, SKPaintSurfaceEventArgs e)
    {
        var surface = e.Surface;
        var canvas = surface.Canvas;
        var info = e.Info;

        // Очищаем canvas
        canvas.Clear(SKColors.Transparent);

        if (_currentTarget != null)
        {
            DrawNavigationArrow(canvas, info);
        }
    }

    private void DrawNavigationArrow(SKCanvas canvas, SKImageInfo info)
    {
        var centerX = info.Width / 2;
        var centerY = info.Height / 3;

        // Рисуем целевой маркер
        var markerPaint = new SKPaint
        {
            Color = new SKColor(255, 50, 50, 200),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        canvas.DrawCircle(centerX, centerY, 25, markerPaint);

        // Рисуем обводку маркера
        var outlinePaint = new SKPaint
        {
            Color = SKColors.White,
            StrokeWidth = 3,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke
        };

        canvas.DrawCircle(centerX, centerY, 25, outlinePaint);

        // Рисуем стрелку направления
        var arrowPaint = new SKPaint
        {
            Color = SKColors.White,
            StrokeWidth = 4,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round
        };

        var path = new SKPath();
        path.MoveTo(centerX, centerY - 50);
        path.LineTo(centerX - 20, centerY - 10);
        path.MoveTo(centerX, centerY - 50);
        path.LineTo(centerX + 20, centerY - 10);
        path.MoveTo(centerX, centerY - 50);
        path.LineTo(centerX, centerY + 30);

        canvas.DrawPath(path, arrowPaint);

        // Текст с расстоянием
        var textPaint = new SKPaint
        {
            Color = SKColors.White,
            TextSize = 24,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold)
        };

        var (distance, _, _) = _arService.GetNavigationInfo();
        canvas.DrawText($"{distance:F0}m", centerX, centerY + 80, textPaint);

        // Дополнительная информация
        var infoPaint = new SKPaint
        {
            Color = SKColors.White,
            TextSize = 16,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center
        };

        if (_currentTarget != null)
        {
            canvas.DrawText(_currentTarget.RoomNumber, centerX, centerY + 110, infoPaint);
        }
    }

    private void OnStopNavigationClicked(object sender, EventArgs e)
    {
        _currentTarget = null;
        _arService.StopNavigation();

        TargetNameLabel.Text = "Выберите цель навигации";
        NavigationInfoLabel.Text = "Расстояние: - | Направление: -";
        StopNavigationBtn.IsVisible = false;

        ARCanvas.InvalidateSurface();
    }

    private async void OnScanClicked(object sender, EventArgs e)
    {
        var locations = await _apiService.GetLocationsAsync();

        if (locations.Any())
        {
            var randomLocation = locations[new Random().Next(locations.Count)];
            StartNavigationTo(randomLocation);

            await DisplayAlert("AR Сканирование",
                $"Обнаружена цель: {randomLocation.Name}", "OK");
        }
        else
        {
            await DisplayAlert("Ошибка", "Не удалось загрузить локации", "OK");
        }
    }

    private async void OnMapClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CampusMapPage());
    }

    private async void OnListClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LocationsPage());
    }

    // Обработчик касания AR canvas
    private void OnARCanvasTouched(object sender, EventArgs e)
    {
        UpdateNavigationDisplay();
    }
}