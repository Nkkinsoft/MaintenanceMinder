# MaintenanceMinder

A cross-platform .NET MAUI application for tracking and managing maintenance schedules for items like vehicles, appliances, and equipment.

## Overview

MaintenanceMinder helps users track maintenance tasks for various items by:
- Creating items (vehicles, appliances, equipment, etc.)
- Defining maintenance tasks for each item
- Setting up time-based schedules (days, weeks, months, years)
- Receiving notifications when maintenance is due
- Logging completed maintenance activities
- Viewing upcoming maintenance tasks with overdue highlighting

## Architecture

The application follows the Model-View-ViewModel (MVVM) pattern with:
- **Models**: Data entities (Item, MaintenanceTask, Schedule, LogEntry, Reminder)
- **Views**: XAML-based UI pages
- **ViewModels**: Business logic and data binding using CommunityToolkit.Mvvm
- **Data**: SQLite database layer for local storage
- **Services**: Notification management, reminder engine, OCR stub

## Prerequisites

- .NET 8.0 SDK or later
- .NET MAUI workload installed
- Platform-specific development tools:
  - **Android**: Android SDK (API 21+)
  - **iOS**: Xcode (macOS only)
  - **macOS**: Xcode
  - **Windows**: Windows 10.0.19041.0 or later

## Setup

### 1. Install .NET MAUI Workload

```bash
dotnet workload install maui
```

### 2. Clone the Repository

```bash
git clone https://github.com/Nkkinsoft/MaintenanceMinder.git
cd MaintenanceMinder
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Add Fonts (Optional)

Download OpenSans fonts from [Google Fonts](https://fonts.google.com/specimen/Open+Sans) and place them in `Resources/Fonts/`:
- OpenSans-Regular.ttf
- OpenSans-Semibold.ttf

## NuGet Packages

The project uses the following key packages:
- **CommunityToolkit.Mvvm** (8.2.2): MVVM helpers and source generators
- **sqlite-net-pcl** (1.9.172): SQLite database access
- **Plugin.LocalNotification** (11.1.4): Cross-platform local notifications
- **Microsoft.Maui.Controls** (8.0.91): MAUI framework

## Running the Application

### Android

```bash
dotnet build -t:Run -f net8.0-android
```

### iOS (macOS only)

```bash
dotnet build -t:Run -f net8.0-ios
```

### macOS (macOS only)

```bash
dotnet build -t:Run -f net8.0-maccatalyst
```

### Windows

```bash
dotnet build -t:Run -f net8.0-windows10.0.19041.0
```

## Project Structure

```
MaintenanceMinder/
├── Data/
│   └── AppDatabase.cs              # SQLite database management
├── Models/
│   ├── Item.cs                     # Item entity
│   ├── MaintenanceTask.cs          # Task entity
│   ├── Schedule.cs                 # Schedule entity
│   ├── LogEntry.cs                 # Maintenance log entity
│   └── Reminder.cs                 # Reminder entity
├── Services/
│   ├── INotificationService.cs     # Notification service interface
│   ├── NotificationService.cs      # Notification implementation
│   ├── IReminderEngine.cs          # Reminder engine interface
│   ├── ReminderEngine.cs           # Reminder calculation logic
│   ├── IOcrService.cs              # OCR service interface
│   └── OcrServiceStub.cs           # OCR stub implementation
├── ViewModels/
│   ├── BaseViewModel.cs            # Base ViewModel with common properties
│   ├── UpcomingViewModel.cs        # Upcoming tasks view logic
│   ├── ItemsViewModel.cs           # Items list view logic
│   ├── ItemDetailViewModel.cs      # Item detail view logic
│   └── TaskEditViewModel.cs        # Task editing view logic
├── Views/
│   ├── UpcomingPage.xaml           # Upcoming tasks view
│   ├── ItemsPage.xaml              # Items list view
│   ├── ItemDetailPage.xaml         # Item detail view
│   └── TaskEditPage.xaml           # Task editing view
├── Platforms/
│   ├── Android/
│   │   └── AndroidManifest.xml     # Android permissions
│   └── iOS/
│       └── Info.plist              # iOS configuration
├── Resources/
│   ├── Styles/                     # XAML styles and colors
│   ├── Fonts/                      # Application fonts
│   ├── Images/                     # Image assets
│   ├── AppIcon/                    # App icon
│   └── Splash/                     # Splash screen
├── App.xaml                        # Application resources
├── AppShell.xaml                   # Shell navigation
├── MauiProgram.cs                  # Application startup
└── MaintenanceMinder.csproj        # Project file
```

## Features

### Current Features

1. **Item Management**
   - Create and edit items (vehicles, appliances, etc.)
   - Categorize items
   - View item details

2. **Task Scheduling**
   - Define maintenance tasks for items
   - Set time-based schedules (days, weeks, months, years)
   - View task schedules

3. **Reminders**
   - Automatic reminder calculation
   - Local notifications for due tasks
   - Overdue task highlighting (red text)

4. **Maintenance Logging**
   - Mark tasks as complete
   - Automatic schedule recalculation
   - Maintenance history tracking

5. **Sample Data**
   - Quick "Add Sample" button to create demo item with task

### Upcoming Features

- **Usage-Based Schedules**: Track maintenance by mileage, hours, etc.
- **OCR Implementation**: Extract data from receipts and manuals
- **Cloud Sync**: Backup and sync across devices
- **Sharing**: Share items and tasks with family/team
- **Advanced Notifications**: Customizable notification timing
- **Reports**: Maintenance history and cost tracking
- **Export/Import**: Data backup and restore

## Development

### Database Initialization

The database is automatically initialized on app startup in `App.xaml.cs`:

```csharp
public App(AppDatabase database)
{
    InitializeComponent();
    MainPage = new AppShell();
    
    Task.Run(async () => await database.InitializeAsync());
}
```

### Adding a Sample Item

Use the "Add Sample" button in the Items page to create:
- A Car item (Honda Civic 2020)
- An Oil Change task
- A 3-month schedule
- Automatic reminder calculation

## Platform Permissions

### Android
- `POST_NOTIFICATIONS`: Show notifications
- `SCHEDULE_EXACT_ALARM`: Schedule exact time notifications

### iOS
- Background processing for notification handling

## Contributing

Contributions are welcome! Please follow these guidelines:
1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- Built with [.NET MAUI](https://dotnet.microsoft.com/apps/maui)
- Uses [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- Database powered by [SQLite](https://www.sqlite.org/)
- Notifications via [Plugin.LocalNotification](https://github.com/thudugala/Plugin.LocalNotification)

## Support

For issues, questions, or suggestions, please open an issue on the [GitHub repository](https://github.com/Nkkinsoft/MaintenanceMinder/issues).
