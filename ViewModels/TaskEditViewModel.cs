using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceMinder.Data;
using MaintenanceMinder.Models;
using MaintenanceMinder.Services;
using System.Collections.Generic;

namespace MaintenanceMinder.ViewModels;

public partial class TaskEditViewModel : BaseViewModel, IQueryAttributable
{
    private readonly AppDatabase _database;
    private readonly IReminderEngine _reminderEngine;

    [ObservableProperty]
    private MaintenanceTask taskModel = new();

    [ObservableProperty]
    private Schedule scheduleModel = new();

    public List<string> Units { get; } = new() { "days", "weeks", "months", "years" };

    private int _itemId;

    public TaskEditViewModel(AppDatabase database, IReminderEngine reminderEngine)
    {
        _database = database;
        _reminderEngine = reminderEngine;
        Title = "Edit Task";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("taskId") && int.TryParse(query["taskId"].ToString(), out var taskId))
        {
            Task.Run(async () => await LoadAsync(taskId));
        }
        else if (query.ContainsKey("itemId") && int.TryParse(query["itemId"].ToString(), out var itemId))
        {
            _itemId = itemId;
            TaskModel = new MaintenanceTask { ItemId = itemId };
            ScheduleModel = new Schedule
            {
                ScheduleType = "TimeBased",
                TimeInterval = 1,
                TimeIntervalUnit = "days"
            };
        }
    }

    private async Task LoadAsync(int taskId)
    {
        try
        {
            var task = await _database.GetTaskAsync(taskId);
            if (task != null)
            {
                TaskModel = task;
                _itemId = task.ItemId;
            }

            var schedule = await _database.GetScheduleByTaskIdAsync(taskId);
            if (schedule != null)
            {
                ScheduleModel = schedule;
            }
            else
            {
                ScheduleModel = new Schedule
                {
                    TaskId = taskId,
                    ScheduleType = "TimeBased",
                    TimeInterval = 1,
                    TimeIntervalUnit = "days"
                };
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading task: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            await _database.SaveTaskAsync(TaskModel);
            
            ScheduleModel.TaskId = TaskModel.Id;
            await _database.SaveScheduleAsync(ScheduleModel);

            await _reminderEngine.RecalculateRemindersAsync(TaskModel.Id);
            
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving task: {ex.Message}");
        }
    }
}
