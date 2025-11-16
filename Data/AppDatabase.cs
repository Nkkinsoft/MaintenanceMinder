using MaintenanceMinder.Models;
using SQLite;

namespace MaintenanceMinder.Data;

public class AppDatabase
{
    private SQLiteAsyncConnection? _database;

    public async Task InitializeAsync()
    {
        if (_database is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "maintenanceminder.db");
        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<Item>();
        await _database.CreateTableAsync<MaintenanceTask>();
        await _database.CreateTableAsync<Schedule>();
        await _database.CreateTableAsync<LogEntry>();
        await _database.CreateTableAsync<Reminder>();
    }

    private async Task EnsureInitializedAsync()
    {
        if (_database is null)
            await InitializeAsync();
    }

    // Item methods
    public async Task<List<Item>> GetItemsAsync()
    {
        await EnsureInitializedAsync();
        return await _database!.Table<Item>().ToListAsync();
    }

    public async Task<Item?> GetItemAsync(int id)
    {
        await EnsureInitializedAsync();
        return await _database!.Table<Item>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveItemAsync(Item item)
    {
        await EnsureInitializedAsync();
        if (item.Id != 0)
            return await _database!.UpdateAsync(item);
        else
            return await _database!.InsertAsync(item);
    }

    public async Task<int> DeleteItemAsync(Item item)
    {
        await EnsureInitializedAsync();
        return await _database!.DeleteAsync(item);
    }

    // MaintenanceTask methods
    public async Task<List<MaintenanceTask>> GetTasksAsync(int itemId)
    {
        await EnsureInitializedAsync();
        return await _database!.Table<MaintenanceTask>()
            .Where(t => t.ItemId == itemId)
            .ToListAsync();
    }

    public async Task<MaintenanceTask?> GetTaskAsync(int id)
    {
        await EnsureInitializedAsync();
        return await _database!.Table<MaintenanceTask>().Where(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveTaskAsync(MaintenanceTask task)
    {
        await EnsureInitializedAsync();
        if (task.Id != 0)
            return await _database!.UpdateAsync(task);
        else
            return await _database!.InsertAsync(task);
    }

    public async Task<int> DeleteTaskAsync(MaintenanceTask task)
    {
        await EnsureInitializedAsync();
        return await _database!.DeleteAsync(task);
    }

    // Schedule methods
    public async Task<Schedule?> GetScheduleByTaskIdAsync(int taskId)
    {
        await EnsureInitializedAsync();
        return await _database!.Table<Schedule>()
            .Where(s => s.TaskId == taskId)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveScheduleAsync(Schedule schedule)
    {
        await EnsureInitializedAsync();
        if (schedule.Id != 0)
            return await _database!.UpdateAsync(schedule);
        else
            return await _database!.InsertAsync(schedule);
    }

    // LogEntry methods
    public async Task<List<LogEntry>> GetLogEntriesAsync(int taskId)
    {
        await EnsureInitializedAsync();
        return await _database!.Table<LogEntry>()
            .Where(l => l.TaskId == taskId)
            .OrderByDescending(l => l.CompletedAt)
            .ToListAsync();
    }

    public async Task<int> SaveLogEntryAsync(LogEntry logEntry)
    {
        await EnsureInitializedAsync();
        if (logEntry.Id != 0)
            return await _database!.UpdateAsync(logEntry);
        else
            return await _database!.InsertAsync(logEntry);
    }

    // Reminder methods
    public async Task<List<Reminder>> GetUpcomingRemindersAsync()
    {
        await EnsureInitializedAsync();
        return await _database!.Table<Reminder>()
            .Where(r => !r.IsDismissed)
            .OrderBy(r => r.NextDueAt)
            .ToListAsync();
    }

    public async Task<Reminder?> GetReminderByTaskIdAsync(int taskId)
    {
        await EnsureInitializedAsync();
        return await _database!.Table<Reminder>()
            .Where(r => r.TaskId == taskId)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveReminderAsync(Reminder reminder)
    {
        await EnsureInitializedAsync();
        if (reminder.Id != 0)
            return await _database!.UpdateAsync(reminder);
        else
            return await _database!.InsertAsync(reminder);
    }

    public async Task<int> DeleteReminderAsync(Reminder reminder)
    {
        await EnsureInitializedAsync();
        return await _database!.DeleteAsync(reminder);
    }
}
