# ERD - מערכת ניהול קריאות שירות רשות המיסים

## תרשים ישויות וקשרים

```
┌──────────────────────────────────────────┐
│          Offices (טבלת אב)                │
├──────────────────────────────────────────┤
│ PK: Id (int, IDENTITY)                   │
│     OfficeCode (nvarchar(20), UNIQUE)    │
│     Name (nvarchar(100), NOT NULL)       │
│     Phone (nvarchar(20))                 │
│     OfficeType (nvarchar(20))            │ -- Discriminator: 'Field'/'Management'
└──────────────────────────────────────────┘
           │
           │ 1
           │
           │ N
           ▼
┌──────────────────────────────────────────┐
│    ServiceTickets (קריאות שירות)         │
├──────────────────────────────────────────┤
│ PK: Id (int, IDENTITY)                   │
│ FK: OfficeId (int, NOT NULL)             │
│     RequestType (nvarchar(50))           │ -- 'מחשוב'/'תחזוקה'/'ציוד'
│     Description (nvarchar(500))          │
│     Status (nvarchar(20))                │ -- 'פתוח'/'בטיפול'/'טופל'
│     CreatedDate (datetime2, NOT NULL)    │
│     UpdatedDate (datetime2)              │
└──────────────────────────────────────────┘

┌──────────────────────────────────────────┐
│    FieldOffices (משרדי שטח)              │
├──────────────────────────────────────────┤
│ PK,FK: Id (int) → Offices.Id             │
│        HasPublicReception (bit)          │
│        ReceptionAddress (nvarchar(200))  │
└──────────────────────────────────────────┘

┌──────────────────────────────────────────┐
│  ManagementOffices (משרדי הנהלה)         │
├──────────────────────────────────────────┤
│ PK,FK: Id (int) → Offices.Id             │
│        ProfessionalManager (nvarchar(100))│
└──────────────────────────────────────────┘
```

## קרדינליות (Cardinality)
- **Office → ServiceTickets**: 1:N (משרד אחד יכול להיות לו 0 או יותר קריאות שירות)
- **Office → FieldOffice**: 1:0..1 (ירושה - משרד יכול להיות משרד שטח)
- **Office → ManagementOffice**: 1:0..1 (ירושה - משרד יכול להיות משרד הנהלה)

## אסטרטגיית ירושה
**TPH (Table-Per-Hierarchy)** - כל סוגי המשרדים באותה טבלה עם Discriminator.

### יתרונות:
- שאילתות מהירות יותר (אין JOINs)
- פשוט לתחזוקה
- מתאים כאשר ההבדלים בין הסוגים קטנים

### חסרונות:
- עמודות NULL עבור שדות שאינם רלוונטיים
- טבלה רחבה יותר

## אינדקסים מומלצים
```sql
-- אינדקס על קוד משרד (חיפושים תכופים)
CREATE UNIQUE INDEX IX_Offices_OfficeCode ON Offices(OfficeCode);

-- אינדקס על סטטוס קריאות (לשאילתות סיכום)
CREATE INDEX IX_ServiceTickets_Status ON ServiceTickets(Status);

-- אינדקס על OfficeId + Status (לביצועים מיטביים)
CREATE INDEX IX_ServiceTickets_OfficeId_Status ON ServiceTickets(OfficeId, Status);
```

## דוגמת נתונים
```
Office: Id=1, OfficeCode="AKO-001", Name="משרד חקירות עכו", Phone="04-1234567", OfficeType="Field"
FieldOffice: Id=1, HasPublicReception=true, ReceptionAddress="רח' הגליל 10, עכו"

ServiceTicket: Id=1, OfficeId=1, RequestType="ציוד", Description="מקלדת", Status="פתוח", CreatedDate="2024-01-15"
```
