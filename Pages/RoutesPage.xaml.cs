using PohodVyhodnogo.Services;
using PohodVyhodnogo.ViewModels;

namespace PohodVyhodnogo.Pages;

public partial class RoutesPage : ContentPage, IRoutesPage
{
    private readonly RoutesViewModel _viewModel;

    public RoutesPage()
    {
        InitializeComponent();
        _viewModel = new RoutesViewModel(this);
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _viewModel.OnAppearingAsync();
    }

    public Task OpenRouteDetailsAsync(RouteSummary route)
    {
        return Navigation.PushAsync(new RouteDetailPage(route.Id, route.Title));
    }

    public Task<bool> AskLocationPermissionAsync()
    {
        return DisplayAlertAsync(
            "Доступ к геолокации",
            "Разрешить приложению определить ваш регион для подбора ближайших маршрутов?",
            "Разрешить",
            "Запретить");
    }

    public Task ShowMessageAsync(string title, string message)
    {
        return DisplayAlertAsync(title, message, "ОК");
    }
}
