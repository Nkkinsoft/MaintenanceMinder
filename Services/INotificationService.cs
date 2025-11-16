namespace MaintenanceMinder.Services;

public interface INotificationService
{
    Task ScheduleNotificationAsync(int taskId, string title, string body, DateTime scheduleAt);
    Task CancelNotificationAsync(int taskId);
}
