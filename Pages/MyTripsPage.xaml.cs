using PohodVyhodnogo.Services;
using PohodVyhodnogo.ViewModels;

namespace PohodVyhodnogo.Pages;

public partial class MyTripsPage : ContentPage, IMyTripsPage
{
    private readonly MyTripsViewModel _viewModel;

    public MyTripsPage()
    {
        InitializeComponent();
        _viewModel = new MyTripsViewModel(this);
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _viewModel.LoadBookingsAsync();
    }

    public Task OpenRouteDetailsAsync(string routeId, string routeTitle)
    {
        return Navigation.PushAsync(new RouteDetailPage(routeId, routeTitle));
    }

    public Task OpenCreateHikeAsync()
    {
        return Navigation.PushAsync(new CreateHikePage());
    }

    public Task OpenEditHikeAsync(UserBooking booking)
    {
        return Navigation.PushAsync(new CreateHikePage(editingBooking: booking));
    }

    public Task<bool> ConfirmCancelAsync(bool isOrganizer)
    {
        if (isOrganizer)
        {
            return DisplayAlertAsync(
                "Отменить поход?",
                "Участники больше не смогут записаться в эту группу.",
                "Отменить",
                "Не сейчас");
        }

        return DisplayAlertAsync(
            "Отменить запись?",
            "Место освободится для других участников.",
            "Отменить",
            "Не сейчас");
    }

    public Task SwitchToRoutesTabAsync()
    {
        return Shell.Current.GoToAsync("//routes");
    }

    public Task ShowMessageAsync(string title, string message)
    {
        return DisplayAlertAsync(title, message, "ОК");
    }
}
