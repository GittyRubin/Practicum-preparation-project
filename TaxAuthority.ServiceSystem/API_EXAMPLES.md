# דוגמאות שימוש ב-API

## 🔧 כלים לבדיקה
- Swagger UI: `https://localhost:5001/swagger`
- Postman
- curl
- Visual Studio HTTP Client (קובץ .http)

---

## 📡 API Endpoint 1: שליפת משרד ספציפי + קריאות שירות

### Request
```http
GET https://localhost:5001/api/offices/1/tickets
Accept: application/json
```

### Response - Success (200 OK)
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
    },
    {
      "id": 2,
      "requestType": "מחשוב",
      "description": "תיקון מסך מחשב",
      "status": "פתוח",
      "createdDate": "2024-01-16T14:20:00",
      "updatedDate": null,
      "officeId": 1
    }
  ]
}
```

### Response - Not Found (404)
```json
{
  "message": "Office with ID 999 not found"
}
```

### דוגמה עם curl
```bash
curl -X GET "https://localhost:5001/api/offices/1/tickets" -H "accept: application/json"
```

### דוגמה עם PowerShell
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/offices/1/tickets" -Method Get
```

---

## 📡 API Endpoint 2: רשימת משרדים + כמות קריאות פתוחות

### Request
```http
GET https://localhost:5001/api/offices/summary
Accept: application/json
```

### Response - Success (200 OK)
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

### דוגמה עם curl
```bash
curl -X GET "https://localhost:5001/api/offices/summary" -H "accept: application/json"
```

### דוגמה עם PowerShell
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/offices/summary" -Method Get
```

---

## 📝 קובץ .http לבדיקות (Visual Studio / VS Code)

צור קובץ `API_Tests.http` בפרויקט:

```http
### 1. בדיקת משרד שטח עם קריאות
GET https://localhost:5001/api/offices/1/tickets
Accept: application/json

###

### 2. בדיקת משרד הנהלה עם קריאות
GET https://localhost:5001/api/offices/2/tickets
Accept: application/json

###

### 3. בדיקת משרד שלא קיים (צריך להחזיר 404)
GET https://localhost:5001/api/offices/999/tickets
Accept: application/json

###

### 4. רשימת כל המשרדים עם סיכום
GET https://localhost:5001/api/offices/summary
Accept: application/json

###
```

---

## 🧪 תרחישי בדיקה (Test Scenarios)

### תרחיש 1: משרד שטח עם קריאות פתוחות
**Request:** `GET /api/offices/1/tickets`

**Expected:**
- Status: 200 OK
- `officeType`: "משרד שטח"
- `hasPublicReception`: true
- `receptionAddress`: לא null
- `professionalManager`: null
- `tickets`: מערך עם לפחות קריאה אחת

### תרחיש 2: משרד הנהלה
**Request:** `GET /api/offices/2/tickets`

**Expected:**
- Status: 200 OK
- `officeType`: "משרד הנהלה"
- `hasPublicReception`: null
- `receptionAddress`: null
- `professionalManager`: לא null

### תרחיש 3: משרד לא קיים
**Request:** `GET /api/offices/999/tickets`

**Expected:**
- Status: 404 Not Found
- Body: `{ "message": "Office with ID 999 not found" }`

### תרחיש 4: סיכום משרדים
**Request:** `GET /api/offices/summary`

**Expected:**
- Status: 200 OK
- מערך עם לפחות 2 משרדים
- כל משרד עם `officeId`, `name`, `openTicketsCount`
- `openTicketsCount` >= 0

---

## 📊 דוגמאות תגובות לפי סוג משרד

### משרד שטח (Field Office)
```json
{
  "id": 1,
  "officeCode": "AKO-001",
  "name": "משרד חקירות עכו",
  "phone": "04-9876543",
  "officeType": "משרד שטח",
  "hasPublicReception": true,           // ← ספציפי למשרד שטח
  "receptionAddress": "בן עמי 1, עכו",  // ← ספציפי למשרד שטח
  "professionalManager": null,          // ← null במשרד שטח
  "tickets": [...]
}
```

### משרד הנהלה (Management Office)
```json
{
  "id": 2,
  "officeCode": "JRS-MGT",
  "name": "הנהלת רשות המיסים",
  "phone": "02-1234567",
  "officeType": "משרד הנהלה",
  "hasPublicReception": null,                    // ← null במשרד הנהלה
  "receptionAddress": null,                      // ← null במשרד הנהלה
  "professionalManager": "ישראל ישראלי",        // ← ספציפי למשרד הנהלה
  "tickets": [...]
}
```

---

## 🔍 דוגמאות לסוגי קריאות שירות

### קריאה פתוחה
```json
{
  "id": 1,
  "requestType": "ציוד",
  "description": "מבקש מקלדת חדשה",
  "status": "פתוח",
  "createdDate": "2024-01-15T10:30:00",
  "updatedDate": null,
  "officeId": 1
}
```

### קריאה בטיפול
```json
{
  "id": 2,
  "requestType": "מחשוב",
  "description": "תקלה במחשב",
  "status": "בטיפול",
  "createdDate": "2024-01-14T09:00:00",
  "updatedDate": "2024-01-15T11:00:00",
  "officeId": 1
}
```

### קריאה שטופלה
```json
{
  "id": 3,
  "requestType": "תחזוקה",
  "description": "תיקון מזגן",
  "status": "טופל",
  "createdDate": "2024-01-10T08:00:00",
  "updatedDate": "2024-01-12T16:30:00",
  "officeId": 2
}
```

---

## 📈 דוגמאות לתוצאות סיכום

### משרד עם קריאות פתוחות
```json
{
  "officeId": 1,
  "name": "משרד חקירות עכו",
  "openTicketsCount": 3
}
```

### משרד ללא קריאות פתוחות
```json
{
  "officeId": 2,
  "name": "הנהלת רשות המיסים",
  "openTicketsCount": 0
}
```

### משרד עם קריאות שטופלו (לא נספרות)
```json
{
  "officeId": 3,
  "name": "משרד תל אביב",
  "openTicketsCount": 0  // יש קריאות, אבל כולן בסטטוס "טופל"
}
```

---

## 🎯 בדיקות Postman

### Collection: Tax Service System

#### Request 1: Get Office with Tickets
```
Method: GET
URL: {{baseUrl}}/api/offices/1/tickets
Headers:
  Accept: application/json

Tests:
pm.test("Status code is 200", function () {
    pm.response.to.have.status(200);
});

pm.test("Response has office details", function () {
    var jsonData = pm.response.json();
    pm.expect(jsonData).to.have.property('id');
    pm.expect(jsonData).to.have.property('name');
    pm.expect(jsonData).to.have.property('tickets');
});

pm.test("Tickets is an array", function () {
    var jsonData = pm.response.json();
    pm.expect(jsonData.tickets).to.be.an('array');
});
```

#### Request 2: Get Offices Summary
```
Method: GET
URL: {{baseUrl}}/api/offices/summary
Headers:
  Accept: application/json

Tests:
pm.test("Status code is 200", function () {
    pm.response.to.have.status(200);
});

pm.test("Response is an array", function () {
    pm.response.to.be.json;
    pm.response.to.be.an('array');
});

pm.test("Each office has required fields", function () {
    var jsonData = pm.response.json();
    jsonData.forEach(function(office) {
        pm.expect(office).to.have.property('officeId');
        pm.expect(office).to.have.property('name');
        pm.expect(office).to.have.property('openTicketsCount');
    });
});
```

#### Environment Variables
```json
{
  "baseUrl": "https://localhost:5001"
}
```

---

## 🐛 טיפול בשגיאות נפוצות

### שגיאה 1: Certificate Error
```
The SSL connection could not be established
```

**פתרון:**
```bash
dotnet dev-certs https --trust
```

### שגיאה 2: Port Already in Use
```
Failed to bind to address https://127.0.0.1:5001
```

**פתרון:** שנה את הפורט ב-`launchSettings.json`

### שגיאה 3: Database Not Found
```
Cannot open database "TaxServiceDB"
```

**פתרון:**
```bash
dotnet ef database update --startup-project UI
```

---

## 📚 סיכום Endpoints

| Method | Endpoint | תיאור | Response |
|--------|----------|-------|----------|
| GET | `/api/offices/{id}/tickets` | משרד + קריאות | OfficeDetailsDto |
| GET | `/api/offices/summary` | סיכום משרדים | List<OfficeSummaryDto> |

---

## 🎓 טיפים לבדיקה

1. **התחל עם Swagger** - הכי קל לבדיקה ראשונית
2. **השתמש ב-.http files** - נוח לפיתוח
3. **צור Postman Collection** - לבדיקות חוזרות
4. **בדוק Edge Cases:**
   - משרד שלא קיים (404)
   - משרד ללא קריאות (מערך ריק)
   - ID שלילי או 0
5. **בדוק שני סוגי משרדים** - שטח והנהלה
6. **בדוק סטטוסים שונים** - פתוח, בטיפול, טופל

---

**הערה:** כל הדוגמאות מניחות שהשרת רץ על `https://localhost:5001`
