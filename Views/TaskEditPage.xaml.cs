using MaintenanceMinder.ViewModels;

namespace MaintenanceMinder.Views;

public partial class TaskEditPage : ContentPage
{
    public TaskEditPage(TaskEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
