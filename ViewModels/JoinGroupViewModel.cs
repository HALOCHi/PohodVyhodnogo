using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class JoinGroupViewModel : ObservableState
{
    private static readonly CultureInfo RuCulture = new("ru-RU");

    private readonly IJoinGroupPage _page;
    private readonly IBookingService _bookingService;
    private readonly IProfileService _profileService;
    private readonly RouteDetails _route;
    private readonly HikeGroup _group;

    private string _participantName = string.Empty;
    private string _participantContact = string.Empty;
    private string _experienceLevel = "Есть опыт походов";
    private bool _hasBasicGear = true;
    private string _comment = string.Empty;
    private string _nameError = string.Empty;
    private string _contactError = string.Empty;
    private string _submitError = string.Empty;
    private bool _isSubmitting;

    public ObservableCollection<string> ExperienceLevels { get; } = new()
    {
        "Новичок (первый выход)",
        "Есть опыт походов",
        "Хожу регулярно"
    };

    public ICommand ConfirmJoinCommand { get; }
    public ICommand CancelCommand { get; }

    public JoinGroupViewModel(IJoinGroupPage page, RouteDetails route, HikeGroup group)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _route = route ?? throw new ArgumentNullException(nameof(route));
        _group = group ?? throw new ArgumentNullException(nameof(group));
        _bookingService = Context.BookingService;
        _profileService = Context.ProfileService;

        UserProfile profile = _profileService.GetProfile();
        _participantName = profile.FullName;
        _participantContact = profile.Contact;

        ConfirmJoinCommand = new AsyncCommand(ConfirmJoinAsync, () => !IsSubmitting);
        CancelCommand = new AsyncCommand(() => _page.GoBackAsync());
    }

    public string RouteTitle => _route.Title;
    public string DateTimeText => _group.HikeDate.ToString("ddd dd.MM.yyyy HH:mm", RuCulture);
    public string OrganizerName => _group.OrganizerName;
    public string MeetingPoint => _group.MeetingPoint;
    public string FreeSpotsText => $"Осталось мест: {_group.FreeSpots}";

    public string ParticipantName
    {
        get => _participantName;
        set
        {
            if (SetProperty(ref _participantName, value))
            {
                NameError = string.Empty;
                SubmitError = string.Empty;
            }
        }
    }

    public string ParticipantContact
    {
        get => _participantContact;
        set
        {
            if (SetProperty(ref _participantContact, value))
            {
                ContactError = string.Empty;
                SubmitError = string.Empty;
            }
        }
    }

    public string ExperienceLevel
    {
        get => _experienceLevel;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                SetProperty(ref _experienceLevel, value);
            }
        }
    }

    public bool HasBasicGear
    {
        get => _hasBasicGear;
        set => SetProperty(ref _hasBasicGear, value);
    }

    public string Comment
    {
        get => _comment;
        set
        {
            if (SetProperty(ref _comment, value))
            {
                Notify(nameof(CommentCounter));
            }
        }
    }

    public string CommentCounter => $"{Comment.Length}/200";

    public string NameError
    {
        get => _nameError;
        private set
        {
            if (SetProperty(ref _nameError, value))
            {
                Notify(nameof(HasNameError));
            }
        }
    }

    public bool HasNameError => !string.IsNullOrWhiteSpace(NameError);

    public string ContactError
    {
        get => _contactError;
        private set
        {
            if (SetProperty(ref _contactError, value))
            {
                Notify(nameof(HasContactError));
            }
        }
    }

    public bool HasContactError => !string.IsNullOrWhiteSpace(ContactError);

    public string SubmitError
    {
        get => _submitError;
        private set
        {
            if (SetProperty(ref _submitError, value))
            {
                Notify(nameof(HasSubmitError));
            }
        }
    }

    public bool HasSubmitError => !string.IsNullOrWhiteSpace(SubmitError);

    public bool IsSubmitting
    {
        get => _isSubmitting;
        private set
        {
            if (SetProperty(ref _isSubmitting, value))
            {
                ((AsyncCommand)ConfirmJoinCommand).RaiseCanExecuteChanged();
            }
        }
    }

    private async Task ConfirmJoinAsync()
    {
        NameError = string.Empty;
        ContactError = string.Empty;
        SubmitError = string.Empty;

        bool valid = true;
        if (string.IsNullOrWhiteSpace(ParticipantName) || ParticipantName.Trim().Length < 2)
        {
            NameError = "Укажите ваше имя";
            valid = false;
        }

        if (string.IsNullOrWhiteSpace(ParticipantContact) || ParticipantContact.Trim().Length < 4)
        {
            ContactError = "Укажите контакт для связи";
            valid = false;
        }

        if (!valid)
        {
            return;
        }

        IsSubmitting = true;
        try
        {
            UserBooking booking = await _bookingService.JoinGroupAsync(new JoinGroupRequest(
                GroupId: _group.Id,
                ParticipantName: ParticipantName.Trim(),
                ParticipantContact: ParticipantContact.Trim(),
                ExperienceLevel: ExperienceLevel,
                HasBasicGear: HasBasicGear,
                Comment: Comment.Trim()
            ));

            // Сохраняем имя и контакт в профиль для автозаполнения в следующий раз
            UserProfile current = _profileService.GetProfile();
            _profileService.SaveProfile(current with
            {
                FullName = string.IsNullOrWhiteSpace(current.FullName) ? ParticipantName.Trim() : current.FullName,
                Contact = string.IsNullOrWhiteSpace(current.Contact) ? ParticipantContact.Trim() : current.Contact
            });

            bool goToTrips = await _page.ShowSuccessAndAskGoToTripsAsync(booking);
            if (goToTrips)
            {
                await _page.SwitchToMyTripsAsync();
            }
            else
            {
                await _page.GoBackAsync();
            }
        }
        catch (Exception ex)
        {
            SubmitError = ex.Message;
        }
        finally
        {
            IsSubmitting = false;
        }
    }
}
