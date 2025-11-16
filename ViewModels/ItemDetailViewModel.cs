using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaintenanceMinder.Data;
using MaintenanceMinder.Models;
using MaintenanceMinder.Views;
using System.Collections.ObjectModel;

namespace MaintenanceMinder.ViewModels;

public partial class ItemDetailViewModel : BaseViewModel, IQueryAttributable
{
    private readonly AppDatabase _database;

    [ObservableProperty]
    private Item item = new();

    public ObservableCollection<MaintenanceTask> Tasks { get; } = new();

    public ItemDetailViewModel(AppDatabase database)
    {
        _database = database;
        Title = "Item Details";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("id") && int.TryParse(query["id"].ToString(), out var id))
        {
            Task.Run(async () => await LoadAsync(id));
        }
    }

    [RelayCommand]
    private async Task LoadAsync(int id)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            
            var loadedItem = await _database.GetItemAsync(id);
            if (loadedItem != null)
            {
                Item = loadedItem;
                Title = Item.Name;
            }

            Tasks.Clear();
            var tasks = await _database.GetTasksAsync(id);
            foreach (var task in tasks)
            {
                Tasks.Add(task);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading item: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            await _database.SaveItemAsync(Item);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving item: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task GoToTaskEditAsync(MaintenanceTask? task)
    {
        if (task != null)
        {
            await Shell.Current.GoToAsync($"{nameof(TaskEditPage)}?taskId={task.Id}");
        }
        else
        {
            await Shell.Current.GoToAsync($"{nameof(TaskEditPage)}?itemId={Item.Id}");
        }
    }
}
