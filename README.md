# Campus Management System

**Автор:** Sarsenbekuly Nurlibek  
**Тапсырма:** ASP.NET Core MVC, 6-апта

Campus Management System — студенттерді іздеу, беттерге бөлу, профильдерін басқару және қауіпсіз аватар жүктеу мүмкіндігі бар университеттік басқару жүйесі. Интерфейс толық қазақ тілінде, responsive Professional SaaS Dashboard стилінде жасалған.

## Негізгі мүмкіндіктер

- ASP.NET Core Identity арқылы тіркелу, кіру, POST арқылы шығу және `Admin`/`Student` рөлдері.
- Student CRUD; өзгерту мен жою тек `Admin` рөліне қолжетімді.
- `FirstName`, `LastName`, `Specialty` бойынша серверлік іздеу.
- `OrderBy`, `Skip`, `Take`, `CountAsync`, `ToListAsync` арқылы 5 жазбалық серверлік пагинация.
- JPEG/PNG аватарын жүктеу, алдын ала көру және алып тастау.
- SkiaSharp көмегімен сигнатураны/форматты декодтау, пиксель шегін тексеру және метадерексіз қайта кодтау.
- SQLite және EF Core миграциялары.
- Development ортасында ғана қосылатын 20 демонстрациялық студент.
- Нақты дерекқордан есептелетін dashboard статистикасы.
- Light/Dark режимі; таңдау `localStorage` ішінде сақталады.
- 43 автоматтандырылған тест жағдайы.

## Технологиялар

- .NET 10, ASP.NET Core MVC
- Entity Framework Core 10 және SQLite
- ASP.NET Core Identity
- SkiaSharp 4.148.0 (MIT лицензиясы)
- xUnit және EF Core InMemory
- Bootstrap 5, Razor Views, JavaScript, CSS

## Архитектура

`Controller → ViewModel/Service → DbContext → SQLite` бағыты қолданылады. Domain model ішінде `IFormFile` жоқ; файл тек Create/Edit ViewModel арқылы қабылданады. Файлдық операциялар `IProfileImageService` сервисіне бөлінген. Толық түсіндірме: [docs/architecture.md](docs/architecture.md).

## Іске қосу

Алғышарт: .NET 10 SDK.

```bash
dotnet restore
dotnet msbuild CampusManagementSystem.slnx -m:1
dotnet ef database update
dotnet run
```

Консоль көрсеткен localhost адресін браузерде ашыңыз. Алғашқы Development іске қосылуында 20 тестілік студент қосылады; қайталап іске қосқанда дубликат жасалмайды.

## Дерекқор конфигурациясы

Әдепкі байланыс `appsettings.json` ішінде:

```json
"DefaultConnection": "Data Source=campus.db"
```

Өндірістік құпияларды репозиторийге қоспаңыз; environment variables, User Secrets немесе сыртқы secret store қолданыңыз. Жергілікті `campus.db*` файлдары `.gitignore` арқылы еленбейді.

Admin аккаунтын Development ортасында қауіпсіз бастапқы жасау үшін парольді кодқа жазбай, environment variables беріңіз:

```powershell
$env:SeedAdmin__Email="admin@example.local"
$env:SeedAdmin__Password="өзіңіздің-күшті-құпия-сөзіңіз"
dotnet run
```

Бұл мәндер көрсетілмесе, Admin аккаунты автоматты жасалмайды.

## Миграциялар

Жобада `AddStudentProfileImage` миграциясы бар. Жаңа схема өзгерісінде:

```bash
dotnet ef migrations add MigrationName --output-dir Data/Migrations
dotnet ef database update
```

## Тесттер

```bash
dotnet test CampusManagementSystem.Tests/CampusManagementSystem.Tests.csproj
```

Соңғы нақты нәтиже: **43/43 өтті, 0 сәтсіз, 0 өткізіліп кетті**. Толық кесте: [docs/testing.md](docs/testing.md).

## Скриншоттар

### Dashboard

![Dashboard](docs/screenshots/dashboard.png)

### Студенттер тізімі

![Студенттер](docs/screenshots/students.png)

### Студент профилі

![Профиль](docs/screenshots/student-profile.png)

### Қосымша функционалдық дәлелдер

Барлық қосымша скриншоттар нақты жұмыс істеп тұрған қолданбадан Admin рөлімен, **1920×1080** browser viewport өлшемінде түсірілді.

| № | Сценарий | Скриншот |
|---:|---|---|
| 1 | Пагинацияның бірінші беті — 20 студенттің алғашқы 5 жазбасы | [01-pagination-first-page.png](docs/screenshots/01-pagination-first-page.png) |
| 2 | Пагинацияның екінші беті — 6–10 жазбалар және белсенді 2-бет | [02-pagination-second-page.png](docs/screenshots/02-pagination-second-page.png) |
| 3 | «Айдана» аты бойынша серверлік іздеу | [03-search-by-name.png](docs/screenshots/03-search-by-name.png) |
| 4 | «Ақпараттық жүйелер» мамандығы бойынша іздеу | [04-search-by-specialty.png](docs/screenshots/04-search-by-specialty.png) |
| 5 | Іздеу параметрінің екінші бетке өткенде сақталуы | [05-search-pagination.png](docs/screenshots/05-search-pagination.png) |
| 6 | Нәтиже табылмағандағы арнайы empty state | [06-empty-search.png](docs/screenshots/06-empty-search.png) |
| 7 | Нақты PNG аватары жүктелген уақытша студент профилі | [07-avatar-upload-success.png](docs/screenshots/07-avatar-upload-success.png) |
| 8 | Нақты `.txt` файлы жіберілгендегі серверлік кеңейтім қатесі | [08-invalid-file-extension.png](docs/screenshots/08-invalid-file-extension.png) |
| 9 | 2 100 000 байттық `.png` файлы жіберілгендегі 2 МБ шегі | [09-file-size-limit.png](docs/screenshots/09-file-size-limit.png) |
| 10 | Тақырып батырмасымен қосылған қараңғы режим | [10-dark-mode.png](docs/screenshots/10-dark-mode.png) |

## Қауіпсіздік

Файл өлшемі 2 МБ-пен шектеледі; кеңейтім, MIME, нақты декодталған формат, пиксель саны және path traversal қорғанысы тексеріледі. Файл атауы `Guid.NewGuid()` арқылы жасалады. CSRF үшін POST әрекеттерінде anti-forgery token, ал рөлдік операцияларда server-side authorization қолданылады. `X-Content-Type-Options: nosniff` тақырыбы қосылған. Толық талдау: [docs/security.md](docs/security.md).

`wwwroot` ішіндегі файлдар ашық URL арқылы қолжетімді. Сондықтан құпия немесе жеке құжаттарды онда сақтауға болмайды; бұл жоба `wwwroot/uploads/students` ішінде тек тексерілген профиль суреттерін сақтайды.

## Қорытынды

Тапсырмадағы іздеу, пагинация, қауіпсіз файл жүктеу, Identity, рөлдер, responsive интерфейс, тестілік деректер, автоматтандырылған тесттер және құжаттама жүзеге асырылды. Git remote өзгертілмеді, commit/push жасалмады.
