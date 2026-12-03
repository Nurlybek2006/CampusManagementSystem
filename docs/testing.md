# Тестілеу есебі

## Автоматтандырылған нәтиже

2026-12-03 күні келесі команда орындалды:

```bash
dotnet test CampusManagementSystem.Tests/CampusManagementSystem.Tests.csproj --no-build --verbosity minimal
```

Нақты нәтиже: **43 өтті, 0 сәтсіз, 0 өткізіліп кетті**. Соңғы орындау уақыты: 872 мс.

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

## Қосымша browser сценарийлері

2026-12-03 күні Chrome DevTools browser automation арқылы Admin сессиясымен қосымша 10 end-to-end сценарий орындалды. Viewport барлық жағдайда **1920×1080** болды. Скриншоттар PNG форматында, нақты localhost қолданбасынан алынды.

| № | Нақты тексеру | Нәтиже және дәлел |
|---:|---|---|
| 1 | Бірінші бетте дәл 5 кесте жолы және 1-бет белсенді | Өтті — [бірінші бет](screenshots/01-pagination-first-page.png) |
| 2 | Екінші бетте дәл 5 жол, ID 6–10 және 2-бет белсенді | Өтті — [екінші бет](screenshots/02-pagination-second-page.png) |
| 3 | `Айдана` аты бір нақты нәтижені қайтарады | Өтті — [атымен іздеу](screenshots/03-search-by-name.png) |
| 4 | `Ақпараттық жүйелер` 14 нәтижені қайтарады | Өтті — [мамандықпен іздеу](screenshots/04-search-by-specialty.png) |
| 5 | 2-бетте search input мәні мен URL параметрі сақталады | Өтті — [іздеу және пагинация](screenshots/05-search-pagination.png) |
| 6 | Жоқ мән үшін «Нәтиже табылмады» күйі шығады | Өтті — [empty state](screenshots/06-empty-search.png) |
| 7 | Нақты PNG серверде GUID атауымен сақталып, профильде көрсетіледі | Өтті — [аватар профилі](screenshots/07-avatar-upload-success.png) |
| 8 | Нақты `.txt` upload кезінде қазақша format қатесі шығады, Student сақталмайды | Өтті — [кеңейтім қатесі](screenshots/08-invalid-file-extension.png) |
| 9 | Нақты 2 100 000 байттық файл үшін 2 МБ қатесі шығады, Student сақталмайды | Өтті — [өлшем қатесі](screenshots/09-file-size-limit.png) |
| 10 | UI батырмасы `data-theme=dark` күйін қосады және dark палитра рендерленеді | Өтті — [dark mode](screenshots/10-dark-mode.png) |

Тексерістен кейін уақытша `Screenshot Avatar` студенті Admin UI арқылы жойылды, оның GUID avatar файлы да автоматты тазартылды. Жарамсыз файл сценарийлері Student жазбасын жасамады. Уақытша Admin аккаунты бөлек cleanup құралымен жойылды. Соңғы күй: **20 seed студент, 0 screenshot студент, 0 screenshot Admin, upload бумасында 0 уақытша файл**. `docs/screenshots` ішінде бұрынғы 3 файлмен бірге барлығы **13 PNG** бар.

Browser тексерісі барысында `Program.cs` ішіндегі static-file қорғанысы барлық `.js` файлдарын, соның ішінде `site.js`-ті де 404 етіп тұрғаны анықталды. Қорғаныс `/uploads/students` жолымен шектеліп, `/js/site.js` қайтадан HTTP 200 қайтарды; dark mode осы түзетуден кейін қайта тексерілді.

## Шектеу

Identity store-дың жасанды `AddToRoleAsync`/`DeleteAsync` failure инъекциясы автоматты тестте mock library қоспай орындалмады. Өндірістік кодта екі нәтиже де нақты тексеріледі және логталады. Бұл сценарийлер code review арқылы расталды; оларды тест өтті деп есепке қоспаймыз. WebApplicationFactory орнына controller + жеке InMemory store тәсілі қолданылды.
