using MaintenanceMinder.Data;
using MaintenanceMinder.Services;
using MaintenanceMinder.ViewModels;
using MaintenanceMinder.Views;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;

namespace MaintenanceMinder;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Register services
        builder.Services.AddSingleton<AppDatabase>();
        builder.Services.AddSingleton<INotificationService, NotificationService>();
        builder.Services.AddSingleton<IReminderEngine, ReminderEngine>();
        builder.Services.AddSingleton<IOcrService, OcrServiceStub>();

        // Register ViewModels
        builder.Services.AddTransient<UpcomingViewModel>();
        builder.Services.AddTransient<ItemsViewModel>();
        builder.Services.AddTransient<ItemDetailViewModel>();
        builder.Services.AddTransient<TaskEditViewModel>();

        // Register Views
        builder.Services.AddTransient<UpcomingPage>();
        builder.Services.AddTransient<ItemsPage>();
        builder.Services.AddTransient<ItemDetailPage>();
        builder.Services.AddTransient<TaskEditPage>();

        return builder.Build();
    }
}
