using System.Collections.ObjectModel;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class MyTripsViewModel : ObservableState
{
    private readonly IMyTripsPage _page;
    private readonly IBookingService _bookingService;

    private readonly List<UserBooking> _allBookings = new();
    private UserBooking? _lastCancelledBooking;

    private bool _isLoading;
    private string _errorMessage = string.Empty;
    private bool _showHistory;

    public ObservableCollection<TripItemVM> Trips { get; } = new();

    public ICommand SelectUpcomingCommand { get; }
    public ICommand SelectHistoryCommand { get; }
    public ICommand CreateHikeCommand { get; }
    public ICommand FindRouteCommand { get; }
    public ICommand RetryCommand { get; }
    public ICommand UndoCancelCommand { get; }

    public MyTripsViewModel(IMyTripsPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _bookingService = Context.BookingService;

        SelectUpcomingCommand = new ActionCommand(() => SetTab(false));
        SelectHistoryCommand = new ActionCommand(() => SetTab(true));
        CreateHikeCommand = new AsyncCommand(() => _page.OpenCreateHikeAsync());
        FindRouteCommand = new AsyncCommand(() => _page.SwitchToRoutesTabAsync());
        RetryCommand = new AsyncCommand(LoadBookingsAsync);
        UndoCancelCommand = new AsyncCommand(UndoCancelAsync);
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                Notify(nameof(HasError));
                Notify(nameof(ShowContent));
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                Notify(nameof(HasError));
                Notify(nameof(ShowContent));
            }
        }
    }

    public bool ShowHistory
    {
        get => _showHistory;
        private set
        {
            if (SetProperty(ref _showHistory, value))
            {
                Notify(nameof(ShowUpcoming));
                Notify(nameof(EmptyTitle));
                Notify(nameof(EmptySubtitle));
                Notify(nameof(ShowFindRouteButton));
            }
        }
    }

    public bool ShowUpcoming => !ShowHistory;
    public bool HasError => !IsLoading && !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool ShowContent => !IsLoading && !HasError;
    public bool HasUndoBanner => _lastCancelledBooking is not null;

    public string UndoMessage => _lastCancelledBooking is null
        ? string.Empty
        : _lastCancelledBooking.IsOrganizer
            ? "Поход отменён"
            : "Запись отменена";

    public string EmptyTitle => ShowHistory ? "История пока пуста" : "Пока нет походов";

    public string EmptySubtitle => ShowHistory
        ? "Завершённые и отменённые выходы появятся здесь."
        : "Найдите маршрут и запишитесь в группу или соберите свою.";

    public bool ShowFindRouteButton => !ShowHistory;

    public async Task LoadBookingsAsync()
    {
        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            IReadOnlyList<UserBooking> items = await _bookingService.GetMyBookingsAsync();
            _allBookings.Clear();
            _allBookings.AddRange(items);
            ApplyTabFilter();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Trips.Clear();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void SetTab(bool showHistory)
    {
        ShowHistory = showHistory;
        ApplyTabFilter();
    }

    private void ApplyTabFilter()
    {
        Trips.Clear();
        IEnumerable<UserBooking> filtered = _allBookings.Where(b => b.IsHistory == ShowHistory);
        foreach (UserBooking booking in filtered)
        {
            Trips.Add(new TripItemVM(booking, OnOpenRoute, OnEditBooking, OnCancelBooking));
        }
    }

    private void OnOpenRoute(UserBooking booking)
    {
        _ = _page.OpenRouteDetailsAsync(booking.RouteId, booking.RouteTitle);
    }

    private void OnEditBooking(UserBooking booking)
    {
        _ = _page.OpenEditHikeAsync(booking);
    }

    private async void OnCancelBooking(UserBooking booking)
    {
        bool confirmed = await _page.ConfirmCancelAsync(booking.IsOrganizer);
        if (!confirmed)
        {
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            await _bookingService.CancelBookingAsync(booking.Id);
            _lastCancelledBooking = booking;
            Notify(nameof(HasUndoBanner));
            Notify(nameof(UndoMessage));
            await ReloadSilentlyAsync();
        }
        catch (Exception ex)
        {
            await _page.ShowMessageAsync("Ошибка отмены", ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task UndoCancelAsync()
    {
        if (_lastCancelledBooking is null)
        {
            return;
        }

        UserBooking toRestore = _lastCancelledBooking;
        IsLoading = true;
        try
        {
            await _bookingService.RestoreBookingAsync(toRestore);
            _lastCancelledBooking = null;
            Notify(nameof(HasUndoBanner));
            Notify(nameof(UndoMessage));
            await ReloadSilentlyAsync();
        }
        catch (Exception ex)
        {
            await _page.ShowMessageAsync("Не удалось вернуть запись", ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ReloadSilentlyAsync()
    {
        IReadOnlyList<UserBooking> items = await _bookingService.GetMyBookingsAsync();
        _allBookings.Clear();
        _allBookings.AddRange(items);
        ApplyTabFilter();
    }
}
