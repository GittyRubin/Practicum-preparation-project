# 🎤 הכנה לראיון - שאלות ותשובות

## 🎯 שאלה 1: ספרי לי בקצרה על הפרויקט שפיתחת

### ✅ תשובה מומלצת:
"פיתחתי מערכת לניהול קריאות שירות עבור רשות המיסים. המערכת מאפשרת למנהלי משרדים לפתוח קריאות שירות (מחשוב, תחזוקה, ציוד) וממונה הרכש יכול לטפל בהן ולעדכן סטטוס.

בניתי את המערכת עם:
- **ASP.NET Core Web API** - צד שרת
- **Entity Framework Core** - גישה למסד נתונים
- **SQL Server** - מסד נתונים
- **ארכיטקטורה שכבתית** - DAL, BL, UI

יש שני סוגי משרדים: משרדי שטח (עם קבלת קהל) ומשרדי הנהלה (עם מנהל מקצועי)."

---

## 🎯 שאלה 2: למה בחרת ב-TPH ולא ב-TPT?

### ✅ תשובה מומלצת:
"בחרתי ב-**TPH (Table-Per-Hierarchy)** כי:

**יתרונות:**
1. **ביצועים** - אין צורך ב-JOINs, שאילתה אחת מחזירה הכל
2. **פשטות** - טבלה אחת קל יותר לתחזק
3. **מתאים למקרה שלי** - ההבדלים בין משרד שטח להנהלה קטנים (2-3 שדות)

**חסרונות:**
- יש שדות NULL (למשל, משרד הנהלה לא צריך ReceptionAddress)
- הטבלה רחבה יותר

**TPT** היה דורש 3 טבלאות ו-JOINs בכל שאילתה - לא שווה עבור ההבדלים הקטנים שיש לי."

---

## 🎯 שאלה 3: הסבירי את הקשר בין Office ל-ServiceTickets

### ✅ תשובה מומלצת:
"זה קשר **1:N (אחד לרבים)**:
- **משרד אחד** יכול להיות לו **0 או יותר קריאות שירות**
- **כל קריאה** שייכת **למשרד אחד בלבד**

**במימוש:**
- ServiceTickets יש **Foreign Key** (OfficeId) שמצביע על Offices
- הגדרתי **Cascade Delete** - אם מוחקים משרד, כל הקריאות שלו נמחקות אוטומטית
- ב-Entity Framework יש **Navigation Properties**: Office.Tickets ו-ServiceTicket.Office"

---

## 🎯 שאלה 4: למה Office הוא abstract?

### ✅ תשובה מומלצת:
"Office הוא **abstract** כי אין משרד 'כללי' - כל משרד חייב להיות **סוג ספציפי**:
- או **FieldOffice** (משרד שטח)
- או **ManagementOffice** (משרד הנהלה)

זה בדיוק כמו Animal - אין 'חיה כללית', יש Dog או Cat.

**בקוד:**
```csharp
// ❌ לא אפשרי
Office office = new Office();

// ✅ אפשרי
Office field = new FieldOffice();
Office management = new ManagementOffice();
```

זה מבטיח שכל משרד יהיה לו את השדות הנכונים."

---

## 🎯 שאלה 5: מה זה DTOs ולמה השתמשת בהם?

### ✅ תשובה מומלצת:
"**DTO = Data Transfer Object** - אובייקט להעברת נתונים.

**למה השתמשתי:**
1. **הפרדת דאגות** - ה-API לא חושף את ה-Entities הפנימיים
2. **שליטה** - אני בוחרת בדיוק מה לחשוף ללקוח
3. **מניעת Circular References** - Office מכיל Tickets, Ticket מכיל Office → בעיה בסריאליזציה
4. **גמישות** - יכולה לשנות את ה-DB בלי לשבור את ה-API

**דוגמה:**
- **Entity**: Office (עם כל השדות הפנימיים)
- **DTO**: OfficeDetailsDto (רק מה שהלקוח צריך)"

---

## 🎯 שאלה 6: הסבירי את ה-API הראשון

### ✅ תשובה מומלצת:
"**GET /api/offices/{id}/tickets**

**מטרה:** שליפת משרד ספציפי + כל הקריאות שלו

**מימוש:**
```csharp
context.Offices
    .Where(o => o.Id == officeId)
    .Select(o => new OfficeDetailsDto { ... })
    .FirstOrDefaultAsync();
```

**מה קורה:**
1. מחפש משרד לפי Id
2. ממיר ל-DTO (כולל את כל הקריאות)
3. מחזיר null אם לא נמצא

**SQL שנוצר:**
```sql
SELECT o.*, st.*
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
WHERE o.Id = @id
```

זה **LEFT JOIN** כי משרד יכול להיות בלי קריאות."

---

## 🎯 שאלה 7: הסבירי את ה-API השני

### ✅ תשובה מומלצת:
"**GET /api/offices/summary**

**מטרה:** רשימת כל המשרדים + כמה קריאות פתוחות יש לכל אחד

**מימוש:**
```csharp
context.Offices
    .Select(o => new OfficeSummaryDto
    {
        OfficeId = o.Id,
        Name = o.Name,
        OpenTicketsCount = o.Tickets.Count(t => t.Status == \"פתוח\")
    })
    .ToListAsync();
```

**מה קורה:**
1. עובר על כל המשרדים
2. סופר רק קריאות בסטטוס 'פתוח'
3. מחזיר סיכום

**שימוש:** דשבורד למנהלים - לראות איזה משרדים צריכים תשומת לב."

---

## 🎯 שאלה 8: מה זה Async/Await ולמה השתמשת?

### ✅ תשובה מומלצת:
"**Async/Await** = תכנות אסינכרוני - לא חוסם את ה-Thread בזמן המתנה.

**למה חשוב:**
1. **Scalability** - השרת יכול לטפל ביותר בקשות במקביל
2. **Best Practice** ב-ASP.NET Core
3. **פעולות I/O** (DB, Network) לוקחות זמן - אין סיבה לחכות

**דוגמה:**
```csharp
// ❌ סינכרוני - חוסם
var result = context.Offices.ToList();

// ✅ אסינכרוני - לא חוסם
var result = await context.Offices.ToListAsync();
```

בזמן שה-DB עובד, ה-Thread פנוי לטפל בבקשות אחרות."

---

## 🎯 שאלה 9: מה זה Dependency Injection?

### ✅ תשובה מומלצת:
"**DI = Dependency Injection** - דפוס עיצוב שמזריק תלויות במקום ליצור אותן.

**במערכת שלי:**
```csharp
// Program.cs
builder.Services.AddScoped<IOfficeService, OfficeService>();

// Controller
public OfficesController(IOfficeService officeService)
{
    // ASP.NET Core מזריק את ה-Service אוטומטית
}
```

**יתרונות:**
1. **Testability** - קל להחליף ל-Mock בטסטים
2. **Loose Coupling** - Controller לא תלוי במימוש ספציפי
3. **Flexibility** - קל להחליף מימושים

**Scoped** = מופע חדש לכל HTTP Request."

---

## 🎯 שאלה 10: איך הטפלת בשגיאות?

### ✅ תשובה מומלצת:
"**טיפול בסיסי:**
1. **404 Not Found** - אם משרד לא נמצא
2. **201 Created** - אחרי יצירת משרד/קריאה חדשה
3. **204 No Content** - אחרי עדכון מוצלח
4. **500 Internal Server Error** - שגיאות לא צפויות

**דוגמה:**
```csharp
var result = await service.GetOfficeWithTicketsAsync(id);
if (result == null)
    return NotFound(new { Message = \"Office not found\" });
return Ok(result);
```

**שיפורים אפשריים:**
- Global Exception Handler
- Logging (Serilog)
- Validation (FluentValidation)
- Custom Error Responses"

---

## 🎯 שאלה 11: מה היית משנה/משפרת?

### ✅ תשובה מומלצת:
"**שיפורים שהייתי מוסיפה:**

1. **Validation**
   - FluentValidation לבדיקת קלט
   - בדיקה שקוד משרד ייחודי

2. **Security**
   - Authentication (JWT)
   - Authorization (מנהל vs ממונה רכש)

3. **Logging**
   - Serilog לתיעוד פעולות
   - מעקב אחר שגיאות

4. **Testing**
   - Unit Tests (xUnit)
   - Integration Tests

5. **Pagination**
   - לא להחזיר אלפי קריאות בבת אחת

6. **Caching**
   - Redis לנתונים שמשתנים לעיתים רחוקות

**אבל** - למבחן של שעתיים, התמקדתי בדרישות הבסיסיות."

---

## 🎯 שאלה 12: הסבירי את מבנה הפרויקט

### ✅ תשובה מומלצת:
"**ארכיטקטורה שכבתית (Layered Architecture):**

**1. DAL (Data Access Layer)**
- Entities (Office, ServiceTicket)
- DbContext
- אחראי על גישה ל-DB

**2. BL (Business Logic)**
- Services (OfficeService)
- DTOs
- Interfaces
- לוגיקה עסקית

**3. UI (Presentation Layer)**
- Controllers
- Program.cs
- חשיפת API

**יתרונות:**
- **Separation of Concerns** - כל שכבה עם אחריות ברורה
- **Testability** - קל לבדוק כל שכבה בנפרד
- **Maintainability** - קל לשנות שכבה אחת בלי לפגוע באחרות
- **Reusability** - BL יכול לשמש גם ל-Web, גם ל-Mobile"

---

## 🎯 שאלה 13: מה זה LINQ?

### ✅ תשובה מומלצת:
"**LINQ = Language Integrated Query** - שפת שאילתות משולבת ב-C#.

**דוגמה מהפרויקט:**
```csharp
context.Offices
    .Where(o => o.Id == officeId)
    .Select(o => new OfficeDetailsDto { ... })
    .FirstOrDefaultAsync();
```

**יתרונות:**
1. **Type-Safe** - שגיאות בזמן קומפילציה
2. **קריא** - נראה כמו SQL אבל ב-C#
3. **IntelliSense** - השלמה אוטומטית
4. **גמיש** - עובד על DB, Arrays, Lists

**EF Core מתרגם ל-SQL:**
```sql
SELECT * FROM Offices WHERE Id = @id
```"

---

## 🎯 שאלה 14: מה זה Cascade Delete?

### ✅ תשובה מומלצת:
"**Cascade Delete** = מחיקה מדורגת.

**במערכת שלי:**
אם מוחקים משרד → כל הקריאות שלו נמחקות אוטומטית.

**הגדרה:**
```csharp
modelBuilder.Entity<ServiceTicket>()
    .HasOne(t => t.Office)
    .WithMany(o => o.Tickets)
    .OnDelete(DeleteBehavior.Cascade);
```

**למה זה הגיוני:**
- קריאת שירות לא יכולה להתקיים בלי משרד
- שומר על שלמות הנתונים
- מונע 'קריאות תלויות' ללא משרד

**חלופות:**
- **Restrict** - מונע מחיקה אם יש קריאות
- **SetNull** - מאפס את OfficeId (לא רלוונטי כאן)"

---

## 🎯 שאלה 15: איך בדקת שהמערכת עובדת?

### ✅ תשובה מומלצת:
"**בדיקות שעשיתי:**

1. **Swagger UI**
   - בדקתי את כל ה-APIs ידנית
   - ראיתי את התגובות

2. **Seed Data**
   - הוספתי נתונים ראשוניים ב-DbContext
   - 2 משרדים + 3 קריאות

3. **SQL Server Object Explorer**
   - בדקתי שהטבלאות נוצרו נכון
   - ראיתי את הנתונים ב-DB

4. **Postman** (אופציונלי)
   - בדיקות API מתקדמות

**תהליך:**
```
1. dotnet run
2. פתיחת Swagger
3. GET /api/offices/1/tickets → ראיתי 2 קריאות
4. GET /api/offices/summary → ראיתי סיכום
```

**שיפור:** Unit Tests + Integration Tests"

---

## 💡 טיפים לראיון:

### ✅ מה לעשות:
1. **דברי בביטחון** - את יודעת את החומר!
2. **תני דוגמאות** - מהקוד שלך
3. **הסבירי החלטות** - למה בחרת ב-TPH
4. **תהיי כנה** - "זה שיפור שהייתי מוסיפה"
5. **שאלי שאלות** - מראה עניין

### ❌ מה לא לעשות:
1. לא להגיד "אני לא יודעת" - נסי להסביר
2. לא להתנצל - "זה לא מושלם אבל..."
3. לא לדבר מהר מדי - קחי את הזמן
4. לא להמציא - אם לא יודעת, תגידי

---

## 🎯 משפטי מפתח לזכור:

1. "בחרתי ב-TPH בגלל הביצועים והפשטות"
2. "השתמשתי ב-DTOs להפרדת דאגות"
3. "הארכיטקטורה השכבתית מאפשרת תחזוקה קלה"
4. "Async/Await לביצועים טובים יותר"
5. "Cascade Delete שומר על שלמות הנתונים"

---

## 🚀 בהצלחה בראיון! 🎉

**את מוכנה! יש לך פרויקט מצוין והבנה עמוקה!**
