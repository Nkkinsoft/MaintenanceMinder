namespace MaintenanceMinder.Services;

public interface IReminderEngine
{
    Task RecalculateRemindersAsync(int taskId);
    Task SeedRemindersAsync();
}
