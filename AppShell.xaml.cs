using MaintenanceMinder.Views;

namespace MaintenanceMinder;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
        Routing.RegisterRoute(nameof(TaskEditPage), typeof(TaskEditPage));
    }
}
