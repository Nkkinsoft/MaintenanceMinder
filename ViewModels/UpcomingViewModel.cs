using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceMinder.Data;
using MaintenanceMinder.Models;
using MaintenanceMinder.Services;
using System.Collections.ObjectModel;

namespace MaintenanceMinder.ViewModels;

public partial class UpcomingViewModel : BaseViewModel
{
    private readonly AppDatabase _database;
    private readonly IReminderEngine _reminderEngine;

    public ObservableCollection<ReminderDisplay> Reminders { get; } = new();

    public UpcomingViewModel(AppDatabase database, IReminderEngine reminderEngine)
    {
        _database = database;
        _reminderEngine = reminderEngine;
        Title = "Upcoming";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            Reminders.Clear();

            var reminders = await _database.GetUpcomingRemindersAsync();

            foreach (var reminder in reminders)
            {
                var task = await _database.GetTaskAsync(reminder.TaskId);
                if (task != null)
                {
                    var item = await _database.GetItemAsync(task.ItemId);
                    var display = new ReminderDisplay
                    {
                        Reminder = reminder,
                        TaskName = task.Name,
                        ItemName = item?.Name ?? "Unknown",
                        IsOverdue = reminder.NextDueAt < DateTime.Today
                    };
                    Reminders.Add(display);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading reminders: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CompleteAsync(Reminder reminder)
    {
        try
        {
            var task = await _database.GetTaskAsync(reminder.TaskId);
            if (task == null)
                return;

            var schedule = await _database.GetScheduleByTaskIdAsync(task.Id);
            if (schedule != null)
            {
                schedule.LastCompletedAt = DateTime.Now;
                await _database.SaveScheduleAsync(schedule);
            }

            var logEntry = new LogEntry
            {
                TaskId = task.Id,
                CompletedAt = DateTime.Now
            };
            await _database.SaveLogEntryAsync(logEntry);

            await _reminderEngine.RecalculateRemindersAsync(task.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error completing task: {ex.Message}");
        }
    }
}

public class ReminderDisplay
{
    public Reminder Reminder { get; set; } = null!;
    public string TaskName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public bool IsOverdue { get; set; }
}
