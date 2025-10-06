
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace BackgroundMapsServices.Services;

public static class LocationBackgroundService
{
    private static CancellationTokenSource _cts;
    private static Task _locationTask;
    private static bool _isRunning;

    // Update interval (30 seconds)
    private const int UpdateIntervalSeconds = 30;

    // Events
    public static event Action<double, double> LocationUpdated;
    public static event Action<bool> ServiceStatusChanged;

    public static bool IsRunning => _isRunning;

    public static async Task StartAsync()
    {
        if (_isRunning) return;

        // Request background location permission
        var hasPermission = await PlatformServiceManager.RequestBackgroundLocationPermissionAsync();

        if (!hasPermission)
        {
            System.Diagnostics.Debug.WriteLine("[LocationService] Background location permission denied");
            return;
        }

        // Request battery optimization exemption (Android)
        await PlatformServiceManager.DisableBatteryOptimizationAsync();

        _isRunning = true;
        _cts = new CancellationTokenSource();

        // Start platform-specific foreground service
        PlatformServiceManager.StartPlatformService();

        // Start the location tracking task
        _locationTask = TrackLocationAsync(_cts.Token);

        // Notify listeners
        ServiceStatusChanged?.Invoke(true);


        System.Diagnostics.Debug.WriteLine("[LocationService] Started successfully");
    }

    public static async Task StopAsync()
    {
        if (!_isRunning) return;

        _isRunning = false;

        if (_cts != null)
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }

        if (_locationTask != null)
        {
            await _locationTask;
            _locationTask = null;
        }

        // Stop platform-specific service
        PlatformServiceManager.StopPlatformService();

        // Notify listeners
        ServiceStatusChanged?.Invoke(false);

  

        System.Diagnostics.Debug.WriteLine("[LocationService] Stopped");
    }

    private static async Task TrackLocationAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {

                // Get location
                var location = await GetCurrentLocationAsync();

                if (location != null)
                {
                    // Notify listeners
                    LocationUpdated?.Invoke(location.Latitude, location.Longitude);

                    // Send to server
                    await SendLocationToServerAsync(location.Latitude, location.Longitude);

                    System.Diagnostics.Debug.WriteLine(
                        $"[LocationService] 📍 Lat: {location.Latitude:F6}, Lon: {location.Longitude:F6}");
                }

                // Wait for next update
                await Task.Delay(TimeSpan.FromSeconds(UpdateIntervalSeconds), cancellationToken);
            }
            catch (OperationCanceledException)
            {
                // Service stopped
                break;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LocationService] ❌ Error: {ex.Message}");

                // Wait before retry
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        System.Diagnostics.Debug.WriteLine("[LocationService] Tracking loop ended");
    }

    private static async Task<Location> GetCurrentLocationAsync()
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.GetLocationAsync(request);

            return location;
        }
        catch (FeatureNotSupportedException)
        {
            System.Diagnostics.Debug.WriteLine("[LocationService] Geolocation not supported");
        }
        catch (FeatureNotEnabledException)
        {
            System.Diagnostics.Debug.WriteLine("[LocationService] Geolocation not enabled");
        }
        catch (PermissionException)
        {
            System.Diagnostics.Debug.WriteLine("[LocationService] Permission denied");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] Error getting location: {ex.Message}");
        }

        return null;
    }

    private static async Task SendLocationToServerAsync(double latitude, double longitude)
    {
        try
        {
            // TODO: Replace with your actual API endpoint
            // Example implementation:

            /*
            using System.Net.Http;
            using System.Text;
            using System.Text.Json;
            
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            
            var payload = new
            {
                DeviceId = Preferences.Get("device_id", Guid.NewGuid().ToString()),
                Latitude = latitude,
                Longitude = longitude,
                Timestamp = DateTime.UtcNow,
                Accuracy = "Medium",
                Platform = DeviceInfo.Platform.ToString(),
                AppVersion = AppInfo.VersionString
            };
            
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await client.PostAsync("https://your-api.com/api/location", content);
            
            if (response.IsSuccessStatusCode)
            {
                System.Diagnostics.Debug.WriteLine("[LocationService] ✅ Location sent successfully");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[LocationService] ⚠️ Server returned: {response.StatusCode}");
            }
            */

            // Simulate API call for demo
            await Task.Delay(100);

            System.Diagnostics.Debug.WriteLine(
                $"[LocationService] 📤 Sent to server: {latitude:F6}, {longitude:F6} at {DateTime.Now:HH:mm:ss}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] ❌ Failed to send location: {ex.Message}");
        }
    }
}