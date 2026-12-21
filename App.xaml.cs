using PohodVyhodnogo.Services;

namespace PohodVyhodnogo;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        ConfigureServices();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    private static void ConfigureServices()
    {
        bool isFake = true;

        var fakeStore = new FakeDataStore();
        Service.Register<IProfileService>(new FakeProfileService(fakeStore));

        if (isFake)
        {
            Service.Register<IRouteService>(new FakeRouteService(fakeStore));
            Service.Register<IBookingService>(new FakeBookingService(fakeStore));
        }
        else
        {
            var httpClient = new HttpClient { BaseAddress = new Uri("https://api.pohod-vyhodnogo.example/") };
            Service.Register<IRouteService>(new ApiRouteService(httpClient));
            Service.Register<IBookingService>(new ApiBookingService(httpClient));
        }
    }
}