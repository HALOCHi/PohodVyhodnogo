namespace PohodVyhodnogo.Services;

public static class Service
{
    private static readonly Dictionary<Type, object> Instances = new();

    public static void Register<TInterface>(TInterface instance) where TInterface : class
    {
        ArgumentNullException.ThrowIfNull(instance);
        Instances[typeof(TInterface)] = instance;
    }

    public static TInterface GetInstance<TInterface>() where TInterface : class
    {
        if (Instances.TryGetValue(typeof(TInterface), out object? instance))
        {
            return (TInterface)instance;
        }

        throw new InvalidOperationException($"Сервис {typeof(TInterface).Name} не зарегистрирован.");
    }
}

public static class Context
{
    public static IRouteService RouteService => Service.GetInstance<IRouteService>();
    public static IBookingService BookingService => Service.GetInstance<IBookingService>();
    public static IProfileService ProfileService => Service.GetInstance<IProfileService>();
}
