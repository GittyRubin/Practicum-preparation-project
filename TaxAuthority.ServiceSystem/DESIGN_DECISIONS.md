# החלטות תכנוניות והנחות עבודה

## 1. מודל הנתונים

### החלטה: TPH (Table-Per-Hierarchy)
**מה עשיתי:**
- כל סוגי המשרדים (שטח + הנהלה) באותה טבלה `Offices`
- עמודת Discriminator בשם `OfficeType` מבחינה בין הסוגים
- שדות ספציפיים (כמו `HasPublicReception`) יכולים להיות NULL

**למה:**
- ההבדלים בין הסוגים קטנים (2-3 שדות בלבד)
- ביצועים מעולים - אין צורך ב-JOINs
- שאילתות פשוטות יותר
- Entity Framework תומך בזה out-of-the-box

**חלופות שנשקלו:**

#### TPT (Table-Per-Type):
```
Offices (Id, OfficeCode, Name, Phone)
    ↓
FieldOffices (Id FK, HasPublicReception, ReceptionAddress)
ManagementOffices (Id FK, ProfessionalManager)
```
**יתרונות:** נורמליזציה מלאה, אין NULL
**חסרונות:** דורש JOIN בכל שאילתה, מורכב יותר

#### TPC (Table-Per-Concrete-Class):
```
FieldOffices (Id, OfficeCode, Name, Phone, HasPublicReception, ReceptionAddress)
ManagementOffices (Id, OfficeCode, Name, Phone, ProfessionalManager)
```
**יתרונות:** אין NULL, אין JOINs
**חסרונות:** כפילות נתונים, קשה לשאול על כל המשרדים ביחד

---

## 2. שדות בישויות

### Office (מחלקת אב)
```csharp
public abstract class Office
{
    public int Id { get; set; }
    public string OfficeCode { get; set; }  // ← הוספתי
    public string Name { get; set; }
    public string? Phone { get; set; }      // ← הוספתי (שדה משותף)
    public ICollection<ServiceTicket> Tickets { get; set; }
}
```

**הנחות:**
- `OfficeCode` - קוד ייחודי למשרד (לדוגמה: "AKO-001")
- `Phone` - שדה משותף לשני סוגי המשרדים (לפי דרישות המבחן)
- `abstract` - לא ניתן ליצור משרד "גנרי", רק שטח או הנהלה

### ServiceTicket
```csharp
public class ServiceTicket
{
    public int Id { get; set; }
    public string RequestType { get; set; }     // ← הוספתי
    public string Description { get; set; }
    public string Status { get; set; }
    public DateTime CreatedDate { get; set; }   // ← הוספתי
    public DateTime? UpdatedDate { get; set; }  // ← הוספתי
    public int OfficeId { get; set; }
    public Office Office { get; set; }
}
```

**הנחות:**
- `RequestType` - סוג הבקשה: "מחשוב", "תחזוקה", "ציוד"
- `Status` - ברירת מחדל "פתוח", אפשרויות: "פתוח", "בטיפול", "טופל"
- `CreatedDate` - נוצר אוטומטית בעת יצירת הקריאה
- `UpdatedDate` - nullable, מתעדכן רק כשיש שינוי

**שיפור אפשרי:**
```csharp
public enum RequestType { Computing, Maintenance, Equipment }
public enum TicketStatus { Open, InProgress, Handled }
```
יתרון: Type-safety, אבל דורש תרגום לעברית בשכבת ה-Presentation

---

## 3. קשרים בין ישויות

### Office → ServiceTickets (1:N)
```csharp
// ב-Office
public ICollection<ServiceTicket> Tickets { get; set; }

// ב-ServiceTicket
public int OfficeId { get; set; }
public Office Office { get; set; }
```

**הגדרה ב-DbContext:**
```csharp
modelBuilder.Entity<ServiceTicket>()
    .HasOne(t => t.Office)
    .WithMany(o => o.Tickets)
    .HasForeignKey(t => t.OfficeId)
    .OnDelete(DeleteBehavior.Cascade);
```

**החלטה:** Cascade Delete
- מחיקת משרד → מוחק את כל הקריאות שלו
- **נימוק:** קריאת שירות לא יכולה להתקיים ללא משרד
- **חלופה:** `Restrict` - מונע מחיקה אם יש קריאות (בטוח יותר)

---

## 4. DTOs (Data Transfer Objects)

### למה להפריד Entities מ-DTOs?

**Entities (DAL):**
```csharp
public class Office
{
    public ICollection<ServiceTicket> Tickets { get; set; }  // Navigation Property
}
```

**DTOs (BL):**
```csharp
public class OfficeDetailsDto
{
    public List<TicketDto> Tickets { get; set; }  // רשימה פשוטה
}
```

**יתרונות:**
1. **שליטה על ה-API** - אני קובע מה נחשף
2. **מניעת Circular References** - Office → Tickets → Office → ...
3. **גמישות** - יכול להוסיף שדות מחושבים
4. **ביטחון** - לא חושף שדות פנימיים

**דוגמה:**
```csharp
OfficeType = o is FieldOffice ? "משרד שטח" : "משרד הנהלה"
```
במקום לחשוף את ה-Discriminator הפנימי "Field"/"Management"

---

## 5. שכבת ה-Service

### למה לא לשאול ישירות מה-Controller?

**רע:**
```csharp
[HttpGet("{id}")]
public async Task<ActionResult> Get(int id)
{
    var office = await _context.Offices
        .Include(o => o.Tickets)
        .FirstOrDefaultAsync(o => o.Id == id);
    return Ok(office);
}
```

**טוב:**
```csharp
[HttpGet("{id}")]
public async Task<ActionResult> Get(int id)
{
    var result = await _officeService.GetOfficeWithTicketsAsync(id);
    if (result == null) return NotFound();
    return Ok(result);
}
```

**יתרונות:**
1. **Separation of Concerns** - Controller רק מנתב, Service מכיל לוגיקה
2. **Testability** - קל לבדוק את ה-Service בנפרד
3. **Reusability** - יכול להשתמש ב-Service ממקומות שונים
4. **Maintainability** - שינויים בלוגיקה רק במקום אחד

---

## 6. שאילתות LINQ

### דרישה 1: משרד + קריאות
```csharp
return await context.Offices
    .Where(o => o.Id == officeId)
    .Select(o => new OfficeDetailsDto
    {
        Id = o.Id,
        OfficeCode = o.OfficeCode,
        Name = o.Name,
        // ...
        Tickets = o.Tickets.Select(t => new TicketDto { ... }).ToList()
    })
    .FirstOrDefaultAsync();
```

**למה Select ולא Include?**
- `Include` מביא את כל ה-Entity (עם Navigation Properties)
- `Select` מאפשר לי לבחור בדיוק מה אני רוצה
- ביצועים טובים יותר - פחות נתונים מהDB

**SQL שנוצר:**
```sql
SELECT o.Id, o.OfficeCode, o.Name, ..., t.Id, t.Description, ...
FROM Offices o
LEFT JOIN ServiceTickets t ON o.Id = t.OfficeId
WHERE o.Id = @p0
```

### דרישה 2: סיכום משרדים
```csharp
return await context.Offices
    .Select(o => new OfficeSummaryDto
    {
        OfficeId = o.Id,
        Name = o.Name,
        OpenTicketsCount = o.Tickets.Count(t => t.Status == "פתוח")
    })
    .ToListAsync();
```

**למה Count בתוך Select?**
- מתבצע ב-SQL (לא בזיכרון)
- ביצועים מעולים

**SQL שנוצר:**
```sql
SELECT 
    o.Id AS OfficeId,
    o.Name,
    (SELECT COUNT(*) FROM ServiceTickets t 
     WHERE t.OfficeId = o.Id AND t.Status = N'פתוח') AS OpenTicketsCount
FROM Offices o
```

---

## 7. אינדקסים

### אינדקס ייחודי על OfficeCode
```csharp
modelBuilder.Entity<Office>()
    .HasIndex(o => o.OfficeCode)
    .IsUnique();
```

**למה:**
- מבטיח שלא יהיו שני משרדים עם אותו קוד
- מאיץ חיפושים לפי קוד משרד

### אינדקסים נוספים (לא מומשו, אבל מומלצים)
```sql
CREATE INDEX IX_ServiceTickets_Status ON ServiceTickets(Status);
CREATE INDEX IX_ServiceTickets_OfficeId_Status ON ServiceTickets(OfficeId, Status);
```

**למה:**
- שאילתה 2 סופרת קריאות לפי סטטוס → אינדקס על Status
- Composite Index (OfficeId + Status) מאיץ את השאילתה עוד יותר

---

## 8. Seed Data

### למה להוסיף נתונים ראשוניים?
```csharp
modelBuilder.Entity<FieldOffice>().HasData(
    new FieldOffice { Id = 1, OfficeCode = "AKO-001", ... }
);
```

**יתרונות:**
1. **בדיקות מהירות** - אין צורך להוסיף נתונים ידנית
2. **Demo** - המערכת עובדת מיד אחרי ההתקנה
3. **Tests** - נתונים קבועים לבדיקות

**חסרונות:**
- נתונים "קשיחים" בקוד
- שינוי דורש Migration חדש

**חלופה:** קובץ SQL נפרד או API להוספת נתונים

---

## 9. Async/Await

### למה כל הפעולות אסינכרוניות?
```csharp
public async Task<OfficeDetailsDto?> GetOfficeWithTicketsAsync(int officeId)
{
    return await context.Offices...
}
```

**יתרונות:**
1. **Scalability** - השרת יכול לטפל ביותר בקשות במקביל
2. **Responsiveness** - לא חוסם את ה-Thread
3. **Best Practice** - כל פעולות I/O צריכות להיות async

**כלל אצבע:**
- פעולות DB → async
- פעולות File → async
- פעולות HTTP → async
- חישובים → sync (אלא אם כן ארוכים מאוד)

---

## 10. Error Handling

### מה קורה אם משרד לא קיים?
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

**החלטה:** החזרת 404 Not Found
- **נימוק:** המשאב לא קיים
- **חלופה:** 400 Bad Request (אם ה-ID לא תקין)

**שיפור אפשרי:**
```csharp
try
{
    var result = await officeService.GetOfficeWithTicketsAsync(id);
    return Ok(result);
}
catch (NotFoundException ex)
{
    return NotFound(new { ex.Message });
}
catch (Exception ex)
{
    _logger.LogError(ex, "Error getting office {OfficeId}", id);
    return StatusCode(500, "Internal server error");
}
```

---

## 11. Validation

### מה חסר? (מעבר לדרישות המבחן)

**Data Annotations:**
```csharp
public class Office
{
    [Required]
    [StringLength(20)]
    public string OfficeCode { get; set; }
    
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; }
    
    [Phone]
    public string? Phone { get; set; }
}
```

**Fluent Validation:**
```csharp
public class CreateOfficeValidator : AbstractValidator<CreateOfficeDto>
{
    public CreateOfficeValidator()
    {
        RuleFor(x => x.OfficeCode)
            .NotEmpty()
            .MaximumLength(20)
            .Matches("^[A-Z]{3}-[0-9]{3}$");
    }
}
```

---

## 12. סיכום החלטות מרכזיות

| החלטה | נימוק | חלופה |
|-------|-------|-------|
| TPH | ביצועים + פשטות | TPT (נורמליזציה) |
| DTOs | הפרדת דאגות | AutoMapper |
| Async | Scalability | Sync (פשוט יותר) |
| Cascade Delete | שלמות נתונים | Restrict (בטוח יותר) |
| Service Layer | Testability | Controller ישיר (פשוט יותר) |
| Seed Data | בדיקות מהירות | SQL Script נפרד |
| Hebrew Status | דרישות המבחן | Enum + תרגום |

---

## 13. מה הייתי משנה בפרויקט אמיתי?

1. **Enums במקום Strings:**
   ```csharp
   public enum TicketStatus { Open, InProgress, Handled }
   ```

2. **Validation מלא:**
   - FluentValidation
   - Data Annotations
   - Custom Validators

3. **Logging:**
   ```csharp
   _logger.LogInformation("Getting office {OfficeId}", id);
   ```

4. **Exception Handling:**
   - Global Exception Handler
   - Custom Exceptions
   - Problem Details

5. **Unit Tests:**
   ```csharp
   [Fact]
   public async Task GetOffice_ReturnsOffice_WhenExists()
   ```

6. **Pagination:**
   ```csharp
   public async Task<PagedResult<OfficeSummaryDto>> GetOffices(int page, int size)
   ```

7. **Filtering & Sorting:**
   ```csharp
   GET /api/offices?status=פתוח&sortBy=name&order=desc
   ```

8. **Authentication & Authorization:**
   ```csharp
   [Authorize(Roles = "PurchaseManager")]
   ```

9. **Caching:**
   ```csharp
   [ResponseCache(Duration = 60)]
   ```

10. **API Versioning:**
    ```csharp
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/offices")]
    ```

---

**סיכום:** הפתרון מתמקד בדרישות המבחן תוך שמירה על עקרונות תכנון נכונים ו-Best Practices.
