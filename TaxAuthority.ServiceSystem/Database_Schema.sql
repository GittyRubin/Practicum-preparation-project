-- ========================================
-- סקריפט יצירת מסד נתונים - מערכת ניהול קריאות שירות
-- ========================================

-- יצירת טבלת משרדים (טבלת אב)
CREATE TABLE Offices (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OfficeCode NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    OfficeType NVARCHAR(20) NOT NULL, -- Discriminator: 'Field' או 'Management'
    
    -- שדות ספציפיים למשרד שטח (NULL אם משרד הנהלה)
    HasPublicReception BIT NULL,
    ReceptionAddress NVARCHAR(200) NULL,
    
    -- שדות ספציפיים למשרד הנהלה (NULL אם משרד שטח)
    ProfessionalManager NVARCHAR(100) NULL,
    
    CONSTRAINT CK_OfficeType CHECK (OfficeType IN ('Field', 'Management'))
);

-- יצירת טבלת קריאות שירות
CREATE TABLE ServiceTickets (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OfficeId INT NOT NULL,
    RequestType NVARCHAR(50) NULL, -- 'מחשוב', 'תחזוקה', 'ציוד'
    Description NVARCHAR(500) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'פתוח', -- 'פתוח', 'בטיפול', 'טופל'
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedDate DATETIME2 NULL,
    
    CONSTRAINT FK_ServiceTickets_Offices FOREIGN KEY (OfficeId) 
        REFERENCES Offices(Id) ON DELETE CASCADE,
    
    CONSTRAINT CK_Status CHECK (Status IN ('פתוח', 'בטיפול', 'טופל'))
);

-- אינדקסים לשיפור ביצועים
CREATE UNIQUE INDEX IX_Offices_OfficeCode ON Offices(OfficeCode);
CREATE INDEX IX_ServiceTickets_Status ON ServiceTickets(Status);
CREATE INDEX IX_ServiceTickets_OfficeId_Status ON ServiceTickets(OfficeId, Status);

-- ========================================
-- נתוני דוגמה (Seed Data)
-- ========================================

-- הוספת משרדי שטח
INSERT INTO Offices (OfficeCode, Name, Phone, OfficeType, HasPublicReception, ReceptionAddress)
VALUES 
    ('AKO-001', N'משרד חקירות עכו', '04-9876543', 'Field', 1, N'רח'' הגליל 10, עכו'),
    ('TLV-002', N'משרד שטח תל אביב', '03-1234567', 'Field', 1, N'רח'' דיזנגוף 50, תל אביב');

-- הוספת משרדי הנהלה
INSERT INTO Offices (OfficeCode, Name, Phone, OfficeType, ProfessionalManager)
VALUES 
    ('JRS-MGT', N'משרד הנהלה ירושלים', '02-5555555', 'Management', N'משה כהן'),
    ('HFA-MGT', N'משרד הנהלה חיפה', '04-8888888', 'Management', N'שרה לוי');

-- הוספת קריאות שירות
INSERT INTO ServiceTickets (OfficeId, RequestType, Description, Status, CreatedDate)
VALUES 
    (1, N'ציוד', N'דרוש מקלדת חדשה', N'פתוח', GETDATE()),
    (1, N'מחשוב', N'תקלה במחשב', N'בטיפול', GETDATE()),
    (2, N'תחזוקה', N'תיקון מזגן', N'פתוח', GETDATE()),
    (3, N'ציוד', N'כיסאות משרדיים', N'טופל', DATEADD(DAY, -5, GETDATE()));

-- ========================================
-- שאילתות בדיקה
-- ========================================

-- בדיקה: כל המשרדים
SELECT * FROM Offices;

-- בדיקה: כל הקריאות
SELECT * FROM ServiceTickets;

-- בדיקה: משרד ספציפי עם הקריאות שלו (דרישה 1)
SELECT 
    o.Id AS OfficeId,
    o.OfficeCode,
    o.Name AS OfficeName,
    o.Phone,
    o.OfficeType,
    st.Id AS TicketId,
    st.RequestType,
    st.Description,
    st.Status,
    st.CreatedDate
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
WHERE o.Id = 1;

-- בדיקה: רשימת משרדים + כמות קריאות פתוחות (דרישה 2)
SELECT 
    o.Id AS OfficeId,
    o.Name AS OfficeName,
    COUNT(CASE WHEN st.Status = N'פתוח' THEN 1 END) AS OpenTicketsCount
FROM Offices o
LEFT JOIN ServiceTickets st ON o.Id = st.OfficeId
GROUP BY o.Id, o.Name;
