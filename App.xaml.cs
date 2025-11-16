using MaintenanceMinder.Data;

namespace MaintenanceMinder;

public partial class App : Application
{
    public App(AppDatabase database)
    {
        InitializeComponent();

        MainPage = new AppShell();

        // Initialize database on startup
        Task.Run(async () =>
        {
            await database.InitializeAsync();
        });
    }
}
