using MaintenanceMinder.ViewModels;

namespace MaintenanceMinder.Views;

public partial class UpcomingPage : ContentPage
{
    private readonly UpcomingViewModel _viewModel;

    public UpcomingPage(UpcomingViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsyncCommand.ExecuteAsync(null);
    }
}
