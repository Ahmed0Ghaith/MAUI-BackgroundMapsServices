using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackgroundMapsServices.Platforms.Android;

[Service(ForegroundServiceType = ForegroundService.TypeLocation)]
public class LocationForegroundService : Service
{
    private const int NotificationId = 9000;
    private const string ChannelId = "location_service_channel";
    private const string ChannelName = "Location Tracking Service";

    public override IBinder OnBind(Intent intent)
    {
        return null;
    }

    public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
    {
        var action = intent?.Action;

        if (action == "START_SERVICE")
        {
            StartForegroundService();
        }
        else if (action == "STOP_SERVICE")
        {
            StopForegroundService();
        }

        return StartCommandResult.Sticky;
    }

    private void StartForegroundService()
    {
        CreateNotificationChannel();

        var notification = CreateNotification();
        StartForeground(NotificationId, notification);

        System.Diagnostics.Debug.WriteLine("[ForegroundService] Started");
    }

    private void StopForegroundService()
    {
        StopForeground(true);
        StopSelf();

        System.Diagnostics.Debug.WriteLine("[ForegroundService] Stopped");
    }

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(
                ChannelId,
                ChannelName,
                NotificationImportance.Low)
            {
                Description = "Location tracking notification"
            };

            var notificationManager = GetSystemService(NotificationService) as NotificationManager;
            notificationManager?.CreateNotificationChannel(channel);
        }
    }

    private Notification CreateNotification()
    {
        var intent = new Intent(this, typeof(MainActivity));
        intent.SetFlags(ActivityFlags.SingleTop);

        var pendingIntent = PendingIntent.GetActivity(
            this,
            0,
            intent,
            PendingIntentFlags.Immutable);

        var builder = new NotificationCompat.Builder(this, ChannelId)
            .SetContentTitle("Location Tracker Active")
            .SetContentText("Tracking your location in the background")
            .SetSmallIcon(Resource.Drawable.notification_icon_background)
            .SetOngoing(true)
            .SetContentIntent(pendingIntent)
            .SetPriority(NotificationCompat.PriorityLow);

        return builder.Build();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        System.Diagnostics.Debug.WriteLine("[ForegroundService] Destroyed");
    }
}

// Helper class to start/stop the service
public static class AndroidLocationService
{
    public static void Start(Context context)
    {
        var intent = new Intent(context, typeof(LocationForegroundService));
        intent.SetAction("START_SERVICE");

        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            context.StartForegroundService(intent);
        }
        else
        {
            context.StartService(intent);
        }
    }

    public static void Stop(Context context)
    {
        var intent = new Intent(context, typeof(LocationForegroundService));
        intent.SetAction("STOP_SERVICE");
        context.StartService(intent);
    }
}