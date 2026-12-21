using System.Collections.ObjectModel;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class RouteDetailViewModel : ObservableState
{
    private readonly IRouteDetailPage _page;
    private readonly IRouteService _routeService;
    private readonly string _routeId;

    private bool _isLoading;
    private string _errorMessage = string.Empty;
    private RouteDetails? _details;

    public ObservableCollection<string> GearItems { get; } = new();
    public ObservableCollection<HikeGroupItemVM> Groups { get; } = new();

    public ICommand RetryCommand { get; }
    public ICommand GoBackCommand { get; }
    public ICommand QuickJoinCommand { get; }
    public ICommand CreateOwnGroupCommand { get; }

    public RouteDetailViewModel(IRouteDetailPage page, string routeId, string? initialTitle = null)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _routeId = routeId ?? throw new ArgumentNullException(nameof(routeId));
        _routeService = Context.RouteService;
        PageTitle = string.IsNullOrWhiteSpace(initialTitle) ? "Маршрут" : initialTitle;

        RetryCommand = new AsyncCommand(LoadDetailsAsync);
        GoBackCommand = new AsyncCommand(() => _page.GoBackAsync());
        QuickJoinCommand = new AsyncCommand(QuickJoinAsync);
        CreateOwnGroupCommand = new AsyncCommand(CreateOwnGroupAsync);
    }

    public string PageTitle { get; }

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

    public bool HasError => !IsLoading && !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool ShowContent => !IsLoading && !HasError && _details is not null;
    public bool HasNoGroups => ShowContent && Groups.Count == 0;

    public string ImageKey => _details?.ImageKey ?? "route_rocks.png";
    public string CategoryRegionText => _details is null ? string.Empty : $"{_details.Category} · {_details.Region}";
    public string Title => _details?.Title ?? PageTitle;
    public string Difficulty => _details?.Difficulty ?? string.Empty;
    public string TrailCondition => _details?.TrailCondition ?? string.Empty;
    public string TrailConditionTone => _details?.TrailConditionTone ?? "Ok";
    public string DistanceText => _details is null ? string.Empty : $"{_details.DistanceKm:0.#} км";
    public string ElevationText => _details is null ? string.Empty : $"{_details.ElevationGainM} м";
    public string DurationText => _details?.DurationText ?? string.Empty;
    public string TrailNote => _details?.TrailNote ?? string.Empty;
    public string MobileSignal => _details?.MobileSignal ?? string.Empty;
    public string StartPoint => _details?.StartPoint ?? string.Empty;
    public string Description => _details?.Description ?? string.Empty;

    public async Task LoadDetailsAsync()
    {
        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            _details = await _routeService.GetRouteDetailsAsync(_routeId);

            GearItems.Clear();
            foreach (string gear in _details.RecommendedGear)
            {
                GearItems.Add(gear);
            }

            Groups.Clear();
            foreach (HikeGroup group in _details.OpenGroups)
            {
                Groups.Add(new HikeGroupItemVM(group, OnJoinSpecificGroup));
            }

            NotifyAllDetails();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void OnJoinSpecificGroup(HikeGroup group)
    {
        if (_details is null || group.IsFull)
        {
            return;
        }

        _ = _page.OpenJoinGroupAsync(_details, group);
    }

    private async Task QuickJoinAsync()
    {
        if (_details is null)
        {
            return;
        }

        HikeGroup? available = _details.OpenGroups.FirstOrDefault(g => !g.IsFull);
        if (available is null)
        {
            await _page.ShowMessageAsync(
                "Нет открытых групп",
                "На этот маршрут сейчас нет свободных мест в группах. Вы можете собрать свою группу.");
            return;
        }

        await _page.OpenJoinGroupAsync(_details, available);
    }

    private async Task CreateOwnGroupAsync()
    {
        if (_details is null)
        {
            return;
        }

        await _page.OpenCreateHikeAsync(_details);
    }

    private void NotifyAllDetails()
    {
        Notify(nameof(ShowContent));
        Notify(nameof(HasNoGroups));
        Notify(nameof(ImageKey));
        Notify(nameof(CategoryRegionText));
        Notify(nameof(Title));
        Notify(nameof(Difficulty));
        Notify(nameof(TrailCondition));
        Notify(nameof(TrailConditionTone));
        Notify(nameof(DistanceText));
        Notify(nameof(ElevationText));
        Notify(nameof(DurationText));
        Notify(nameof(TrailNote));
        Notify(nameof(MobileSignal));
        Notify(nameof(StartPoint));
        Notify(nameof(Description));
    }
}
