namespace PohodVyhodnogo.Services;

public class FakeDataStore
{
    private readonly List<RouteRecord> _routes = new();
    private readonly List<HikeGroup> _groups = new();
    private readonly List<UserBooking> _bookings = new();

    public UserProfile Profile { get; set; } = new(
        FullName: string.Empty,
        Contact: string.Empty,
        DefaultRegion: "Все регионы",
        LocationPermissionGranted: false,
        ThemePreference: AppThemePreference.System
    );

    public bool SimulateNetworkError { get; set; }

    public FakeDataStore()
    {
        Seed();
    }

    public IReadOnlyList<RouteRecord> Routes => _routes;
    public List<HikeGroup> Groups => _groups;
    public List<UserBooking> Bookings => _bookings;

    public void Reset()
    {
        SimulateNetworkError = false;
        Profile = new UserProfile(
            FullName: string.Empty,
            Contact: string.Empty,
            DefaultRegion: "Все регионы",
            LocationPermissionGranted: false,
            ThemePreference: AppThemePreference.System
        );
        Seed();
    }

    public void ThrowIfSimulatedFailure()
    {
        if (SimulateNetworkError)
        {
            throw new ServiceNetworkException("Нет ответа от сервера маршрутов. Проверьте подключение и повторите попытку.");
        }
    }

    private void Seed()
    {
        _routes.Clear();
        _groups.Clear();
        _bookings.Clear();

        DateTime nextSaturday = GetUpcomingDay(DayOfWeek.Saturday, 0);
        DateTime nextSunday = GetUpcomingDay(DayOfWeek.Sunday, 0);
        DateTime secondSaturday = GetUpcomingDay(DayOfWeek.Saturday, 1);

        _routes.AddRange(new[]
        {
            new RouteRecord(
                Id: "chertovo-gorodishche",
                Title: "Чёртово Городище от станции Исеть",
                Region: "Свердловская область",
                Category: "Скалы",
                Difficulty: "Лёгкий",
                DistanceKm: 11.4,
                ElevationGainM: 210,
                DurationText: "4-5 ч",
                TrailCondition: "Сухо",
                TrailConditionTone: "Ok",
                TrailNote: "Основная тропа утоптана, корни сухие, подъём на скалу свободен.",
                MobileSignal: "Уверенный 4G на всём маршруте",
                StartPoint: "Ж/д станция Исеть (электричка из Екатеринбурга)",
                Description: "Классический маршрут выходного дня к гранитным скалам-останцам высотой до 20 метров. Подходит для новичков и семейных выходов.",
                ImageKey: "route_rocks.png",
                RecommendedGear: new[] { "Треккинговые кроссовки", "Термос 0.7-1 л", "Ветровка", "Перекус на день", "Заряженный пауэрбанк" }
            ),
            new RouteRecord(
                Id: "petra-gronskogo",
                Title: "Скалы Петра Гронского",
                Region: "Свердловская область",
                Category: "Скалы",
                Difficulty: "Лёгкий",
                DistanceKm: 12.0,
                ElevationGainM: 185,
                DurationText: "4-5 ч",
                TrailCondition: "Сыро после дождя",
                TrailConditionTone: "Warn",
                TrailNote: "На низинных участках лесной дороги есть грязь, лучше идти в высоких ботинках.",
                MobileSignal: "Ловит на гребне, в лесу местами пропадает",
                StartPoint: "Станция Исеть, выход в сторону посёлка",
                Description: "Живописный скальный массив в сосновом лесу с панорамным видом на Верх-Исетский пруд и окрестные хребты.",
                ImageKey: "route_rocks.png",
                RecommendedGear: new[] { "Водонепроницаемые ботинки", "Дождевик", "Запасные носки", "Вода 1.5 л", "Сидушка-хоба" }
            ),
            new RouteRecord(
                Id: "olenyi-ruchyi",
                Title: "Природный парк «Оленьи ручьи»: малый круг к Ангелу Единой Надежды",
                Region: "Свердловская область",
                Category: "Лес",
                Difficulty: "Лёгкий",
                DistanceKm: 6.8,
                ElevationGainM: 140,
                DurationText: "3-4 ч",
                TrailCondition: "Сухо",
                TrailConditionTone: "Ok",
                TrailNote: "Деревянные настилы и подвесной мост в хорошем состоянии, на входе работает визит-центр.",
                MobileSignal: "Стабильно у входа, в долине Серги связи почти нет",
                StartPoint: "Посёлок Бажуково, входная группа парка",
                Description: "Оборудованная экотропа вдоль реки Серги: смотровая площадка «Светлая», скульптура Ангела, скала Дыроватый камень и Целующиеся скалы.",
                ImageKey: "route_forest.png",
                RecommendedGear: new[] { "Удобные кроссовки", "Наличные или карта на входной билет", "Вода и лёгкий обед", "Фонарик для пещеры Дружба" }
            ),
            new RouteRecord(
                Id: "didinsky-tunnel",
                Title: "Дидинский тоннель и старая насыпь",
                Region: "Свердловская область",
                Category: "Лес",
                Difficulty: "Средний",
                DistanceKm: 8.5,
                ElevationGainM: 120,
                DurationText: "3.5-4 ч",
                TrailCondition: "Сыро внутри тоннеля",
                TrailConditionTone: "Warn",
                TrailNote: "Внутри тоннеля темно и стоит талая вода по бокам, обязательны фонарь и непромокаемая обувь.",
                MobileSignal: "Есть на подходах, внутри тоннеля отсутствует",
                StartPoint: "Платформа 1590 км (направление на Дружинино)",
                Description: "Заброшенный железнодорожный тоннель 1918 года длиной более километра с массивными каменными порталами и лесной тропой по верху.",
                ImageKey: "route_forest.png",
                RecommendedGear: new[] { "Налобный фонарь + запасные батарейки", "Резиновые сапоги или мембранные ботинки", "Тёплая кофта (внутри прохладно)", "Перчатки" }
            ),
            new RouteRecord(
                Id: "talkov-kamen",
                Title: "Тальков Камень и Сысертский сосновый бор",
                Region: "Свердловская область",
                Category: "Озёра",
                Difficulty: "Лёгкий",
                DistanceKm: 5.2,
                ElevationGainM: 90,
                DurationText: "2-3 ч",
                TrailCondition: "Сухо",
                TrailConditionTone: "Ok",
                TrailNote: "Широкая ровная тропа, по пути есть беседки и костровые площадки.",
                MobileSignal: "Хороший приём на всём маршруте",
                StartPoint: "Город Сысерть, парковка парка «Бажовские места»",
                Description: "Короткий маршрут по сосновому лесу к затопленному тальковому карьеру с изумрудной водой и отвесными берегами.",
                ImageKey: "route_lake.png",
                RecommendedGear: new[] { "Кроссовки", "Термос с чаем", "Плед или пенка для привала", "Репеллент по сезону" }
            ),
            new RouteRecord(
                Id: "arakul-shihan",
                Title: "Аракульский Шихан и озеро Аракуль",
                Region: "Челябинская область",
                Category: "Скалы",
                Difficulty: "Средний",
                DistanceKm: 9.6,
                ElevationGainM: 320,
                DurationText: "5-6 ч",
                TrailCondition: "Ветрено на гребне",
                TrailConditionTone: "Warn",
                TrailNote: "Наверху сильный боковой ветер, камни местами скользкие в тени.",
                MobileSignal: "Ловит только с вершины скальной цепи",
                StartPoint: "Посёлок Силач, лесная парковка у шлагбаума",
                Description: "Двухкилометровая каменная стена с видами на десяток уральских озёр. Отличный вариант на субботу с выездом на машинах.",
                ImageKey: "route_rocks.png",
                RecommendedGear: new[] { "Ботинки с цепким протектором", "Непродуваемая куртка и шапка", "Термос и горячий обед", "Треккинговые палки по желанию" }
            ),
            new RouteRecord(
                Id: "bolshoy-iremel",
                Title: "Восхождение на Большой Иремель со стороны Тюлюка",
                Region: "Республика Башкортостан",
                Category: "Горы",
                Difficulty: "Сложный",
                DistanceKm: 28.0,
                ElevationGainM: 860,
                DurationText: "9-10 ч",
                TrailCondition: "Снег на вершине",
                TrailConditionTone: "Alert",
                TrailNote: "Выше зоны леса курумник припорошен снегом и возможен туман. Нужна тёплая одежда и запас времени до темноты.",
                MobileSignal: "Пропадает сразу за кордоном парка",
                StartPoint: "Село Тюлюк, КПП природного парка «Иремель»",
                Description: "Вторая по высоте вершина Южного Урала (1582 м). Полноценный горный выход со сменой природных поясов и подъёмом по курумнику.",
                ImageKey: "route_mountain.png",
                RecommendedGear: new[] { "Горные треккинговые ботинки", "Флис + мембранная куртка + перчатки", "Треккинговые палки", "Налобный фонарь", "Аптечка и 2 л воды/чая", "Офлайн-карта в телефоне" }
            )
        });

        _groups.AddRange(new[]
        {
            new HikeGroup(
                Id: "grp-101",
                RouteId: "chertovo-gorodishche",
                RouteTitle: "Чёртово Городище от станции Исеть",
                HikeDate: nextSaturday.AddHours(9),
                MeetingPoint: "Пригородный вокзал Екатеринбурга, 2-й путь в 08:40",
                OrganizerName: "Дмитрий Соколов",
                OrganizerContact: "@dsokolov_ekb",
                CurrentParticipants: 5,
                MaxParticipants: 8,
                Comment: "Идём в спокойном темпе, на скалах сделаем привал на час с чаем и бутербродами."
            ),
            new HikeGroup(
                Id: "grp-102",
                RouteId: "chertovo-gorodishche",
                RouteTitle: "Чёртово Городище от станции Исеть",
                HikeDate: nextSunday.AddHours(10),
                MeetingPoint: "Станция Исеть, у кассы в 10:00",
                OrganizerName: "Екатерина Морозова",
                OrganizerContact: "+7 (922) 114-58-20",
                CurrentParticipants: 6,
                MaxParticipants: 6,
                Comment: "Фотопрогулка до обеда, группа уже полностью укомплектована."
            ),
            new HikeGroup(
                Id: "grp-103",
                RouteId: "olenyi-ruchyi",
                RouteTitle: "Природный парк «Оленьи ручьи»: малый круг к Ангелу Единой Надежды",
                HikeDate: nextSunday.AddHours(8).AddMinutes(30),
                MeetingPoint: "Метро Ботаническая, парковка у Дирижабля (едем на 2 машинах)",
                OrganizerName: "Артём Волков",
                OrganizerContact: "@artem_ural",
                CurrentParticipants: 4,
                MaxParticipants: 7,
                Comment: "Скидываемся на бензин по 450 руб., берём с собой фонарики для пещеры."
            ),
            new HikeGroup(
                Id: "grp-104",
                RouteId: "arakul-shihan",
                RouteTitle: "Аракульский Шихан и озеро Аракуль",
                HikeDate: secondSaturday.AddHours(7).AddMinutes(30),
                MeetingPoint: "Выезд с Южного автовокзала, есть 3 места в машине",
                OrganizerName: "Максим Ковалёв",
                OrganizerContact: "@mkovalev96",
                CurrentParticipants: 3,
                MaxParticipants: 6,
                Comment: "Выезжаем рано, чтобы застать чистый свет на гребне и вернуться до 20:00."
            ),
            new HikeGroup(
                Id: "grp-105",
                RouteId: "didinsky-tunnel",
                RouteTitle: "Дидинский тоннель и старая насыпь",
                HikeDate: nextSaturday.AddHours(9).AddMinutes(30),
                MeetingPoint: "Станция Екатеринбург-Пассажирский, пригородные кассы",
                OrganizerName: "Ольга Белова",
                OrganizerContact: "@belova_hike",
                CurrentParticipants: 2,
                MaxParticipants: 6,
                Comment: "Обязательно берите фонарик и непромокаемую обувь, внутри капает с потолка."
            ),
            new HikeGroup(
                Id: "grp-106",
                RouteId: "bolshoy-iremel",
                RouteTitle: "Восхождение на Большой Иремель со стороны Тюлюка",
                HikeDate: secondSaturday.AddHours(6),
                MeetingPoint: "КПП парка Иремель в Тюлюке в 06:00 (выезд из Екб в пятницу вечером)",
                OrganizerName: "Сергей Никитин",
                OrganizerContact: "+7 (912) 608-41-19",
                CurrentParticipants: 4,
                MaxParticipants: 6,
                Comment: "Только для участников с опытом походов от 15 км. Темп бодрый."
            )
        });

        // Архивные записи для вкладки "История" (соответствует прототипу Figma)
        DateTime pastSaturday = DateTime.Today.AddDays(-7).AddHours(10);
        DateTime pastSunday = DateTime.Today.AddDays(-6).AddHours(9);

        _bookings.AddRange(new[]
        {
            new UserBooking(
                Id: "bk-hist-1",
                GroupId: "grp-past-1",
                RouteId: "talkov-kamen",
                RouteTitle: "Тальков Камень и Сысертский сосновый бор",
                Region: "Свердловская область",
                DistanceKm: 5.2,
                HikeDate: pastSaturday,
                MeetingPoint: "Парковка парка «Бажовские места»",
                ParticipantName: "Участник",
                ParticipantContact: "@ural_hiker",
                ExperienceLevel: "Есть опыт",
                HasBasicGear: true,
                Comment: "Отличная прогулка вокруг карьера.",
                MaxParticipants: 8,
                IsOrganizer: false,
                Status: "Завершён",
                IsHistory: true,
                Checklist: new[] { "Кроссовки", "Термос с чаем" }
            ),
            new UserBooking(
                Id: "bk-hist-2",
                GroupId: "grp-past-2",
                RouteId: "petra-gronskogo",
                RouteTitle: "Скалы Петра Гронского",
                Region: "Свердловская область",
                DistanceKm: 12.0,
                HikeDate: pastSunday,
                MeetingPoint: "Станция Исеть, выход в сторону посёлка",
                ParticipantName: "Участник",
                ParticipantContact: "@ural_hiker",
                ExperienceLevel: "Есть опыт",
                HasBasicGear: true,
                Comment: "Перенесли из-за сильного дождя.",
                MaxParticipants: 6,
                IsOrganizer: false,
                Status: "Отменена",
                IsHistory: true,
                Checklist: new[] { "Водонепроницаемые ботинки", "Дождевик" }
            )
        });
    }

    private static DateTime GetUpcomingDay(DayOfWeek targetDay, int extraWeeks)
    {
        DateTime today = DateTime.Today;
        int daysUntil = ((int)targetDay - (int)today.DayOfWeek + 7) % 7;
        if (daysUntil == 0)
        {
            daysUntil = 7;
        }

        return today.AddDays(daysUntil + extraWeeks * 7);
    }
}

public record RouteRecord(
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
    IReadOnlyList<string> RecommendedGear
);
