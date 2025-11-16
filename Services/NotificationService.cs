using Plugin.LocalNotification;
using System.Security.Cryptography;
using System.Text;

namespace MaintenanceMinder.Services;

public class NotificationService : INotificationService
{
    public async Task ScheduleNotificationAsync(int taskId, string title, string body, DateTime scheduleAt)
    {
        var notificationId = StableHash(taskId);
        
        var notification = new NotificationRequest
        {
            NotificationId = notificationId,
            Title = title,
            Description = body,
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = scheduleAt
            }
        };

        await LocalNotificationCenter.Current.Show(notification);
    }

    public async Task CancelNotificationAsync(int taskId)
    {
        var notificationId = StableHash(taskId);
        await LocalNotificationCenter.Current.Cancel(notificationId);
    }

    private static int StableHash(int taskId)
    {
        // Create a stable hash from taskId to use as notification ID
        using var sha = SHA256.Create();
        var bytes = BitConverter.GetBytes(taskId);
        var hash = sha.ComputeHash(bytes);
        return Math.Abs(BitConverter.ToInt32(hash, 0));
    }
}
