namespace PohodVyhodnogo.Services;

public record RouteSummary(
    string Id,
    string Title,
    string Region,
    string Category,
    string Difficulty,
    double DistanceKm,
    int ElevationGainM,
    string TrailCondition,
    string TrailConditionTone,
    string ImageKey,
    int OpenGroupsCount
);

public record RouteDetails(
    string Id,
    string Title,
    string Region,
    string Category,
    string Difficulty,
    double DistanceKm,
    int ElevationGainM,
    string DurationText,
    string TrailCondition,
    string TrailConditionTone,
    string TrailNote,
    string MobileSignal,
    string StartPoint,
    string Description,
    string ImageKey,
    IReadOnlyList<string> RecommendedGear,
    IReadOnlyList<HikeGroup> OpenGroups
);

public record HikeGroup(
    string Id,
    string RouteId,
    string RouteTitle,
    DateTime HikeDate,
    string MeetingPoint,
    string OrganizerName,
    string OrganizerContact,
    int CurrentParticipants,
    int MaxParticipants,
    string Comment
)
{
    public int FreeSpots => Math.Max(0, MaxParticipants - CurrentParticipants);
    public bool IsFull => CurrentParticipants >= MaxParticipants;
}

public record UserBooking(
    string Id,
    string GroupId,
    string RouteId,
    string RouteTitle,
    string Region,
    DateTime HikeDate,
    string MeetingPoint,
    string ParticipantName,
    string ParticipantContact,
    string ExperienceLevel,
    bool HasBasicGear,
    bool IsOrganizer,
    string Status,
    IReadOnlyList<string> Checklist
);

public record UserProfile(
    string FullName,
    string Contact,
    string DefaultRegion,
    bool LocationPermissionGranted
);

public record JoinGroupRequest(
    string GroupId,
    string ParticipantName,
    string ParticipantContact,
    string ExperienceLevel,
    bool HasBasicGear
);

public record CreateGroupRequest(
    string RouteId,
    DateTime HikeDate,
    string MeetingPoint,
    string OrganizerName,
    string OrganizerContact,
    int MaxParticipants,
    string Comment
);