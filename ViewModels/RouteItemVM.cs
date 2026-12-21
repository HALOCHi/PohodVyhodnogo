using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class RouteItemVM : ObservableState
{
    public RouteSummary Route { get; }

    public RouteItemVM(RouteSummary route)
    {
        Route = route ?? throw new ArgumentNullException(nameof(route));
    }

    public string Title => Route.Title;
    public string Region => Route.Region;
    public string CategoryRegionText => $"{Route.Category} · {Route.Region}";
    public string Difficulty => Route.Difficulty;
    public string ImageKey => Route.ImageKey;
    public string TrailCondition => Route.TrailCondition;
    public string TrailConditionTone => Route.TrailConditionTone;
    public string DistanceText => $"{Route.DistanceKm:0.#} км";
    public string ElevationText => $"+{Route.ElevationGainM} м";
    public string DurationText => Route.DurationText;

    public string GroupsText => Route.OpenGroupsCount switch
    {
        0 => "Открытых групп нет, можно собрать свою",
        1 => "Открыта 1 группа на выходные",
        _ => $"Открыто групп: {Route.OpenGroupsCount}"
    };
}

public class FilterChipVM : ObservableState
{
    private bool _isSelected;

    public string Title { get; }
    public ICommand SelectCommand { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public FilterChipVM(string title, bool isSelected, Action<FilterChipVM> onSelected)
    {
        Title = title;
        _isSelected = isSelected;
        SelectCommand = new ActionCommand(() => onSelected(this));
    }
}
