namespace PohodVyhodnogo.Services;

public class ServiceNetworkException : Exception
{
    public ServiceNetworkException(string message) : base(message)
    {
    }
}

public interface IRouteService
{
    Task<IReadOnlyList<string>> GetRegionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RouteSummary>> GetRoutesAsync(
        string? region = null,
        string? category = null,
        string? difficulty = null,
        string? searchQuery = null,
        CancellationToken cancellationToken = default);
    Task<RouteDetails> GetRouteDetailsAsync(string routeId, CancellationToken cancellationToken = default);
}

public interface IBookingService
{
    Task<IReadOnlyList<UserBooking>> GetMyBookingsAsync(CancellationToken cancellationToken = default);
    Task<UserBooking> JoinGroupAsync(JoinGroupRequest request, CancellationToken cancellationToken = default);
    Task<UserBooking> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken = default);
    Task<UserBooking> UpdateGroupAsync(UpdateGroupRequest request, CancellationToken cancellationToken = default);
    Task CancelBookingAsync(string bookingId, CancellationToken cancellationToken = default);
    Task RestoreBookingAsync(UserBooking booking, CancellationToken cancellationToken = default);
}

public interface IProfileService
{
    UserProfile GetProfile();
    void SaveProfile(UserProfile profile);
    bool SimulateNetworkError { get; set; }
    void ResetDemoData();
}
