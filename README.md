# CineLog - Каталог фільмів і серіалів

**Дисципліна:** Програмування на платформі .NET  
**Тема проєкту № 8:** Каталог фільмів і серіалів: твори, жанри, перегляди; уподобання та активність  
**Технологічний стек:** C# 13, .NET 9, ASP.NET Core Blazor (Static Server-Side Rendering), Entity Framework Core, SQLite, xUnit, OpenAPI / Scalar.

## Опис задуму
Застосунок «CineLog» призначений для персонального обліку кінопереглядів, ведення структурованої фільмотеки, каталогізації серіалів та аналізу глядацької активності. Користувач може додавати фільми й серіали, класифікувати їх за жанрами та стрімінговими платформами, ставити власні оцінки (рейтинг) і фіксувати дату перегляду.

## Як запустити проєкт
1. Встановіть .NET SDK 9.0 або новіший.
2. Клонуйте репозиторій або перейдіть до каталогу `CineLog/CineLog`.
3. Виконайте в терміналі:
   ```bash
   dotnet run
   ```
4. Відкрийте адресу, виведену в консолі (типово `http://localhost:5000` або `http://localhost:5108`).

## Особливість проєкту (Додаток Б)
**Експорт журналу переглядів у формат CSV та інтелектуальний аналіз екранного часу ("Watch Time & Binge Forecast")**:
Застосунок дозволяє експортувати фільмотеку у формат CSV для аналізу в електронних таблицях, а також розраховує загальний хронометраж переглянутого й прогноз часу, необхідного для перегляду списку запланованих стрічок.

## Діаграма класів моделі предметної області (ЛР 7)
```mermaid
classDiagram
    class MediaItem {
        +int Id
        +string Title
        +MediaType Type
        +int ReleaseYear
        +int DurationMinutes
        +decimal Rating
        +DateOnly? WatchedOn
        +int GenreId
        +int PlatformId
    }
    class Genre {
        +int Id
        +string Name
        +string? Description
    }
    class Platform {
        +int Id
        +string Name
        +string? Url
    }
    Genre "1" --> "*" MediaItem : класифікує
    Platform "1" --> "*" MediaItem : транслює
```

## Знімки екрана (ЛР 10)

### Каталог фільмів і серіалів
![Каталог фільмів і серіалів](docs/catalog.png)

### Форма додавання запису
![Форма додавання запису](docs/create_form.png)

### Сторінка зведень та аналітики
![Сторінка зведень](docs/summary.png)

## Документація Web API (ЛР 11)
Застосунок надає RESTful Minimal API:
- `GET /api/media` - список усіх медіатворів у форматі JSON;
- `GET /api/media/{id}` - детальна інформація про конкретний твір (повертає 404 у разі відсутності);
- `GET /api/summary` - статистичне зведення за жанрами;
- `GET /api/export/csv` - експорт переглянутого у формат CSV.

Інтерактивна документація OpenAPI доступна в режимі Development за адресою `/scalar` або `/openapi/v1.json`.

![Документація OpenAPI / Scalar](docs/api_scalar.png)

## Контейнеризація Docker (ЛР 13)
Для збирання та запуску контейнера:
```bash
# 1. Збирання образу через .NET SDK
dotnet publish -c Release --os linux --arch x64 -p:ContainerImageTag=latest /t:PublishContainer

# 2. Створення тому для бази даних
docker volume create cinelog-data

# 3. Запуск контейнера
docker run --rm -p 8080:8080 -v cinelog-data:/home/app/data -e ConnectionStrings__Default="Data Source=/home/app/data/cinelog.db" cinelog:latest
```
