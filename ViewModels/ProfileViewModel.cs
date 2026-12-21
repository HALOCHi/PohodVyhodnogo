using System.Collections.ObjectModel;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class ProfileViewModel : ObservableState
{
    private readonly IProfilePage _page;
    private readonly IProfileService _profileService;
    private readonly IBookingService _bookingService;

    private string _fullName = string.Empty;
    private string _contact = string.Empty;
    private string _selectedRegion = "Все регионы";
    private AppThemePreference _themePreference = AppThemePreference.System;
    private bool _simulateNetworkError;
    private string _statusMessage = string.Empty;
    private int _tripsCount;
    private double _totalDistanceKm;

    public ObservableCollection<string> Regions { get; } = new()
    {
        "Все регионы",
        "Свердловская область",
        "Челябинская область",
        "Республика Башкортостан"
    };

    public ICommand SaveProfileCommand { get; }
    public ICommand ResetDemoCommand { get; }
    public ICommand SetLightThemeCommand { get; }
    public ICommand SetDarkThemeCommand { get; }
    public ICommand SetSystemThemeCommand { get; }

    public ProfileViewModel(IProfilePage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _profileService = Context.ProfileService;
        _bookingService = Context.BookingService;

        SaveProfileCommand = new ActionCommand(SaveProfile);
        ResetDemoCommand = new AsyncCommand(ResetDemoAsync);
        SetLightThemeCommand = new ActionCommand(() => SetTheme(AppThemePreference.Light));
        SetDarkThemeCommand = new ActionCommand(() => SetTheme(AppThemePreference.Dark));
        SetSystemThemeCommand = new ActionCommand(() => SetTheme(AppThemePreference.System));

        LoadFromService();
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (SetProperty(ref _fullName, value))
            {
                Notify(nameof(DisplayName));
                Notify(nameof(AvatarInitials));
            }
        }
    }

    public string DisplayName => string.IsNullOrWhiteSpace(FullName) ? "Участник Тропы" : FullName.Trim();

    public string AvatarInitials
    {
        get
        {
            string[] parts = DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return "ТР";
            }

            if (parts.Length == 1)
            {
                return parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant();
            }

            return $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant();
        }
    }

    public string Contact
    {
        get => _contact;
        set => SetProperty(ref _contact, value);
    }

    public string SelectedRegion
    {
        get => _selectedRegion;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                SetProperty(ref _selectedRegion, value);
            }
        }
    }

    public bool IsLightTheme => _themePreference == AppThemePreference.Light;
    public bool IsDarkTheme => _themePreference == AppThemePreference.Dark;
    public bool IsSystemTheme => _themePreference == AppThemePreference.System;

    public string TripsCountText => $"{_tripsCount}";
    public string TotalDistanceText => $"{_totalDistanceKm:0.#} км";

    public bool SimulateNetworkError
    {
        get => _simulateNetworkError;
        set
        {
            if (SetProperty(ref _simulateNetworkError, value))
            {
                _profileService.SimulateNetworkError = value;
                StatusMessage = value
                    ? "Включена имитация сбоя сети: запросы сервисов вернут ошибку."
                    : "Сетевой режим восстановлен.";
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                Notify(nameof(HasStatusMessage));
            }
        }
    }

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public void LoadFromService()
    {
        UserProfile profile = _profileService.GetProfile();
        FullName = profile.FullName;
        Contact = profile.Contact;
        SelectedRegion = Regions.Contains(profile.DefaultRegion) ? profile.DefaultRegion : "Все регионы";
        _themePreference = profile.ThemePreference;
        _simulateNetworkError = _profileService.SimulateNetworkError;

        Notify(nameof(IsLightTheme));
        Notify(nameof(IsDarkTheme));
        Notify(nameof(IsSystemTheme));
        Notify(nameof(SimulateNetworkError));
    }

    public async Task RefreshStatsAsync()
    {
        try
        {
            bool previousSim = _profileService.SimulateNetworkError;
            if (previousSim)
            {
                return;
            }

            IReadOnlyList<UserBooking> bookings = await _bookingService.GetMyBookingsAsync();
            var activeOrCompleted = bookings.Where(b => b.Status != "Отменена").ToList();
            _tripsCount = activeOrCompleted.Count;
            _totalDistanceKm = activeOrCompleted.Sum(b => b.DistanceKm);
            Notify(nameof(TripsCountText));
            Notify(nameof(TotalDistanceText));
        }
        catch
        {
            // При имитации сбоя оставляем предыдущую статистику без краша
        }
    }

    private void SetTheme(AppThemePreference preference)
    {
        _themePreference = preference;
        UserProfile current = _profileService.GetProfile();
        _profileService.SaveProfile(current with { ThemePreference = preference });

        Notify(nameof(IsLightTheme));
        Notify(nameof(IsDarkTheme));
        Notify(nameof(IsSystemTheme));
        _page.ApplyTheme(preference);
    }

    private void SaveProfile()
    {
        UserProfile current = _profileService.GetProfile();
        _profileService.SaveProfile(current with
        {
            FullName = FullName.Trim(),
            Contact = Contact.Trim(),
            DefaultRegion = SelectedRegion,
            ThemePreference = _themePreference
        });

        StatusMessage = "Данные профиля сохранены и будут подставляться в формы записи.";
    }

    private async Task ResetDemoAsync()
    {
        _profileService.ResetDemoData();
        LoadFromService();
        _page.ApplyTheme(AppThemePreference.System);
        await RefreshStatsAsync();
        StatusMessage = "Демо-данные и настройки сброшены к исходному состоянию.";
        await _page.ShowMessageAsync("Сброс выполнен", "Список маршрутов, групп и записей возвращён в исходное состояние.");
    }
}
