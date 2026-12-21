namespace PohodVyhodnogo.Services;

public class ApiRouteService : IRouteService
{
    private readonly HttpClient _httpClient;

    public ApiRouteService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public Task<IReadOnlyList<string>> GetRegionsAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task<IReadOnlyList<RouteSummary>> GetRoutesAsync(
        string? region = null,
        string? category = null,
        string? difficulty = null,
        string? searchQuery = null,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task<RouteDetails> GetRouteDetailsAsync(string routeId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");
}

public class ApiBookingService : IBookingService
{
    private readonly HttpClient _httpClient;

    public ApiBookingService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public Task<IReadOnlyList<UserBooking>> GetMyBookingsAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task<UserBooking> JoinGroupAsync(JoinGroupRequest request, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task<UserBooking> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task<UserBooking> UpdateGroupAsync(UpdateGroupRequest request, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task CancelBookingAsync(string bookingId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");

    public Task RestoreBookingAsync(UserBooking booking, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Подключение к боевому API будет добавлено на следующем этапе.");
}
