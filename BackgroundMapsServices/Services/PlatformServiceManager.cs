using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackgroundMapsServices.Services;


/// <summary>
/// Platform-specific service management
/// </summary>
public static class PlatformServiceManager
{
    public static void StartPlatformService()
    {
#if ANDROID
        var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity ??
                      Microsoft.Maui.ApplicationModel.Platform.AppContext;

        if (context != null)
        {
            Platforms.Android.AndroidLocationService.Start(context);
        }
#elif IOS
        // iOS background location is handled through Info.plist configuration
        // and the CLLocationManager with allowsBackgroundLocationUpdates
#endif
    }

    public static void StopPlatformService()
    {
#if ANDROID
        var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity ??
                      Microsoft.Maui.ApplicationModel.Platform.AppContext;

        if (context != null)
        {
            Platforms.Android.AndroidLocationService.Stop(context);
        }
#elif IOS
        // iOS cleanup is handled in the location service
#endif
    }

    public static async Task<bool> RequestBackgroundLocationPermissionAsync()
    {
#if ANDROID
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }

        if (status == PermissionStatus.Granted)
        {
            // Request background location permission for Android 10+
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Q)
            {
                var bgStatus = await Permissions.CheckStatusAsync<Permissions.LocationAlways>();

                if (bgStatus != PermissionStatus.Granted)
                {
                    bgStatus = await Permissions.RequestAsync<Permissions.LocationAlways>();
                    return bgStatus == PermissionStatus.Granted;
                }
            }

            return true;
        }

        return false;
#elif IOS
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }
        
        if (status == PermissionStatus.Granted)
        {
            var alwaysStatus = await Permissions.CheckStatusAsync<Permissions.LocationAlways>();
            
            if (alwaysStatus != PermissionStatus.Granted)
            {
                alwaysStatus = await Permissions.RequestAsync<Permissions.LocationAlways>();
                return alwaysStatus == PermissionStatus.Granted;
            }
            
            return true;
        }
        
        return false;
#else
        return true;
#endif
    }

    public static async Task DisableBatteryOptimizationAsync()
    {
#if ANDROID
        try
        {
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.M)
            {
                var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity ??
                              Microsoft.Maui.ApplicationModel.Platform.AppContext;

                if (context != null)
                {
                    var powerManager = context.GetSystemService(Android.Content.Context.PowerService)
                        as Android.OS.PowerManager;

                    var packageName = context.PackageName;

                    if (powerManager != null && !powerManager.IsIgnoringBatteryOptimizations(packageName))
                    {
                        var intent = new Android.Content.Intent();
                        intent.SetAction(Android.Provider.Settings.ActionRequestIgnoreBatteryOptimizations);
                        intent.SetData(Android.Net.Uri.Parse($"package:{packageName}"));

                        if (intent.ResolveActivity(context.PackageManager) != null)
                        {
                            context.StartActivity(intent);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[PlatformService] Battery optimization error: {ex.Message}");
        }
#endif
        await Task.CompletedTask;
    }
}