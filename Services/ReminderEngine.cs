using MaintenanceMinder.Data;
using MaintenanceMinder.Models;

namespace MaintenanceMinder.Services;

public class ReminderEngine : IReminderEngine
{
    private readonly AppDatabase _database;
    private readonly INotificationService _notificationService;

    public ReminderEngine(AppDatabase database, INotificationService notificationService)
    {
        _database = database;
        _notificationService = notificationService;
    }

    public async Task RecalculateRemindersAsync(int taskId)
    {
        var task = await _database.GetTaskAsync(taskId);
        if (task == null)
            return;

        var schedule = await _database.GetScheduleByTaskIdAsync(taskId);
        if (schedule == null)
            return;

        // Only handle time-based schedules for now
        if (schedule.ScheduleType != "TimeBased")
            return;

        DateTime nextDue;
        
        if (schedule.LastCompletedAt.HasValue)
        {
            nextDue = CalculateNextDueDate(schedule.LastCompletedAt.Value, 
                schedule.TimeInterval ?? 1, 
                schedule.TimeIntervalUnit ?? "days");
        }
        else
        {
            // If never completed, schedule from now
            nextDue = CalculateNextDueDate(DateTime.Now, 
                schedule.TimeInterval ?? 1, 
                schedule.TimeIntervalUnit ?? "days");
        }

        // Update or create reminder
        var reminder = await _database.GetReminderByTaskIdAsync(taskId);
        if (reminder == null)
        {
            reminder = new Reminder
            {
                TaskId = taskId,
                NextDueAt = nextDue,
                IsDismissed = false
            };
        }
        else
        {
            reminder.NextDueAt = nextDue;
            reminder.IsDismissed = false;
        }

        await _database.SaveReminderAsync(reminder);

        // Schedule notification
        var item = await _database.GetItemAsync(task.ItemId);
        var notificationTitle = $"{task.Name} Due";
        var notificationBody = item != null 
            ? $"{task.Name} for {item.Name} is due for maintenance"
            : $"{task.Name} is due for maintenance";

        await _notificationService.ScheduleNotificationAsync(taskId, notificationTitle, notificationBody, nextDue);
    }

    public async Task SeedRemindersAsync()
    {
        var items = await _database.GetItemsAsync();
        
        foreach (var item in items)
        {
            var tasks = await _database.GetTasksAsync(item.Id);
            foreach (var task in tasks)
            {
                await RecalculateRemindersAsync(task.Id);
            }
        }
    }

    private DateTime CalculateNextDueDate(DateTime baseDate, int interval, string unit)
    {
        return unit.ToLower() switch
        {
            "days" => baseDate.AddDays(interval),
            "weeks" => baseDate.AddDays(interval * 7),
            "months" => baseDate.AddMonths(interval),
            "years" => baseDate.AddYears(interval),
            _ => baseDate.AddDays(interval)
        };
    }
}
