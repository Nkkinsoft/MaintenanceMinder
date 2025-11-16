using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceMinder.Data;
using MaintenanceMinder.Models;
using MaintenanceMinder.Services;
using MaintenanceMinder.Views;
using System.Collections.ObjectModel;

namespace MaintenanceMinder.ViewModels;

public partial class ItemsViewModel : BaseViewModel
{
    private readonly AppDatabase _database;
    private readonly IReminderEngine _reminderEngine;

    public ObservableCollection<Item> Items { get; } = new();

    public ItemsViewModel(AppDatabase database, IReminderEngine reminderEngine)
    {
        _database = database;
        _reminderEngine = reminderEngine;
        Title = "Items";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            Items.Clear();

            var items = await _database.GetItemsAsync();
            foreach (var item in items)
            {
                Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading items: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddSampleAsync()
    {
        try
        {
            var item = new Item
            {
                Name = "Car",
                Description = "Honda Civic 2020",
                Category = "Vehicle"
            };
            await _database.SaveItemAsync(item);

            var task = new MaintenanceTask
            {
                ItemId = item.Id,
                Name = "Oil Change",
                Description = "Regular oil change maintenance"
            };
            await _database.SaveTaskAsync(task);

            var schedule = new Schedule
            {
                TaskId = task.Id,
                ScheduleType = "TimeBased",
                TimeInterval = 3,
                TimeIntervalUnit = "months"
            };
            await _database.SaveScheduleAsync(schedule);

            await _reminderEngine.RecalculateRemindersAsync(task.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error adding sample: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task GoToDetailAsync(Item item)
    {
        await Shell.Current.GoToAsync($"{nameof(ItemDetailPage)}?id={item.Id}");
    }
}
