using PohodVyhodnogo.Services;
using PohodVyhodnogo.ViewModels;

namespace PohodVyhodnogo.Pages;

public partial class RouteDetailPage : ContentPage, IRouteDetailPage
{
    private readonly RouteDetailViewModel _viewModel;

    public RouteDetailPage(string routeId, string? initialTitle = null)
    {
        InitializeComponent();
        _viewModel = new RouteDetailViewModel(this, routeId, initialTitle);
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _viewModel.LoadDetailsAsync();
    }

    public Task OpenJoinGroupAsync(RouteDetails route, HikeGroup group)
    {
        return Navigation.PushAsync(new JoinGroupPage(route, group));
    }

    public Task OpenCreateHikeAsync(RouteDetails route)
    {
        return Navigation.PushAsync(new CreateHikePage(preselectedRouteId: route.Id));
    }

    public Task GoBackAsync()
    {
        return Navigation.PopAsync();
    }

    public async Task SwitchToMyTripsAsync()
    {
        await Navigation.PopToRootAsync();
        await Shell.Current.GoToAsync("//mytrips");
    }

    public Task ShowMessageAsync(string title, string message)
    {
        return DisplayAlertAsync(title, message, "ОК");
    }
}
