# Архитектура

## Қабаттар

```mermaid
flowchart LR
    Browser[Browser / Razor View] --> Controller[Controllers]
    Controller --> VM[Strongly Typed ViewModels]
    Controller --> Image[IProfileImageService]
    Controller --> Db[ApplicationDbContext]
    Db --> SQLite[(SQLite)]
    Image --> Files[wwwroot/uploads/students]
    Identity[ASP.NET Core Identity] --> Db
```

- **Models:** `Student`, `ApplicationUser` және domain validation.
- **ViewModels:** формаға арналған `CreateStudentViewModel`/`EditStudentViewModel`, іздеу-пагинацияға арналған `StudentIndexViewModel`, dashboard статистикасы.
- **Controllers:** HTTP flow, ModelState, authorization және транзакциялық cleanup үйлестіруі.
- **Services:** файлды тексеру, қайта кодтау, сақтау және қауіпсіз жою.
- **Data:** Identity мен Student кестелерін біріктіретін `ApplicationDbContext`, миграциялар және Development seed.
- **Views:** қазақша, strongly typed Razor интерфейсі.

## Іздеу және пагинация

`StudentsController.Index` сұрауды `AsNoTracking()` арқылы бастайды. Бос емес іздеу Trim жасалғаннан кейін `Where` шартына түседі. `CountAsync` толық нәтижені есептейді, содан кейін тұрақты `OrderBy(Id) → Skip → Take → ToListAsync` тізбегі тек қажетті 5 жазбаны жүктейді. URL ішінде `searchString` және `pageNumber` сақталады.

## Файл жүктеу процесі

```mermaid
sequenceDiagram
    Browser->>StudentsController: multipart/form-data
    StudentsController->>ProfileImageService: SaveAsync(IFormFile)
    ProfileImageService->>ProfileImageService: size/ext/MIME/decode/dimensions
    ProfileImageService->>Files: GUID атауымен қайта кодтап сақтау
    ProfileImageService-->>StudentsController: салыстырмалы URL
    StudentsController->>ApplicationDbContext: SaveChangesAsync
    alt DB қатесі
        StudentsController->>ProfileImageService: жаңа файлды жою
    else Edit сәтті
        StudentsController->>ProfileImageService: ескі файлды жою
    end
```

Жаңа аватар сәтті сақталып, дерекқор жаңарғанға дейін ескі аватар жойылмайды. Domain model файл объектісіне тәуелді емес.

## Dependency Injection

`Program.cs` ішінде DbContext, Identity және `IProfileImageService → ProfileImageService` тіркеледі. Контроллерлер тәуелділіктерін constructor injection арқылы алады, бұл тестілеуді және жауапкершіліктерді бөлуді жеңілдетеді.
