using System.Collections.ObjectModel;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class RoutesViewModel : ObservableState
{
    private readonly IRoutesPage _page;
    private readonly IRouteService _routeService;
    private readonly IProfileService _profileService;

    private bool _isInitializing;
    private bool _isLoading;
    private string _errorMessage = string.Empty;
    private bool _isOfflineCached;
    private string _searchQuery = string.Empty;
    private string _selectedRegion = "Все регионы";
    private string _selectedCategory = "Все";
    private string _selectedDifficulty = "Любая";
    private RouteItemVM? _selectedRoute;
    private bool _showLocationBanner;
    private string _locationNotice = string.Empty;

    public ObservableCollection<RouteItemVM> Routes { get; } = new();
    public ObservableCollection<string> Regions { get; } = new();
    public ObservableCollection<FilterChipVM> CategoryChips { get; } = new();
    public ObservableCollection<FilterChipVM> DifficultyChips { get; } = new();

    public ICommand SearchCommand { get; }
    public ICommand RetryCommand { get; }
    public ICommand ResetFiltersCommand { get; }
    public ICommand RequestLocationCommand { get; }
    public ICommand DismissLocationBannerCommand { get; }

    public RoutesViewModel(IRoutesPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _routeService = Context.RouteService;
        _profileService = Context.ProfileService;

        SearchCommand = new AsyncCommand(LoadRoutesAsync);
        RetryCommand = new AsyncCommand(LoadRoutesAsync);
        ResetFiltersCommand = new AsyncCommand(ResetFiltersAsync);
        RequestLocationCommand = new AsyncCommand(RequestLocationAsync);
        DismissLocationBannerCommand = new ActionCommand(DismissLocationBanner);

        InitChips();
        SyncProfilePreferences();
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                Notify(nameof(ShowContent));
                Notify(nameof(HasFullScreenError));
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
                Notify(nameof(HasFullScreenError));
                Notify(nameof(ShowContent));
            }
        }
    }

    public bool IsOfflineCached
    {
        get => _isOfflineCached;
        private set => SetProperty(ref _isOfflineCached, value);
    }

    public bool HasFullScreenError => !IsLoading && !string.IsNullOrWhiteSpace(ErrorMessage) && !IsOfflineCached;
    public bool ShowContent => !IsLoading && !HasFullScreenError;

    public string RoutesCountText
    {
        get
        {
            int n = Routes.Count;
            string word = (n % 10 == 1 && n % 100 != 11)
                ? "маршрут"
                : (n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 10 || n % 100 >= 20))
                    ? "маршрута"
                    : "маршрутов";
            return $"{n} {word} · ближайшие выходные";
        }
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value) && string.IsNullOrWhiteSpace(value) && !_isInitializing)
            {
                _ = LoadRoutesAsync();
            }
        }
    }

    public string SelectedRegion
    {
        get => _selectedRegion;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            if (SetProperty(ref _selectedRegion, value) && !_isInitializing)
            {
                _ = LoadRoutesAsync();
            }
        }
    }

    public RouteItemVM? SelectedRoute
    {
        get => _selectedRoute;
        set
        {
            if (SetProperty(ref _selectedRoute, value) && value is not null)
            {
                _ = OpenSelectedRouteAsync(value);
            }
        }
    }

    public bool ShowLocationBanner
    {
        get => _showLocationBanner;
        private set => SetProperty(ref _showLocationBanner, value);
    }

    public string LocationNotice
    {
        get => _locationNotice;
        private set
        {
            if (SetProperty(ref _locationNotice, value))
            {
                Notify(nameof(HasLocationNotice));
            }
        }
    }

    public bool HasLocationNotice => !string.IsNullOrWhiteSpace(LocationNotice);

    public async Task OnAppearingAsync()
    {
        SyncProfilePreferences();

        if (Regions.Count == 0)
        {
            await LoadInitialAsync();
        }
        else
        {
            await LoadRoutesAsync();
        }
    }

    public async Task LoadInitialAsync()
    {
        _isInitializing = true;
        IsLoading = true;
        ErrorMessage = string.Empty;
        IsOfflineCached = false;

        try
        {
            IReadOnlyList<string> regions = await _routeService.GetRegionsAsync();
            Regions.Clear();
            foreach (string region in regions)
            {
                Regions.Add(region);
            }

            if (!Regions.Contains(SelectedRegion) && Regions.Count > 0)
            {
                SelectedRegion = Regions[0];
            }

            await LoadRoutesCoreAsync();
        }
        catch (Exception ex)
        {
            HandleLoadFailure(ex);
        }
        finally
        {
            _isInitializing = false;
            IsLoading = false;
        }
    }

    public async Task LoadRoutesAsync()
    {
        IsLoading = true;
        ErrorMessage = string.Empty;
        IsOfflineCached = false;

        try
        {
            if (Regions.Count == 0)
            {
                IReadOnlyList<string> regions = await _routeService.GetRegionsAsync();
                Regions.Clear();
                foreach (string region in regions)
                {
                    Regions.Add(region);
                }
            }

            await LoadRoutesCoreAsync();
        }
        catch (Exception ex)
        {
            HandleLoadFailure(ex);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadRoutesCoreAsync()
    {
        IReadOnlyList<RouteSummary> items = await _routeService.GetRoutesAsync(
            region: SelectedRegion,
            category: _selectedCategory,
            difficulty: _selectedDifficulty,
            searchQuery: SearchQuery
        );

        Routes.Clear();
        foreach (RouteSummary item in items)
        {
            Routes.Add(new RouteItemVM(item));
        }

        Notify(nameof(RoutesCountText));
    }

    private void HandleLoadFailure(Exception ex)
    {
        ErrorMessage = ex.Message;

        // Если список уже был загружен ранее, показываем офлайн-баннер поверх сохранённых маршрутов
        if (Routes.Count > 0)
        {
            IsOfflineCached = true;
        }
        else
        {
            IsOfflineCached = false;
        }

        Notify(nameof(HasFullScreenError));
        Notify(nameof(ShowContent));
    }

    private void InitChips()
    {
        string[] categories = { "Все", "Скалы", "Лес", "Озёра", "Горы" };
        foreach (string cat in categories)
        {
            CategoryChips.Add(new FilterChipVM(cat, cat == "Все", OnCategorySelected));
        }

        string[] difficulties = { "Любая", "Лёгкий", "Средний", "Сложный" };
        foreach (string diff in difficulties)
        {
            DifficultyChips.Add(new FilterChipVM(diff, diff == "Любая", OnDifficultySelected));
        }
    }

    private void OnCategorySelected(FilterChipVM selected)
    {
        _selectedCategory = selected.Title;
        foreach (FilterChipVM chip in CategoryChips)
        {
            chip.IsSelected = chip == selected;
        }

        _ = LoadRoutesAsync();
    }

    private void OnDifficultySelected(FilterChipVM selected)
    {
        _selectedDifficulty = selected.Title;
        foreach (FilterChipVM chip in DifficultyChips)
        {
            chip.IsSelected = chip == selected;
        }

        _ = LoadRoutesAsync();
    }

    private async Task ResetFiltersAsync()
    {
        _isInitializing = true;
        SearchQuery = string.Empty;
        SelectedRegion = "Все регионы";
        _selectedCategory = "Все";
        _selectedDifficulty = "Любая";

        foreach (FilterChipVM chip in CategoryChips)
        {
            chip.IsSelected = chip.Title == "Все";
        }

        foreach (FilterChipVM chip in DifficultyChips)
        {
            chip.IsSelected = chip.Title == "Любая";
        }

        _isInitializing = false;
        await LoadRoutesAsync();
    }

    private async Task RequestLocationAsync()
    {
        bool granted = await _page.AskLocationPermissionAsync();
        UserProfile current = _profileService.GetProfile();

        if (granted)
        {
            _profileService.SaveProfile(current with
            {
                LocationPermissionGranted = true,
                DefaultRegion = "Свердловская область"
            });

            ShowLocationBanner = false;
            LocationNotice = string.Empty;
            SelectedRegion = "Свердловская область";
        }
        else
        {
            ShowLocationBanner = false;
            LocationNotice = "Не удалось определить регион. Показаны все регионы, выберите свой вручную.";
        }
    }

    private void DismissLocationBanner()
    {
        ShowLocationBanner = false;
        LocationNotice = "Показаны все регионы. Выберите свой вручную в списке выше.";
    }

    private void SyncProfilePreferences()
    {
        UserProfile profile = _profileService.GetProfile();
        ShowLocationBanner = !profile.LocationPermissionGranted && string.IsNullOrWhiteSpace(LocationNotice);

        if (!string.IsNullOrWhiteSpace(profile.DefaultRegion) && Regions.Count == 0)
        {
            _selectedRegion = profile.DefaultRegion;
            Notify(nameof(SelectedRegion));
        }
    }

    private async Task OpenSelectedRouteAsync(RouteItemVM item)
    {
        try
        {
            await _page.OpenRouteDetailsAsync(item.Route);
        }
        finally
        {
            SelectedRoute = null;
        }
    }
}
