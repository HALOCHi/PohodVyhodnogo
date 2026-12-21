using System.Globalization;
using PohodVyhodnogo.Services;
using PohodVyhodnogo.ViewModels;

namespace PohodVyhodnogo.Pages;

public partial class JoinGroupPage : ContentPage, IJoinGroupPage
{
    private static readonly CultureInfo RuCulture = new("ru-RU");

    public JoinGroupPage(RouteDetails route, HikeGroup group)
    {
        InitializeComponent();
        BindingContext = new JoinGroupViewModel(this, route, group);
    }

    public Task<bool> ShowSuccessAndAskGoToTripsAsync(UserBooking booking)
    {
        string dateText = booking.HikeDate.ToString("ddd dd.MM, HH:mm", RuCulture);
        string details = $"{booking.RouteTitle}\n{dateText}\nСбор: {booking.MeetingPoint}";
        return DisplayAlertAsync("Вы в группе!", details, "В Мои походы", "Хорошо");
    }

    public async Task SwitchToMyTripsAsync()
    {
        await Navigation.PopToRootAsync();
        await Shell.Current.GoToAsync("//mytrips");
    }

    public Task GoBackAsync()
    {
        return Navigation.PopAsync();
    }

    public Task ShowMessageAsync(string title, string message)
    {
        return DisplayAlertAsync(title, message, "ОК");
    }
}