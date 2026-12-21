using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public interface IRoutesPage
{
    Task OpenRouteDetailsAsync(RouteSummary route);
    Task<bool> AskLocationPermissionAsync();
    Task ShowMessageAsync(string title, string message);
}

public interface IRouteDetailPage
{
    Task OpenJoinGroupAsync(RouteDetails route, HikeGroup group);
    Task OpenCreateHikeAsync(RouteDetails route);
    Task GoBackAsync();
    Task SwitchToMyTripsAsync();
    Task ShowMessageAsync(string title, string message);
}

public interface IJoinGroupPage
{
    Task<bool> ShowSuccessAndAskGoToTripsAsync(UserBooking booking);
    Task SwitchToMyTripsAsync();
    Task GoBackAsync();
    Task ShowMessageAsync(string title, string message);
}

public interface ICreateHikePage
{
    Task CloseAfterSaveAsync(UserBooking booking, bool isEdit);
    Task GoBackAsync();
    Task ShowMessageAsync(string title, string message);
}

public interface IMyTripsPage
{
    Task OpenRouteDetailsAsync(string routeId, string routeTitle);
    Task OpenCreateHikeAsync();
    Task OpenEditHikeAsync(UserBooking booking);
    Task<bool> ConfirmCancelAsync(bool isOrganizer);
    Task SwitchToRoutesTabAsync();
    Task ShowMessageAsync(string title, string message);
}

public interface IProfilePage
{
    void ApplyTheme(AppThemePreference themePreference);
    Task ShowMessageAsync(string title, string message);
}
