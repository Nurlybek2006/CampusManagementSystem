# Тестілеу есебі

## Автоматтандырылған нәтиже

2026-12-03 күні келесі команда орындалды:

```bash
dotnet test CampusManagementSystem.Tests/CampusManagementSystem.Tests.csproj --no-build --verbosity minimal
```

Нақты нәтиже: **43 өтті, 0 сәтсіз, 0 өткізіліп кетті**. Соңғы орындау уақыты: 720 мс.

| Топ | Тексерілген сценарийлер | Нәтиже |
|---|---|---|
| Іздеу | аты, тегі, мамандық, бос сұрау, Trim, табылмаған нәтиже | Өтті |
| Пагинация | 5 жазба, 2/соңғы бет, search сақтау, 0/теріс/үлкен бет, тұрақты Id реті, бос нәтиже, item range | Өтті |
| Файл | JPEG, PNG, >2 МБ, кеңейтім, fake PNG, MIME, бос файл, GUID, қайта кодтау, жою, traversal | Өтті |
| MVC қауіпсіздігі | controller authorization, Admin Create/Edit/Delete, anti-forgery | Өтті |
| Identity метадеректері | POST logout, authorization, login/register anti-forgery | Өтті |

Контроллер тесттері жеке EF Core InMemory дерекқорын пайдаланады және нақты `campus.db` файлын өзгертпейді. Файл тесттері әр іске қосылғанда бөлек уақытша бума жасап, соңында оны тазалайды.

## Қолмен/визуалды тексеру

- `dotnet build`: 0 warning, 0 error.
- `dotnet ef database update`: дерекқор миграцияға сәйкес.
- HTTP `/`: 200.
- Dashboard: [скриншот](screenshots/dashboard.png).
- Студенттер тізімі және пагинация: [скриншот](screenshots/students.png).
- Студент профилі: [скриншот](screenshots/student-profile.png).
- Browser рендерлеуі 1440×1000 өлшемінде Chrome headless арқылы тексерілді.

## Шектеу

Identity store-дың жасанды `AddToRoleAsync`/`DeleteAsync` failure инъекциясы автоматты тестте mock library қоспай орындалмады. Өндірістік кодта екі нәтиже де нақты тексеріледі және логталады. Бұл сценарийлер code review арқылы расталды; оларды тест өтті деп есепке қоспаймыз. WebApplicationFactory орнына controller + жеке InMemory store тәсілі қолданылды.
