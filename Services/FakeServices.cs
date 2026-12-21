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
        await Task.Delay(180, cancellationToken);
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
        await Task.Delay(400, cancellationToken);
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
                DurationText: r.DurationText,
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

        await Task.Delay(350, cancellationToken);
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
        await Task.Delay(300, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        return _store.Bookings
            .OrderBy(b => b.IsHistory)
            .ThenBy(b => b.HikeDate)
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

        await Task.Delay(450, cancellationToken);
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

        bool alreadyJoined = _store.Bookings.Any(b => !b.IsHistory && b.GroupId == group.Id);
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
            DistanceKm: route.DistanceKm,
            HikeDate: group.HikeDate,
            MeetingPoint: group.MeetingPoint,
            ParticipantName: request.ParticipantName.Trim(),
            ParticipantContact: request.ParticipantContact.Trim(),
            ExperienceLevel: request.ExperienceLevel,
            HasBasicGear: request.HasBasicGear,
            Comment: request.Comment.Trim(),
            MaxParticipants: group.MaxParticipants,
            IsOrganizer: false,
            Status: "Предстоит",
            IsHistory: false,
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

        if (string.IsNullOrWhiteSpace(request.OrganizerContact))
        {
            throw new ArgumentException("Укажите контакт для связи.", nameof(request));
        }

        if (request.MaxParticipants < 2 || request.MaxParticipants > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Размер группы должен быть от 2 до 20 человек.");
        }

        await Task.Delay(450, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        RouteRecord? route = _store.Routes.FirstOrDefault(r => r.Id == request.RouteId);
        if (route is null)
        {
            throw new KeyNotFoundException("Выбранный маршрут не найден.");
        }

        string organizerName = string.IsNullOrWhiteSpace(request.OrganizerName)
            ? "Организатор"
            : request.OrganizerName.Trim();

        string groupId = $"grp-{Guid.NewGuid().ToString("N")[..6]}";
        var newGroup = new HikeGroup(
            Id: groupId,
            RouteId: route.Id,
            RouteTitle: route.Title,
            HikeDate: request.HikeDate,
            MeetingPoint: request.MeetingPoint.Trim(),
            OrganizerName: organizerName,
            OrganizerContact: request.OrganizerContact.Trim(),
            CurrentParticipants: 1,
            MaxParticipants: request.MaxParticipants,
            Comment: string.IsNullOrWhiteSpace(request.Comment)
                ? "Открыт набор участников, детали обсудим перед выходом."
                : request.Comment.Trim()
        );

        _store.Groups.Add(newGroup);

        var booking = new UserBooking(
            Id: $"bk-{Guid.NewGuid().ToString("N")[..6]}",
            GroupId: groupId,
            RouteId: route.Id,
            RouteTitle: route.Title,
            Region: route.Region,
            DistanceKm: route.DistanceKm,
            HikeDate: newGroup.HikeDate,
            MeetingPoint: newGroup.MeetingPoint,
            ParticipantName: newGroup.OrganizerName,
            ParticipantContact: newGroup.OrganizerContact,
            ExperienceLevel: "Организатор",
            HasBasicGear: true,
            Comment: newGroup.Comment,
            MaxParticipants: newGroup.MaxParticipants,
            IsOrganizer: true,
            Status: "Вы организатор",
            IsHistory: false,
            Checklist: route.RecommendedGear.ToList()
        );

        _store.Bookings.Add(booking);
        return booking;
    }

    public async Task<UserBooking> UpdateGroupAsync(UpdateGroupRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.MeetingPoint))
        {
            throw new ArgumentException("Укажите место встречи.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.OrganizerContact))
        {
            throw new ArgumentException("Укажите контакт для связи.", nameof(request));
        }

        if (request.MaxParticipants < 2 || request.MaxParticipants > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Размер группы должен быть от 2 до 20 человек.");
        }

        await Task.Delay(350, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        int bookingIndex = _store.Bookings.FindIndex(b => b.Id == request.BookingId);
        if (bookingIndex < 0)
        {
            throw new KeyNotFoundException("Запись похода не найдена.");
        }

        UserBooking existing = _store.Bookings[bookingIndex];
        UserBooking updated = existing with
        {
            HikeDate = request.HikeDate,
            MeetingPoint = request.MeetingPoint.Trim(),
            ParticipantContact = request.OrganizerContact.Trim(),
            MaxParticipants = request.MaxParticipants,
            Comment = request.Comment.Trim()
        };

        _store.Bookings[bookingIndex] = updated;

        int groupIndex = _store.Groups.FindIndex(g => g.Id == existing.GroupId);
        if (groupIndex >= 0)
        {
            HikeGroup group = _store.Groups[groupIndex];
            _store.Groups[groupIndex] = group with
            {
                HikeDate = updated.HikeDate,
                MeetingPoint = updated.MeetingPoint,
                OrganizerContact = updated.ParticipantContact,
                MaxParticipants = Math.Max(group.CurrentParticipants, updated.MaxParticipants),
                Comment = string.IsNullOrWhiteSpace(updated.Comment) ? group.Comment : updated.Comment
            };
        }

        return updated;
    }

    public async Task CancelBookingAsync(string bookingId, CancellationToken cancellationToken = default)
    {
        await Task.Delay(300, cancellationToken);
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

    public async Task RestoreBookingAsync(UserBooking booking, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(booking);

        await Task.Delay(250, cancellationToken);
        _store.ThrowIfSimulatedFailure();

        if (_store.Bookings.Any(b => b.Id == booking.Id))
        {
            return;
        }

        _store.Bookings.Add(booking);

        int groupIndex = _store.Groups.FindIndex(g => g.Id == booking.GroupId);
        if (groupIndex >= 0)
        {
            HikeGroup group = _store.Groups[groupIndex];
            _store.Groups[groupIndex] = group with
            {
                CurrentParticipants = Math.Min(group.MaxParticipants, group.CurrentParticipants + 1)
            };
        }
        else if (booking.IsOrganizer)
        {
            _store.Groups.Add(new HikeGroup(
                Id: booking.GroupId,
                RouteId: booking.RouteId,
                RouteTitle: booking.RouteTitle,
                HikeDate: booking.HikeDate,
                MeetingPoint: booking.MeetingPoint,
                OrganizerName: booking.ParticipantName,
                OrganizerContact: booking.ParticipantContact,
                CurrentParticipants: 1,
                MaxParticipants: Math.Max(2, booking.MaxParticipants),
                Comment: string.IsNullOrWhiteSpace(booking.Comment)
                    ? "Открыт набор участников."
                    : booking.Comment
            ));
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
