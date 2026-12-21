namespace PohodVyhodnogo.Services;

public class FakeRouteService : IRouteService
{
    private readonly FakeDataStore _store;

    public FakeRouteService(FakeDataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public async Task<IReadOnlyList<string>> GetRegionsAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(200, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        var regions = _store.Routes
            .Select(r => r.Region)
            .Distinct()
            .OrderBy(r => r)
            .ToList();

        regions.Insert(0, "Все регионы");
        return regions;
    }

    public async Task<IReadOnlyList<RouteSummary>> GetRoutesAsync(
        string? region = null,
        string? category = null,
        string? difficulty = null,
        string? searchQuery = null,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(450, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        IEnumerable<RouteRecord> query = _store.Routes;

        if (!string.IsNullOrWhiteSpace(region) && region != "Все регионы")
        {
            query = query.Where(r => string.Equals(r.Region, region, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "Все")
        {
            query = query.Where(r => string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(difficulty) && difficulty != "Любая")
        {
            query = query.Where(r => string.Equals(r.Difficulty, difficulty, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            string term = searchQuery.Trim();
            query = query.Where(r =>
                r.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.Region.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .Select(r => new RouteSummary(
                Id: r.Id,
                Title: r.Title,
                Region: r.Region,
                Category: r.Category,
                Difficulty: r.Difficulty,
                DistanceKm: r.DistanceKm,
                ElevationGainM: r.ElevationGainM,
                TrailCondition: r.TrailCondition,
                TrailConditionTone: r.TrailConditionTone,
                ImageKey: r.ImageKey,
                OpenGroupsCount: _store.Groups.Count(g => g.RouteId == r.Id && !g.IsFull)))
            .ToList();
    }

    public async Task<RouteDetails> GetRouteDetailsAsync(string routeId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(routeId))
        {
            throw new ArgumentException("Не указан идентификатор маршрута.", nameof(routeId));
        }

        await Task.Delay(400, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        RouteRecord? route = _store.Routes.FirstOrDefault(r => r.Id == routeId);
        if (route is null)
        {
            throw new KeyNotFoundException($"Маршрут с идентификатором '{routeId}' не найден.");
        }

        var groups = _store.Groups
            .Where(g => g.RouteId == routeId)
            .OrderBy(g => g.HikeDate)
            .ToList();

        return new RouteDetails(
            Id: route.Id,
            Title: route.Title,
            Region: route.Region,
            Category: route.Category,
            Difficulty: route.Difficulty,
            DistanceKm: route.DistanceKm,
            ElevationGainM: route.ElevationGainM,
            DurationText: route.DurationText,
            TrailCondition: route.TrailCondition,
            TrailConditionTone: route.TrailConditionTone,
            TrailNote: route.TrailNote,
            MobileSignal: route.MobileSignal,
            StartPoint: route.StartPoint,
            Description: route.Description,
            ImageKey: route.ImageKey,
            RecommendedGear: route.RecommendedGear.ToList(),
            OpenGroups: groups
        );
    }
}

public class FakeBookingService : IBookingService
{
    private readonly FakeDataStore _store;

    public FakeBookingService(FakeDataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public async Task<IReadOnlyList<UserBooking>> GetMyBookingsAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(350, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        return _store.Bookings
            .OrderBy(b => b.HikeDate)
            .ToList();
    }

    public async Task<UserBooking> JoinGroupAsync(JoinGroupRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.ParticipantName))
        {
            throw new ArgumentException("Укажите имя участника.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.ParticipantContact))
        {
            throw new ArgumentException("Укажите контакт для связи.", nameof(request));
        }

        await Task.Delay(500, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        int groupIndex = _store.Groups.FindIndex(g => g.Id == request.GroupId);
        if (groupIndex < 0)
        {
            throw new KeyNotFoundException("Выбранная группа больше не найдена.");
        }

        HikeGroup group = _store.Groups[groupIndex];
        if (group.IsFull)
        {
            throw new InvalidOperationException("В этой группе уже нет свободных мест.");
        }

        bool alreadyJoined = _store.Bookings.Any(b => b.GroupId == group.Id);
        if (alreadyJoined)
        {
            throw new InvalidOperationException("Вы уже записаны в эту группу.");
        }

        RouteRecord route = _store.Routes.First(r => r.Id == group.RouteId);
        _store.Groups[groupIndex] = group with { CurrentParticipants = group.CurrentParticipants + 1 };

        var booking = new UserBooking(
            Id: $"bk-{Guid.NewGuid().ToString("N")[..6]}",
            GroupId: group.Id,
            RouteId: route.Id,
            RouteTitle: route.Title,
            Region: route.Region,
            HikeDate: group.HikeDate,
            MeetingPoint: group.MeetingPoint,
            ParticipantName: request.ParticipantName.Trim(),
            ParticipantContact: request.ParticipantContact.Trim(),
            ExperienceLevel: request.ExperienceLevel,
            HasBasicGear: request.HasBasicGear,
            IsOrganizer: false,
            Status: "Вы в группе",
            Checklist: route.RecommendedGear.ToList()
        );

        _store.Bookings.Add(booking);
        return booking;
    }

    public async Task<UserBooking> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.MeetingPoint))
        {
            throw new ArgumentException("Укажите точку и время сбора.", nameof(request));
        }

        if (request.MaxParticipants < 2 || request.MaxParticipants > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Размер группы должен быть от 2 до 20 человек.");
        }

        await Task.Delay(550, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        RouteRecord? route = _store.Routes.FirstOrDefault(r => r.Id == request.RouteId);
        if (route is null)
        {
            throw new KeyNotFoundException("Выбранный маршрут не найден.");
        }

        string groupId = $"grp-{Guid.NewGuid().ToString("N")[..6]}";
        var newGroup = new HikeGroup(
            Id: groupId,
            RouteId: route.Id,
            RouteTitle: route.Title,
            HikeDate: request.HikeDate,
            MeetingPoint: request.MeetingPoint.Trim(),
            OrganizerName: request.OrganizerName.Trim(),
            OrganizerContact: request.OrganizerContact.Trim(),
            CurrentParticipants: 1,
            MaxParticipants: request.MaxParticipants,
            Comment: string.IsNullOrWhiteSpace(request.Comment)
                ? "Открыт набор участников, детали обсудим в чате перед выходом."
                : request.Comment.Trim()
        );

        _store.Groups.Add(newGroup);

        var booking = new UserBooking(
            Id: $"bk-{Guid.NewGuid().ToString("N")[..6]}",
            GroupId: groupId,
            RouteId: route.Id,
            RouteTitle: route.Title,
            Region: route.Region,
            HikeDate: newGroup.HikeDate,
            MeetingPoint: newGroup.MeetingPoint,
            ParticipantName: newGroup.OrganizerName,
            ParticipantContact: newGroup.OrganizerContact,
            ExperienceLevel: "Организатор",
            HasBasicGear: true,
            IsOrganizer: true,
            Status: "Вы организатор",
            Checklist: route.RecommendedGear.ToList()
        );

        _store.Bookings.Add(booking);
        return booking;
    }

    public async Task CancelBookingAsync(string bookingId, CancellationToken cancellationToken = default)
    {
        await Task.Delay(350, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        UserBooking? booking = _store.Bookings.FirstOrDefault(b => b.Id == bookingId);
        if (booking is null)
        {
            return;
        }

        _store.Bookings.Remove(booking);

        int groupIndex = _store.Groups.FindIndex(g => g.Id == booking.GroupId);
        if (groupIndex >= 0)
        {
            HikeGroup group = _store.Groups[groupIndex];
            if (booking.IsOrganizer && group.CurrentParticipants <= 1)
            {
                _store.Groups.RemoveAt(groupIndex);
            }
            else
            {
                _store.Groups[groupIndex] = group with
                {
                    CurrentParticipants = Math.Max(0, group.CurrentParticipants - 1)
                };
            }
        }
    }
}

public class FakeProfileService : IProfileService
{
    private readonly FakeDataStore _store;

    public FakeProfileService(FakeDataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public UserProfile GetProfile() => _store.Profile;

    public void SaveProfile(UserProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _store.Profile = profile;
    }

    public bool SimulateNetworkError
    {
        get => _store.SimulateNetworkError;
        set => _store.SimulateNetworkError = value;
    }

    public void ResetDemoData() => _store.Reset();
}