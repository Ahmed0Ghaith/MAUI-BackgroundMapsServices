using BackgroundMapsServices.Services;
using MauiReactor;
using MauiReactor.Shapes;
using Microsoft.Maui.Controls;

using System;

namespace BackgroundMapsServices.Components;


// State for HomePage
class HomePageState
{
    public bool IsServiceRunning { get; set; }
    public string CurrentLocation { get; set; } = "Waiting for location...";
    public DateTime? LastUpdate { get; set; }
    public string ServiceStatus { get; set; } = "Stopped";
    public int UpdateCount { get; set; }
}

partial class HomePage : Component<HomePageState>
{
    protected override void OnMounted()
    {
        base.OnMounted();
        try
        {
            // Subscribe to location updates
            LocationBackgroundService.LocationUpdated += OnLocationUpdated;
            LocationBackgroundService.ServiceStatusChanged += OnServiceStatusChanged;

            // Check initial service status
            CheckServiceStatus();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[HomePage] Error during OnMounted: {ex}");
        }
    }
    protected override void OnWillUnmount()
    {
        base.OnWillUnmount();

        // Unsubscribe from events
        LocationBackgroundService.LocationUpdated -= OnLocationUpdated;
        LocationBackgroundService.ServiceStatusChanged -= OnServiceStatusChanged;
    }

    private void OnLocationUpdated(double lat, double lon)
    {
        SetState(s =>
        {
            s.CurrentLocation = $"Lat: {lat:F6}, Lon: {lon:F6}";
            s.LastUpdate = DateTime.Now;
            s.UpdateCount++;
        });
    }

    private void OnServiceStatusChanged(bool isRunning)
    {
        SetState(s =>
        {
            s.IsServiceRunning = isRunning;
            s.ServiceStatus = isRunning ? "Running" : "Stopped";
        });
    }

    private async void StartService()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }

        if (status == PermissionStatus.Granted)
        {
            await LocationBackgroundService.StartAsync();
            CheckServiceStatus();
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Permission Required",
                "Location permission is required for this feature.", "OK");
        }
    }

    private async void StopService()
    {
        await LocationBackgroundService.StopAsync();
        CheckServiceStatus();
    }

    private void CheckServiceStatus()
    {
        var isRunning = LocationBackgroundService.IsRunning;
        SetState(s =>
        {
            s.IsServiceRunning = isRunning;
            s.ServiceStatus = isRunning ? "Running" : "Stopped";
        });
    }

    public override VisualNode Render()
        => ContentPage(
            ScrollView(
                VStack(spacing: 25,
                    // Header
                    Image("dotnet_bot.png")
                        .HeightRequest(150)
                        .HCenter()
                        .Set(SemanticProperties.DescriptionProperty, "Location Tracker Bot"),

                    Label("Location Tracker")
                        .FontSize(32)
                        .FontAttributes(FontAttributes.Bold)
                        .HCenter(),

                    Label("Background location tracking service")
                        .FontSize(16)
                        .TextColor(Colors.Gray)
                        .HCenter(),

                    // Service Status Card
                    Border(
                        VStack(spacing: 15,
                            HStack(spacing: 10,
                                BoxView()
                                    .WidthRequest(12)
                                    .HeightRequest(12)
                                    .CornerRadius(6)
                                    .BackgroundColor(State.IsServiceRunning ? Colors.Green : Colors.Red),
                                Label($"Service Status: {State.ServiceStatus}")
                                    .FontSize(18)
                                    .FontAttributes(FontAttributes.Bold)
                            ).HCenter(),

                            Label(State.CurrentLocation)
                                .FontSize(14)
                                .HCenter(),

                            Label(State.LastUpdate.HasValue
                                ? $"Last Update: {State.LastUpdate.Value:HH:mm:ss}"
                                : "No updates yet")
                                .FontSize(12)
                                .TextColor(Colors.Gray)
                                .HCenter(),

                            Label($"Total Updates: {State.UpdateCount}")
                                .FontSize(12)
                                .TextColor(Colors.Gray)
                                .HCenter()
                        ).Padding(20)
                    )
                    .Stroke(State.IsServiceRunning ? Colors.Green : Colors.Gray)
                    .StrokeThickness(2)
                    .Padding(new Thickness(10, 0))
                                       .StrokeShape(new RoundRectangle().CornerRadius(10.0)
),

                    // Control Buttons
                    VStack(spacing: 15,
                        Button(State.IsServiceRunning ? "Stop Tracking" : "Start Tracking")
                            .OnClicked(() =>
                            {
                                if (State.IsServiceRunning)
                                    StopService();
                                else
                                    StartService();
                            })
                            .BackgroundColor(State.IsServiceRunning ? Colors.Red : Colors.Green)
                            .TextColor(Colors.White)
                            .CornerRadius(10)
                            .Padding(20, 15)
                            .HCenter(),

                        Button("Refresh Status")
                            .OnClicked(CheckServiceStatus)
                            .BackgroundColor(Colors.Blue)
                            .TextColor(Colors.White)
                            .CornerRadius(10)
                            .Padding(20, 15)
                            .HCenter()
                    ),

                    // Info Section
                    Border(
                        VStack(spacing: 10,
                            Label("About Background Service")
                                .FontSize(16)
                                .FontAttributes(FontAttributes.Bold),
                            Label("• Tracks location every 30 seconds")
                                .FontSize(12),
                            Label("• Continues running when app is closed")
                                .FontSize(12),
                            Label("• Health check scheduler monitors service")
                                .FontSize(12),
                            Label("• Auto-restarts if service is killed")
                                .FontSize(12)
                        ).Padding(15)
                    )
                    .Stroke(Colors.LightGray)
                    .StrokeThickness(1)
                    .Padding(new Thickness(10, 0))
                                      .StrokeShape(new RoundRectangle().CornerRadius(10.0))

                )
                .Padding(30, 20)
            )
        );
}