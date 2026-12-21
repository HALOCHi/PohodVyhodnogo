using PohodVyhodnogo.Services;
using PohodVyhodnogo.ViewModels;

namespace PohodVyhodnogo.Pages;

public partial class CreateHikePage : ContentPage, ICreateHikePage
{
    private readonly CreateHikeViewModel _viewModel;

    public CreateHikePage(string? preselectedRouteId = null, UserBooking? editingBooking = null)
    {
        InitializeComponent();
        _viewModel = new CreateHikeViewModel(this, preselectedRouteId, editingBooking);
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _viewModel.LoadRoutesAsync();
    }

    public async Task CloseAfterSaveAsync(UserBooking booking, bool isEdit)
    {
        string title = isEdit ? "Изменения сохранены" : "Группа создана!";
        string message = isEdit
            ? $"Поход «{booking.RouteTitle}» обновлён."
            : $"Вы создали группу на маршрут «{booking.RouteTitle}». Она появилась в разделе «Мои походы».";

        await DisplayAlertAsync(title, message, "Готово");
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
