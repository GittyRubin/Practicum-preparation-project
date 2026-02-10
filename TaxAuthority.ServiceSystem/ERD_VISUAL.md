# 📊 סרטוט ERD מפורט - מערכת ניהול קריאות שירות

## 🎨 תרשים ויזואלי מלא

```
╔═══════════════════════════════════════════════════════════════════════╗
║                         OFFICES (טבלת אב)                             ║
╠═══════════════════════════════════════════════════════════════════════╣
║  🔑 PK: Id (int, IDENTITY)                                            ║
║  🔒 UNIQUE: OfficeCode (nvarchar(20))                                 ║
║  📝 Name (nvarchar(100), NOT NULL)                                    ║
║  📞 Phone (nvarchar(20), NULL)                                        ║
║  🏷️  OfficeType (nvarchar(20), NOT NULL) ← Discriminator             ║
║                                                                        ║
║  --- שדות משרד שטח (NULL אם הנהלה) ---                                ║
║  ✅ HasPublicReception (bit, NULL)                                    ║
║  📍 ReceptionAddress (nvarchar(200), NULL)                            ║
║                                                                        ║
║  --- שדות משרד הנהלה (NULL אם שטח) ---                                ║
║  👤 ProfessionalManager (nvarchar(100), NULL)                         ║
╚═══════════════════════════════════════════════════════════════════════╝
                                    │
                                    │ 1 (משרד אחד)
                                    │
                                    │ קשר: Office → ServiceTickets
                                    │ FK: OfficeId
                                    │ Cascade Delete: כן
                                    │
                                    │ N (קריאות רבות)
                                    ▼
╔═══════════════════════════════════════════════════════════════════════╗
║                    SERVICE_TICKETS (קריאות שירות)                     ║
╠═══════════════════════════════════════════════════════════════════════╣
║  🔑 PK: Id (int, IDENTITY)                                            ║
║  🔗 FK: OfficeId (int, NOT NULL) → Offices.Id                         ║
║  📦 RequestType (nvarchar(50), NULL)                                  ║
║      אפשרויות: 'מחשוב', 'תחזוקה', 'ציוד'                             ║
║  📝 Description (nvarchar(500), NOT NULL)                             ║
║  🚦 Status (nvarchar(20), NOT NULL, DEFAULT='פתוח')                  ║
║      אפשרויות: 'פתוח', 'בטיפול', 'טופל'                              ║
║  📅 CreatedDate (datetime2, NOT NULL, DEFAULT=GETDATE())              ║
║  📅 UpdatedDate (datetime2, NULL)                                     ║
╚═══════════════════════════════════════════════════════════════════════╝


╔════════════════════════════════════════════════════════════════════════╗
║                          🏢 סוגי משרדים (ירושה)                       ║
╠════════════════════════════════════════════════════════════════════════╣
║                                                                         ║
║   ┌─────────────────────────────┐      ┌──────────────────────────┐   ║
║   │   FIELD OFFICE (משרד שטח)   │      │ MANAGEMENT OFFICE        │   ║
║   │                              │      │ (משרד הנהלה)             │   ║
║   ├──────────────────────────────┤      ├──────────────────────────┤   ║
║   │ OfficeType = 'Field'         │      │ OfficeType = 'Management'│   ║
║   │                              │      │                          │   ║
║   │ ✅ HasPublicReception        │      │ 👤 ProfessionalManager   │   ║
║   │ 📍 ReceptionAddress          │      │                          │   ║
║   │                              │      │                          │   ║
║   │ דוגמה:                       │      │ דוגמה:                   │   ║
║   │ "משרד חקירות עכו"            │      │ "הנהלת רשות המיסים"      │   ║
║   │ קבלת קהל: כן                 │      │ מנהל: "ישראל ישראלי"     │   ║
║   │ כתובת: "בן עמי 1, עכו"       │      │                          │   ║
║   └──────────────────────────────┘      └──────────────────────────┘   ║
║                                                                         ║
╚════════════════════════════════════════════════════════════════════════╝
```

---

## 📋 קרדינליות (Cardinality) - הסבר מפורט

### 1️⃣ Office → ServiceTickets (1:N)

```
Office (1) ──────────────────────> ServiceTickets (N)
   │                                      │
   │                                      │
   └─ משרד אחד                            └─ יכול להיות לו 0 או יותר קריאות
```

**משמעות:**
- כל קריאת שירות שייכת למשרד אחד בלבד (FK: OfficeId)
- משרד יכול להיות לו 0, 1, או הרבה קריאות שירות
- אם מוחקים משרד → כל הקריאות שלו נמחקות (Cascade Delete)

**דוגמה:**
```
משרד חקירות עכו (Id=1)
  ├─ קריאה #1: "מבקש מקלדת חדשה" (פתוח)
  ├─ קריאה #2: "תיקון מסך מחשב" (פתוח)
  └─ קריאה #3: "החלפת עכבר" (טופל)
```

---

## 🏗️ אסטרטגיית ירושה: TPH (Table-Per-Hierarchy)

### מה זה TPH?
כל סוגי המשרדים (שטח + הנהלה) נמצאים **באותה טבלה** (Offices).
השדה `OfficeType` (Discriminator) מבחין ביניהם.

### מבנה הטבלה בפועל:

| Id | OfficeCode | Name | Phone | OfficeType | HasPublicReception | ReceptionAddress | ProfessionalManager |
|----|------------|------|-------|------------|-------------------|------------------|---------------------|
| 1  | AKO-001    | משרד חקירות עכו | 04-xxx | **Field** | ✅ true | בן עמי 1, עכו | NULL |
| 2  | JRS-MGT    | הנהלת רשות המיסים | 02-xxx | **Management** | NULL | NULL | ישראל ישראלי |

### ✅ יתרונות TPH:
1. **ביצועים מהירים** - אין צורך ב-JOINs
2. **פשוט לתחזוקה** - טבלה אחת
3. **שאילתות קלות** - SELECT אחד מחזיר הכל
4. **מתאים כאשר ההבדלים קטנים** - רק 2-3 שדות שונים

### ❌ חסרונות TPH:
1. **שדות NULL** - שדות לא רלוונטיים יהיו NULL
2. **טבלה רחבה** - יותר עמודות

### 🔄 חלופה: TPT (Table-Per-Type)
```
Offices (טבלת אב)
  ├─ FieldOffices (טבלה נפרדת)
  └─ ManagementOffices (טבלה נפרדת)
```
**למה לא בחרתי?** דורש JOINs, מורכב יותר, לא שווה עבור 2-3 שדות בלבד.

---

## 🔍 אינדקסים (Indexes)

### 1. אינדקס ייחודי על קוד משרד
```sql
CREATE UNIQUE INDEX IX_Offices_OfficeCode ON Offices(OfficeCode);
```
**למה?** חיפוש מהיר לפי קוד משרד (AKO-001, JRS-MGT)

### 2. אינדקס על סטטוס קריאות
```sql
CREATE INDEX IX_ServiceTickets_Status ON ServiceTickets(Status);
```
**למה?** שאילתות כמו "כמה קריאות פתוחות יש?"

### 3. אינדקס מורכב (Composite)
```sql
CREATE INDEX IX_ServiceTickets_OfficeId_Status 
ON ServiceTickets(OfficeId, Status);
```
**למה?** ביצועים מיטביים עבור API 2 (ספירת קריאות פתוחות לפי משרד)

---

## 🎯 דוגמת נתונים מלאה

### טבלת Offices:
```
┌────┬────────────┬──────────────────────┬────────────┬────────────┬──────────────────┬──────────────────┬─────────────────────┐
│ Id │ OfficeCode │ Name                 │ Phone      │ OfficeType │ HasPublicRecep.  │ ReceptionAddress │ ProfessionalManager │
├────┼────────────┼──────────────────────┼────────────┼────────────┼──────────────────┼──────────────────┼─────────────────────┤
│ 1  │ AKO-001    │ משרד חקירות עכו      │ 04-9876543 │ Field      │ true             │ בן עמי 1, עכו    │ NULL                │
│ 2  │ JRS-MGT    │ הנהלת רשות המיסים    │ 02-1234567 │ Management │ NULL             │ NULL             │ ישראל ישראלי        │
│ 3  │ TLV-002    │ משרד שטח תל אביב     │ 03-1111111 │ Field      │ true             │ דיזנגוף 50       │ NULL                │
└────┴────────────┴──────────────────────┴────────────┴────────────┴──────────────────┴──────────────────┴─────────────────────┘
```

### טבלת ServiceTickets:
```
┌────┬──────────┬─────────────┬──────────────────────────┬─────────┬─────────────────────┬─────────────┐
│ Id │ OfficeId │ RequestType │ Description              │ Status  │ CreatedDate         │ UpdatedDate │
├────┼──────────┼─────────────┼──────────────────────────┼─────────┼─────────────────────┼─────────────┤
│ 1  │ 1        │ ציוד        │ מבקש מקלדת חדשה          │ פתוח    │ 2024-01-15 10:00:00 │ NULL        │
│ 2  │ 1        │ מחשוב       │ תיקון מסך מחשב           │ פתוח    │ 2024-01-16 11:30:00 │ NULL        │
│ 3  │ 2        │ תחזוקה      │ הזמנת ציוד משרדי         │ טופל    │ 2024-01-10 09:00:00 │ 2024-01-12  │
│ 4  │ 1        │ ציוד        │ החלפת עכבר               │ בטיפול │ 2024-01-17 14:00:00 │ 2024-01-17  │
│ 5  │ 3        │ מחשוב       │ התקנת תוכנה             │ פתוח    │ 2024-01-18 08:00:00 │ NULL        │
└────┴──────────┴─────────────┴──────────────────────────┴─────────┴─────────────────────┴─────────────┘
```

---

## 🔗 קשרים (Relationships) - הסבר מעמיק

### קשר 1: Office → ServiceTickets

**הגדרה ב-Entity Framework:**
```csharp
// בישות Office:
public ICollection<ServiceTicket> Tickets { get; set; }

// בישות ServiceTicket:
public int OfficeId { get; set; }  // FK
public Office Office { get; set; }  // Navigation Property
```

**הגדרה ב-DbContext:**
```csharp
modelBuilder.Entity<ServiceTicket>()
    .HasOne(t => t.Office)           // קריאה שייכת למשרד אחד
    .WithMany(o => o.Tickets)        // משרד יכול להיות לו קריאות רבות
    .HasForeignKey(t => t.OfficeId)  // מפתח זר
    .OnDelete(DeleteBehavior.Cascade); // מחיקה מדורגת
```

**SQL שנוצר:**
```sql
ALTER TABLE ServiceTickets
ADD CONSTRAINT FK_ServiceTickets_Offices 
FOREIGN KEY (OfficeId) REFERENCES Offices(Id) 
ON DELETE CASCADE;
```

---

## 📊 שאילתות SQL לדוגמה

### שאילתה 1: כל הקריאות של משרד ספציפי (API 1)
```sql
SELECT 
    o.Id AS OfficeId,
    o.OfficeCode,
    o.Name AS OfficeName,
    o.Phone,
    o.OfficeType,
    o.HasPublicReception,
    o.ReceptionAddress,
    o.ProfessionalManager,
    st.Id AS TicketId,
    st.RequestType,
    st.Description,
    st.Status,
    st.CreatedDate,
    st.UpdatedDate
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
WHERE o.Id = 1;
```

**תוצאה:**
```
משרד חקירות עכו (Id=1)
  ├─ קריאה #1: ציוד - מקלדת (פתוח)
  ├─ קריאה #2: מחשוב - תיקון מסך (פתוח)
  └─ קריאה #4: ציוד - עכבר (בטיפול)
```

### שאילתה 2: סיכום משרדים + קריאות פתוחות (API 2)
```sql
SELECT 
    o.Id AS OfficeId,
    o.Name,
    COUNT(CASE WHEN st.Status = N'פתוח' THEN 1 END) AS OpenTicketsCount
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
GROUP BY o.Id, o.Name;
```

**תוצאה:**
```
┌──────────┬──────────────────────┬──────────────────┐
│ OfficeId │ Name                 │ OpenTicketsCount │
├──────────┼──────────────────────┼──────────────────┤
│ 1        │ משרד חקירות עכו      │ 2                │
│ 2        │ הנהלת רשות המיסים    │ 0                │
│ 3        │ משרד שטח תל אביב     │ 1                │
└──────────┴──────────────────────┴──────────────────┘
```

---

## ✅ סיכום - האם עניתי על כל הדרישות?

### חלק 1: תכנון DB ✔️

| דרישה | מיקום | סטטוס |
|-------|-------|-------|
| סרטוט ERD | `ERD_Design.md` + `ERD_VISUAL.md` | ✅ |
| ישויות | Offices, ServiceTickets | ✅ |
| קשרים | Office → ServiceTickets (1:N) | ✅ |
| קרדינליות | 1:N מסומן בתרשים | ✅ |
| הגדרת טבלאות | `Database_Schema.sql` | ✅ |
| PK/FK | Id (PK), OfficeId (FK) | ✅ |

### חלק 2: קריאות API ✔️

| דרישה | Endpoint | Controller | Service | סטטוס |
|-------|----------|------------|---------|-------|
| API 1: משרד + קריאות | `GET /api/offices/{id}/tickets` | `GetOfficeTickets()` | `GetOfficeWithTicketsAsync()` | ✅ |
| API 2: סיכום משרדים | `GET /api/offices/summary` | `GetOfficesSummary()` | `GetOfficesSummaryAsync()` | ✅ |

---

## 🎓 נקודות חוזק בפתרון שלך

1. ✅ **ארכיטקטורה שכבתית** - DAL, BL, UI מופרדים
2. ✅ **TPH מוסבר היטב** - החלטה תכנונית נכונה
3. ✅ **DTOs** - הפרדה בין Entities ל-API
4. ✅ **Async/Await** - Best Practice
5. ✅ **LINQ** - שאילתות מובנות ב-C#
6. ✅ **Seed Data** - נתונים לבדיקה
7. ✅ **תיעוד מצוין** - README, DESIGN_DECISIONS, ERD
8. ✅ **הערות בקוד** - הסברים ברורים

---

## 🚀 סיכום סופי

**כן, עברת על כל הדרישות!** ✅

הפרויקט שלך:
- ✅ כולל ERD מלא עם קרדינליות
- ✅ כולל הגדרת טבלאות + PK/FK
- ✅ כולל 2 API endpoints כנדרש
- ✅ כולל קוד עובד ומסודר
- ✅ כולל תיעוד מצוין
- ✅ מדגים הבנה טכנולוגית עמוקה

**הכל נכון ומצוין!** 🎉

---

## 📝 טיפים לפני הגשה

1. ✅ ודא שהקוד קומפל ללא שגיאות
2. ✅ בדוק ש-Swagger עובד
3. ✅ הרץ את 2 ה-APIs ובדוק שהם מחזירים תוצאות
4. ✅ הדפס את `ERD_Design.md` או `ERD_VISUAL.md`
5. ✅ הדפס את `EXAM_SUMMARY.md` - זה מסכם הכל!

**בהצלחה במבחן!** 🎓
