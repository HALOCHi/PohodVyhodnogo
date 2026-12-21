using System.Collections.ObjectModel;
using System.Windows.Input;
using PohodVyhodnogo.Services;

namespace PohodVyhodnogo.ViewModels;

public class CreateHikeViewModel : ObservableState
{
    private readonly ICreateHikePage _page;
    private readonly IRouteService _routeService;
    private readonly IBookingService _bookingService;
    private readonly IProfileService _profileService;
    private readonly string? _preselectedRouteId;
    private readonly UserBooking? _editingBooking;

    private readonly Dictionary<string, string> _titleToRouteId = new();

    private bool _isLoading;
    private bool _isSubmitting;
    private string? _selectedRouteTitle;
    private DateTime? _hikeDate;
    private TimeSpan? _hikeTime;
    private string _meetingPoint = string.Empty;
    private int _maxParticipants = 8;
    private string _organizerName = string.Empty;
    private string _organizerContact = string.Empty;
    private string _comment = string.Empty;
    private string _validationError = string.Empty;

    public ObservableCollection<string> RouteTitles { get; } = new();

    public ICommand DecreaseParticipantsCommand { get; }
    public ICommand IncreaseParticipantsCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public CreateHikeViewModel(
        ICreateHikePage page,
        string? preselectedRouteId = null,
        UserBooking? editingBooking = null)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _preselectedRouteId = preselectedRouteId ?? editingBooking?.RouteId;
        _editingBooking = editingBooking;
        _routeService = Context.RouteService;
        _bookingService = Context.BookingService;
        _profileService = Context.ProfileService;

        DecreaseParticipantsCommand = new ActionCommand(DecreaseParticipants, () => MaxParticipants > 2);
        IncreaseParticipantsCommand = new ActionCommand(IncreaseParticipants, () => MaxParticipants < 20);
        SaveCommand = new AsyncCommand(SaveAsync, () => !IsSubmitting && !IsLoading);
        CancelCommand = new AsyncCommand(() => _page.GoBackAsync());

        InitializeFields();
    }

    public bool IsEditMode => _editingBooking is not null;
    public bool CanSelectRoute => !IsEditMode;
    public string PageTitle => IsEditMode ? "Редактировать поход" : "Создать поход";
    public string SubmitButtonText => IsEditMode ? "Сохранить изменения" : "Создать группу";

    public DateTime MinimumDate => DateTime.Today;
    public DateTime MaximumDate => DateTime.Today.AddMonths(6);

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                ((AsyncCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsSubmitting
    {
        get => _isSubmitting;
        private set
        {
            if (SetProperty(ref _isSubmitting, value))
            {
                ((AsyncCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string? SelectedRouteTitle
    {
        get => _selectedRouteTitle;
        set
        {
            if (SetProperty(ref _selectedRouteTitle, value))
            {
                ValidationError = string.Empty;
            }
        }
    }

    public DateTime? HikeDate
    {
        get => _hikeDate;
        set => SetProperty(ref _hikeDate, value);
    }

    public TimeSpan? HikeTime
    {
        get => _hikeTime;
        set => SetProperty(ref _hikeTime, value);
    }

    public string MeetingPoint
    {
        get => _meetingPoint;
        set
        {
            if (SetProperty(ref _meetingPoint, value))
            {
                ValidationError = string.Empty;
            }
        }
    }

    public int MaxParticipants
    {
        get => _maxParticipants;
        private set
        {
            if (SetProperty(ref _maxParticipants, value))
            {
                ((ActionCommand)DecreaseParticipantsCommand).RaiseCanExecuteChanged();
                ((ActionCommand)IncreaseParticipantsCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string OrganizerName
    {
        get => _organizerName;
        set
        {
            if (SetProperty(ref _organizerName, value))
            {
                ValidationError = string.Empty;
            }
        }
    }

    public string OrganizerContact
    {
        get => _organizerContact;
        set
        {
            if (SetProperty(ref _organizerContact, value))
            {
                ValidationError = string.Empty;
            }
        }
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

    public string ValidationError
    {
        get => _validationError;
        private set
        {
            if (SetProperty(ref _validationError, value))
            {
                Notify(nameof(HasValidationError));
            }
        }
    }

    public bool HasValidationError => !string.IsNullOrWhiteSpace(ValidationError);

    public async Task LoadRoutesAsync()
    {
        if (IsEditMode && _editingBooking is not null)
        {
            RouteTitles.Clear();
            RouteTitles.Add(_editingBooking.RouteTitle);
            _titleToRouteId[_editingBooking.RouteTitle] = _editingBooking.RouteId;
            SelectedRouteTitle = _editingBooking.RouteTitle;
            return;
        }

        IsLoading = true;
        ValidationError = string.Empty;
        try
        {
            IReadOnlyList<RouteSummary> routes = await _routeService.GetRoutesAsync();
            RouteTitles.Clear();
            _titleToRouteId.Clear();

            string? preselectedTitle = null;
            foreach (RouteSummary route in routes)
            {
                RouteTitles.Add(route.Title);
                _titleToRouteId[route.Title] = route.Id;
                if (route.Id == _preselectedRouteId)
                {
                    preselectedTitle = route.Title;
                }
            }

            SelectedRouteTitle = preselectedTitle ?? RouteTitles.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ValidationError = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void InitializeFields()
    {
        UserProfile profile = _profileService.GetProfile();

        if (_editingBooking is not null)
        {
            _hikeDate = _editingBooking.HikeDate.Date;
            _hikeTime = _editingBooking.HikeDate.TimeOfDay;
            _meetingPoint = _editingBooking.MeetingPoint;
            _maxParticipants = Math.Clamp(_editingBooking.MaxParticipants, 2, 20);
            _organizerName = _editingBooking.ParticipantName;
            _organizerContact = _editingBooking.ParticipantContact;
            _comment = _editingBooking.Comment;
        }
        else
        {
            DateTime today = DateTime.Today;
            int daysToSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
            if (daysToSaturday == 0)
            {
                daysToSaturday = 7;
            }

            _hikeDate = today.AddDays(daysToSaturday);
            _hikeTime = new TimeSpan(9, 0, 0);
            _maxParticipants = 8;
            _organizerName = profile.FullName;
            _organizerContact = profile.Contact;
        }
    }

    private void DecreaseParticipants()
    {
        if (MaxParticipants > 2)
        {
            MaxParticipants--;
        }
    }

    private void IncreaseParticipants()
    {
        if (MaxParticipants < 20)
        {
            MaxParticipants++;
        }
    }

    private async Task SaveAsync()
    {
        ValidationError = string.Empty;

        if (string.IsNullOrWhiteSpace(SelectedRouteTitle) || !_titleToRouteId.TryGetValue(SelectedRouteTitle, out string? routeId))
        {
            ValidationError = "Выберите маршрут для похода.";
            return;
        }

        if (string.IsNullOrWhiteSpace(MeetingPoint) || MeetingPoint.Trim().Length < 4)
        {
            ValidationError = "Укажите место встречи группы.";
            return;
        }

        if (string.IsNullOrWhiteSpace(OrganizerName) || OrganizerName.Trim().Length < 2)
        {
            ValidationError = "Укажите имя организатора.";
            return;
        }

        if (string.IsNullOrWhiteSpace(OrganizerContact) || OrganizerContact.Trim().Length < 4)
        {
            ValidationError = "Укажите Telegram или телефон для связи.";
            return;
        }

        DateTime datePart = HikeDate ?? DateTime.Today.AddDays(1);
        TimeSpan timePart = HikeTime ?? new TimeSpan(9, 0, 0);
        DateTime combinedDateTime = datePart.Date.Add(timePart);

        IsSubmitting = true;
        try
        {
            UserBooking saved;
            if (IsEditMode && _editingBooking is not null)
            {
                saved = await _bookingService.UpdateGroupAsync(new UpdateGroupRequest(
                    BookingId: _editingBooking.Id,
                    HikeDate: combinedDateTime,
                    MeetingPoint: MeetingPoint.Trim(),
                    OrganizerContact: OrganizerContact.Trim(),
                    MaxParticipants: MaxParticipants,
                    Comment: Comment.Trim()
                ));
            }
            else
            {
                saved = await _bookingService.CreateGroupAsync(new CreateGroupRequest(
                    RouteId: routeId,
                    HikeDate: combinedDateTime,
                    MeetingPoint: MeetingPoint.Trim(),
                    OrganizerName: OrganizerName.Trim(),
                    OrganizerContact: OrganizerContact.Trim(),
                    MaxParticipants: MaxParticipants,
                    Comment: Comment.Trim()
                ));
            }

            UserProfile current = _profileService.GetProfile();
            _profileService.SaveProfile(current with
            {
                FullName = string.IsNullOrWhiteSpace(current.FullName) ? OrganizerName.Trim() : current.FullName,
                Contact = string.IsNullOrWhiteSpace(current.Contact) ? OrganizerContact.Trim() : current.Contact
            });

            await _page.CloseAfterSaveAsync(saved, IsEditMode);
        }
        catch (Exception ex)
        {
            ValidationError = ex.Message;
        }
        finally
        {
            IsSubmitting = false;
        }
    }
}
