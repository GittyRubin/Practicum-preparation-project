# מערכת ניהול קריאות שירות - רשות המיסים
## פתרון מבחן פיתוח

---

## 📋 תוכן עניינים
1. [תכנון מסד נתונים](#תכנון-מסד-נתונים)
2. [ארכיטקטורה](#ארכיטקטורה)
3. [API Endpoints](#api-endpoints)
4. [הרצת המערכת](#הרצת-המערכת)
5. [החלטות תכנוניות](#החלטות-תכנוניות)

---

## 🗄️ תכנון מסד נתונים

### ERD - ישויות וקשרים
ראה קובץ: `ERD_Design.md`

### טבלאות

#### 1. Offices (טבלת אב)
```sql
- Id (PK, int, IDENTITY)
- OfficeCode (nvarchar(20), UNIQUE) - קוד משרד ייחודי
- Name (nvarchar(100)) - שם המשרד
- Phone (nvarchar(20)) - טלפון
- OfficeType (nvarchar(20)) - Discriminator: 'Field'/'Management'
- HasPublicReception (bit, nullable) - רק למשרד שטח
- ReceptionAddress (nvarchar(200), nullable) - רק למשרד שטח
- ProfessionalManager (nvarchar(100), nullable) - רק למשרד הנהלה
```

#### 2. ServiceTickets (קריאות שירות)
```sql
- Id (PK, int, IDENTITY)
- OfficeId (FK, int) → Offices.Id
- RequestType (nvarchar(50)) - סוג בקשה: מחשוב/תחזוקה/ציוד
- Description (nvarchar(500)) - תיאור הקריאה
- Status (nvarchar(20)) - סטטוס: פתוח/בטיפול/טופל
- CreatedDate (datetime2) - תאריך יצירה
- UpdatedDate (datetime2, nullable) - תאריך עדכון
```

### קרדינליות
- **Office → ServiceTickets**: 1:N (משרד אחד יכול להיות לו מספר קריאות)

### אסטרטגיית ירושה
**TPH (Table-Per-Hierarchy)** - כל סוגי המשרדים באותה טבלה.

**יתרונות:**
- ביצועים טובים (ללא JOINs)
- פשוט לתחזוקה
- מתאים כאשר ההבדלים קטנים

**חלופה שנשקלה:** TPT (Table-Per-Type) - טבלה נפרדת לכל סוג משרד.

---

## 🏗️ ארכיטקטורה

### שכבות המערכת

```
┌─────────────────────────────────────┐
│   UI Layer (Controllers)            │  ← API Controllers
├─────────────────────────────────────┤
│   BL Layer (Business Logic)         │  ← Services + DTOs
├─────────────────────────────────────┤
│   DAL Layer (Data Access)           │  ← Entities + DbContext
├─────────────────────────────────────┤
│   Database (SQL Server)             │
└─────────────────────────────────────┘
```

### 1. DAL (Data Access Layer)
**תיקייה:** `DAL/`

**Entities:**
- `Office.cs` - מחלקת אב מופשטת
- `FieldOffice.cs` - משרד שטח (יורש מ-Office)
- `ManagementOffice.cs` - משרד הנהלה (יורש מ-Office)
- `ServiceTicket.cs` - קריאת שירות

**DbContext:**
- `TaxDbContext.cs` - הגדרת הקשר למסד הנתונים
  - הגדרת TPH Discriminator
  - אינדקס ייחודי על OfficeCode
  - קשר 1:N עם Cascade Delete
  - Seed Data לבדיקות

### 2. BL (Business Logic Layer)
**תיקייה:** `BL/`

**DTOs (Data Transfer Objects):**
- `OfficeDetailsDto.cs` - פרטי משרד מלאים + קריאות
- `OfficeSummaryDto.cs` - סיכום משרד + ספירת קריאות פתוחות
- `TicketDto.cs` - פרטי קריאת שירות

**Services:**
- `IOfficeService.cs` - ממשק
- `OfficeService.cs` - לוגיקה עסקית
  - `GetOfficeWithTicketsAsync()` - דרישה 1
  - `GetOfficesSummaryAsync()` - דרישה 2

### 3. UI (Presentation Layer)
**תיקייה:** `UI/`

**Controllers:**
- `OfficesController.cs` - API endpoints

---

## 🔌 API Endpoints

### 1. שליפת משרד ספציפי + קריאות השירות שלו
**Endpoint:** `GET /api/offices/{id}/tickets`

**דוגמה:**
```http
GET /api/offices/1/tickets
```

**תגובה:**
```json
{
  "id": 1,
  "officeCode": "AKO-001",
  "name": "משרד חקירות עכו",
  "phone": "04-9876543",
  "officeType": "משרד שטח",
  "hasPublicReception": true,
  "receptionAddress": "בן עמי 1, עכו",
  "professionalManager": null,
  "tickets": [
    {
      "id": 1,
      "requestType": "ציוד",
      "description": "מבקש מקלדת חדשה",
      "status": "פתוח",
      "createdDate": "2024-01-15T10:30:00",
      "updatedDate": null,
      "officeId": 1
    }
  ]
}
```

**קוד:**
```csharp
[HttpGet("{id}/tickets")]
public async Task<ActionResult<OfficeDetailsDto>> GetOfficeTickets(int id)
{
    var result = await officeService.GetOfficeWithTicketsAsync(id);
    
    if (result == null)
        return NotFound(new { Message = $"Office with ID {id} not found" });
    
    return Ok(result);
}
```

---

### 2. רשימת משרדים + כמות קריאות פתוחות
**Endpoint:** `GET /api/offices/summary`

**דוגמה:**
```http
GET /api/offices/summary
```

**תגובה:**
```json
[
  {
    "officeId": 1,
    "name": "משרד חקירות עכו",
    "openTicketsCount": 2
  },
  {
    "officeId": 2,
    "name": "הנהלת רשות המיסים",
    "openTicketsCount": 0
  }
]
```

**קוד:**
```csharp
[HttpGet("summary")]
public async Task<ActionResult<List<OfficeSummaryDto>>> GetOfficesSummary()
{
    var result = await officeService.GetOfficesSummaryAsync();
    return Ok(result);
}
```

---

## 🚀 הרצת המערכת

### דרישות מקדימות
- .NET 8 SDK
- SQL Server / SQL Server Express
- Visual Studio 2022 או VS Code

### שלבי הרצה

1. **עדכון Connection String**
   ```json
   // UI/appsettings.json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=TaxServiceDB;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

2. **יצירת Migration**
   ```bash
   cd DAL
   dotnet ef migrations add InitialCreate --startup-project ../UI
   ```

3. **עדכון מסד הנתונים**
   ```bash
   dotnet ef database update --startup-project ../UI
   ```

4. **הרצת האפליקציה**
   ```bash
   cd UI
   dotnet run
   ```

5. **גישה ל-Swagger**
   ```
   https://localhost:5001/swagger
   ```

---

## 💡 החלטות תכנוניות

### 1. אסטרטגיית ירושה - TPH
**החלטה:** שימוש ב-Table-Per-Hierarchy

**נימוקים:**
- ההבדלים בין משרד שטח להנהלה קטנים (2-3 שדות)
- ביצועים טובים יותר (ללא JOINs)
- פשטות בתחזוקה
- מתאים למערכת קטנה-בינונית

**חלופה שנשקלה:** TPT (Table-Per-Type)
- יותר נורמלי
- אבל דורש JOINs בכל שאילתה
- מורכב יותר לתחזוקה

### 2. שימוש ב-DTOs
**החלטה:** הפרדה מלאה בין Entities ל-DTOs

**נימוקים:**
- הפרדת דאגות (Separation of Concerns)
- שליטה על מה שנחשף ב-API
- גמישות בשינויים עתידיים
- מניעת Over-posting/Under-posting

### 3. Async/Await
**החלטה:** כל פעולות ה-DB אסינכרוניות

**נימוקים:**
- ביצועים טובים יותר
- Scalability
- Best Practice ב-ASP.NET Core

### 4. Dependency Injection
**החלטה:** שימוש ב-DI לכל השירותים

**נימוקים:**
- Testability
- Loose Coupling
- Built-in ב-ASP.NET Core

### 5. סטטוסים בעברית
**החלטה:** שימוש בערכים בעברית ("פתוח", "בטיפול", "טופל")

**נימוקים:**
- התאמה לדרישות המבחן
- קריאות למשתמשים ישראליים

**שיפור אפשרי:** שימוש ב-Enum + תרגום

### 6. Cascade Delete
**החלטה:** מחיקת משרד מוחקת את כל הקריאות שלו

**נימוקים:**
- שמירה על שלמות הנתונים
- מניעת Orphan Records

**חלופה:** Restrict - מניעת מחיקה אם יש קריאות

---

## 📝 שיפורים אפשריים (מעבר לדרישות המבחן)

### 1. Validation
```csharp
[Required]
[StringLength(100)]
public string Name { get; set; }
```

### 2. Logging
```csharp
private readonly ILogger<OfficeService> _logger;
```

### 3. Exception Handling
```csharp
[ApiController]
public class GlobalExceptionHandler : ControllerBase
```

### 4. Pagination
```csharp
public async Task<PagedResult<OfficeSummaryDto>> GetOfficesSummaryAsync(int page, int pageSize)
```

### 5. Filtering & Sorting
```csharp
GET /api/offices/summary?status=פתוח&sortBy=name
```

### 6. Unit Tests
```csharp
[Fact]
public async Task GetOfficeWithTickets_ReturnsOffice_WhenExists()
```

### 7. Authentication & Authorization
```csharp
[Authorize(Roles = "PurchaseManager")]
```

### 8. Caching
```csharp
[ResponseCache(Duration = 60)]
```

---

## 📊 דוגמאות שאילתות SQL

### שאילתה 1: משרד + קריאות
```sql
SELECT 
    o.Id, o.OfficeCode, o.Name, o.Phone, o.OfficeType,
    o.HasPublicReception, o.ReceptionAddress, o.ProfessionalManager,
    st.Id AS TicketId, st.RequestType, st.Description, 
    st.Status, st.CreatedDate, st.UpdatedDate
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
WHERE o.Id = 1;
```

### שאילתה 2: סיכום משרדים
```sql
SELECT 
    o.Id AS OfficeId,
    o.Name,
    COUNT(CASE WHEN st.Status = N'פתוח' THEN 1 END) AS OpenTicketsCount
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
GROUP BY o.Id, o.Name;
```

---

## ✅ סיכום

המערכת עונה על כל דרישות המבחן:

✔️ **חלק 1 - תכנון DB:**
- ERD מלא עם ישויות, קשרים וקרדינליות
- הגדרת טבלאות ושדות
- PK/FK מוגדרים
- סקריפט SQL מלא

✔️ **חלק 2 - API:**
- קריאה 1: שליפת משרד + קריאות שירות
- קריאה 2: רשימת משרדים + ספירת קריאות פתוחות

✔️ **דגשים:**
- קוד ברור ומוסבר
- הערות על החלטות תכנוניות
- ארכיטקטורה נכונה (שכבות)
- Best Practices

---

**נוצר על ידי:** Amazon Q Developer  
**תאריך:** 2024  
**מטרה:** מבחן פיתוח - מערכת ניהול קריאות שירות
