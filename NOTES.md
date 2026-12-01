# Робочі нотатки проєкту «CineLog»

## ЛР 1: Старт проєкту
- Створено шаблон Blazor Web App без інтерактивності (`--interactivity None`), що забезпечує швидке статичне відтворення (Static SSR) на сервері.
- Вилучено зайві демонстраційні компоненти шаблону (Counter, Weather) та очищено навігаційне меню.
- Налаштовано `.gitignore` з виключенням тимчасових файлів збірки (`bin/`, `obj/`), каталогів публікації (`publish/`) та файлів локальної бази даних SQLite (`*.db`).

## ЛР 2: Модель предметної області
- `Rating` описано типом `decimal`, оскільки оцінка є точним десятковим числом (на відміну від `double`, де можлива похибка двійкового представлення).
- `DurationMinutes` збережено цілим числом `int` (хвилини), що дозволяє коректно виконувати SQL-агрегації `Sum` та `Average` в SQLite.
- `WatchedOn` має тип `DateOnly?`, оскільки час перегляду не важливий (лише календарна дата), а знак `?` дозволяє фіксувати заплановані стрічки, які ще не були переглянуті.
- Створено enum `MediaType` для типізації творів (Movie, Series, Anime, Documentary).

## ЛР 3: EF Core і SQLite
- Налаштовано підключення SQLite через `Data Source=cinelog.db`.
- У методі `OnModelCreating` задано перетворення `HasConversion<double>()` для `Rating`, оскільки SQLite не має вбудованого типу `decimal`.
- Використано реєстрацію `AddDbContextFactory` замість `AddDbContext` для підтримки незалежних операцій у компонентах Blazor.

## ЛР 4: Сторінки для роботи із записами
- Створено CRUD-сторінки для сутності `MediaItem` (`Index.razor`, `Create.razor`, `Details.razor`, `Edit.razor`, `Delete.razor`).
- Додано посторінковий перегляд (по 10 записів на сторінку) за допомогою `[SupplyParameterFromQuery]`. Кнопковий перемикач Paginator замінено на посилання зі статичним параметром адреси `?page=X`.
- Базу даних наповнено 15 початковими записами фільмів та серіалів.
- Пояснення 5 ключових місць згенерованого коду власними словами:
  1. `@page "/mediaitems"` та відсутність `@rendermode`: директива `@page` визначає HTTP-маршрут сторінки, а відсутність `@rendermode` означає роботу в режимі статичного серверного рендерингу (Static SSR) без постійного з'єднання WebSocket.
  2. `@inject IDbContextFactory<CineLogContext> DbFactory`: впроваджує фабрику контекстів БД, що дозволяє створювати короткоживучі екземпляри `CineLogContext` у межах кожної окремої операції (`await using var db = await DbFactory.CreateDbContextAsync()`).
  3. Передача запиту до таблиці/сітки: вираз формується як відкладений запит `IQueryable<MediaItem>` або зріз `Skip((CurrentPage - 1) * PageSize).Take(PageSize)`, тому вибірка виконується без зайвого навантаження на пам'ять.
  4. `EditForm` з атрибутом `FormName` та `[SupplyParameterFromForm]`: під час HTTP POST-запиту Blazor автоматично прив'язує поля форми до властивості моделі `MediaItem`, позначеної атрибутом `[SupplyParameterFromForm]`, за унікальним ім'ям `FormName`.
  5. `@bind-Value` та `OnValidSubmit` + `NavigationManager.NavigateTo`: двостороння прив'язка `@bind-Value` генерує атрибути `name` і `value` для HTML-полів вводу, а після успішної перевірки `DataAnnotationsValidator` викликається обробник `OnValidSubmit`, який зберігає зміни (`SaveChangesAsync()`) і виконує перенаправлення `NavigateTo("/mediaitems")`.

## ЛР 5: Власний компонент Blazor
- Створено компонент `MediaCard.razor` з параметрами даних `MediaItem` (`[EditorRequired]`) та вигляду `Caption` і `ShowDetails`.
- Використано компонент у `Details.razor` (повний опис) та в `Delete.razor` (скорочений огляд без розкриття анотації).

## ЛР 6: Валідація форм та опрацювання помилок
- Додано атрибути перевірки `[Required]`, `[StringLength]`, `[Range]` з україномовними повідомленнями про помилки.
- Реалізовано логічну перевірку між двома властивостями: дата перегляду `WatchedOn` не може бути раніше року прем'єри фільму `ReleaseYear`.
- Створено складений унікальний індекс `{ Title, ReleaseYear }` і перехоплення винятку `DbUpdateException` з кодом помилки SQLite `2067` (`SQLITE_CONSTRAINT_UNIQUE`).

## ЛР 7: Зв'язки між типами (довідники)
- Додано два довідники: `Genre` (жанри) та `Platform` (стрімінгові платформи), а також їхні CRUD-сторінки (`GenrePages/`, `PlatformPages/`).
- Пояснення напрямків зв'язків: один жанр (`Genre`, сторона "1") об'єднує багато медіатворів (`MediaItem`, сторона "*"), а одна платформа (`Platform`, сторона "1") транслює багато медіатворів (`MediaItem`, сторона "*"). Зовнішні ключі `GenreId` та `PlatformId` розміщено в залежній таблиці `MediaItems`.
- Усі зв'язки захищені правилом `DeleteBehavior.Restrict`, що унеможливлює випадкове видалення жанру або платформи, за якими вже закріплені медіатвори в каталозі.
- Форми створення та редагування доповнено спадними списками `<InputSelect>`, а сторінки `Index.razor`, `Details.razor`, `Delete.razor` завантажують навігаційні властивості через `.Include(x => x.Genre).Include(x => x.Platform)`.

## ЛР 8: LINQ, пошук та асинхронність
- Додано поле `TitleSearch` для регістронезалежного пошуку кирилицею в SQLite (`migrationBuilder.Sql("UPDATE MediaItems SET TitleSearch = lower(Title)")`).
- Реалізовано комплексне фільтрування за текстом, жанром, платформою та сортуванням (рейтинг, рік, тривалість) зі збереженням параметрів у посиланнях пагінації.
- Перевірка асинхронності (`async/await`): перевірено файли `MediaItemPages/Index.razor`, `Create.razor`, `Edit.razor`, `Details.razor`, `Delete.razor`, `GenrePages/*.razor`, `PlatformPages/*.razor`, `Program.cs` та `DbInitializer.cs`. Жодного синхронного виклику (`ToList()`, `FirstOrDefault()`, `SaveChanges()`, `.Result`, `.Wait()`) не виявлено; усі звернення до СКБД виконуються через `CreateDbContextAsync()`, `ToListAsync()`, `FirstOrDefaultAsync()`, `SaveChangesAsync()`.

## ЛР 9: Сторінка зведень
- Створено статичний сервіс `SummaryCalculator` для обчислення зведень за жанрами (`ByGenreAsync`), періодами (`ByMonthAsync`) та загального підсумку (`TotalAsync`).
- Реалізовано особливість проєкту: метод прогнозу темпу перегляду `CalculateBingeForecast` та генератор експорту `GenerateCsv`.

## ЛР 10: Оформлення інтерфейсу та зручність
- Додано україномовні підписи сторінок через `<PageTitle>`.
- Реалізовано повідомлення про успішне збереження через навігацію з параметром `?saved=true`.
- Забезпечено адаптивність верстки для мобільних екранів 360px (`.table-responsive`, `d-none d-md-table-cell`).

## ЛР 11: Вебсервіс (Minimal API)
- Реалізовано кінцеві точки `/api/media`, `/api/media/{id}`, `/api/summary` та `/api/export/csv` за допомогою `MapGet` та типізованих результатів `TypedResults.Ok` / `TypedResults.NotFound`.
- Створено DTO-тип `MediaItemDto`, що ізолює клієнтів від деталей внутрішньої моделі бази даних.
- Документовано API за допомогою специфікації OpenAPI та інтерфейсу Scalar.

## ЛР 12: Модульні тести (xUnit)
- Створено проєкт `CineLog.Tests` на базі xUnit та об'єднано його в розв'язок `CineLog.sln`.
- Реалізовано 6 модульних тестів (`[Fact]`) для `SummaryCalculator` з використанням SQLite в оперативній пам'яті (`Data Source=:memory:`): порожня вибірка, один запис (кількість 1), злиття записів одного жанру, загальна сума `TotalAsync`, групування за місяцями `ByMonthAsync` та перевірка власної особливості `CalculateBingeForecast`.
- Усі 6 тестів успішно проходять командою `dotnet test`.

## ЛР 13: Конфігурація, публікація, контейнеризація
- Рядок підключення та параметри `CineLog:PageSize`, `CineLog:Title` винесено до `appsettings.json`.
- Додано автоматичне застосування міграцій бази даних під час старту застосунку (`app.Services.CreateScope()`).
- Впроваджено журналювання подій через `ILogger<T>`.
- Створено оптимізовану збірку у конфігурації `Release` в каталог `publish/`.
