using System.Globalization;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class HikeGroupItemVM : ObservableState
{
    private static readonly CultureInfo RuCulture = new("ru-RU");

    public HikeGroup Group { get; }
    public ICommand JoinCommand { get; }

    public HikeGroupItemVM(HikeGroup group, Action<HikeGroup> onJoin)
    {
        Group = group ?? throw new ArgumentNullException(nameof(group));
        JoinCommand = new ActionCommand(() => onJoin(group), () => !group.IsFull);
    }

    public string DateTimeText => Group.HikeDate.ToString("ddd dd.MM.yyyy HH:mm", RuCulture);
    public string OrganizerName => Group.OrganizerName;
    public string OrganizerContact => Group.OrganizerContact;
    public string OrganizerInitials => BuildInitials(Group.OrganizerName);
    public string MeetingPoint => Group.MeetingPoint;
    public string Comment => Group.Comment;
    public string ParticipantsRatio => $"{Group.CurrentParticipants}/{Group.MaxParticipants}";
    public bool IsFull => Group.IsFull;
    public bool CanJoin => !Group.IsFull;

    public string SpotsLabel => Group.IsFull
        ? "Мест нет"
        : $"Осталось мест: {Group.FreeSpots}";

    public string JoinButtonText => Group.IsFull ? "Группа набрана" : "Записаться";

    private static string BuildInitials(string name)
    {
        string[] parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return "УЧ";
        }

        if (parts.Length == 1)
        {
            return parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant();
        }

        return $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant();
    }
}

public class TripItemVM : ObservableState
{
    private static readonly CultureInfo RuCulture = new("ru-RU");

    public UserBooking Booking { get; }
    public ICommand OpenRouteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand CancelCommand { get; }

    public TripItemVM(
        UserBooking booking,
        Action<UserBooking> onOpenRoute,
        Action<UserBooking> onEdit,
        Action<UserBooking> onCancel)
    {
        Booking = booking ?? throw new ArgumentNullException(nameof(booking));
        OpenRouteCommand = new ActionCommand(() => onOpenRoute(booking));
        EditCommand = new ActionCommand(() => onEdit(booking), () => booking.IsOrganizer && !booking.IsHistory);
        CancelCommand = new ActionCommand(() => onCancel(booking), () => !booking.IsHistory);
    }

    public string DayNumber => Booking.HikeDate.ToString("dd", RuCulture);

    public string WeekdayMonth
    {
        get
        {
            string day = Booking.HikeDate.ToString("ddd", RuCulture).TrimEnd('.').ToUpperInvariant();
            string month = Booking.HikeDate.ToString("MMM", RuCulture).TrimEnd('.');
            if (month.Length > 3)
            {
                month = month[..3];
            }

            return $"{day} · {month.ToUpperInvariant()}";
        }
    }

    public string FullDateText => Booking.HikeDate.ToString("ddd dd.MM.yyyy, HH:mm", RuCulture);
    public string RouteTitle => Booking.RouteTitle;
    public string MeetingPoint => Booking.MeetingPoint;
    public string Status => Booking.Status;
    public bool IsOrganizer => Booking.IsOrganizer;
    public bool IsUpcoming => !Booking.IsHistory;
    public bool CanEdit => Booking.IsOrganizer && !Booking.IsHistory;
    public string ParticipantName => Booking.ParticipantName;
    public string CancelButtonText => Booking.IsOrganizer ? "Отменить поход" : "Отменить запись";

    public string ChecklistText => Booking.Checklist.Count > 0
        ? "С собой: " + string.Join(", ", Booking.Checklist.Take(4))
        : string.Empty;

    public bool HasChecklist => !Booking.IsHistory && Booking.Checklist.Count > 0;

    public string StatusTone => Booking.Status switch
    {
        "Вы организатор" => "Ok",
        "Завершён" => "Ok",
        "Отменена" => "Alert",
        _ => "Info"
    };
}
