# 🚀 APIs נוספים - מדריך שימוש

## 📋 רשימת כל ה-APIs

### 1️⃣ GET - שליפת משרד + קריאות
```
GET /api/offices/{id}/tickets
```
**דוגמה:**
```bash
GET https://localhost:7095/api/offices/1/tickets
```

---

### 2️⃣ GET - סיכום כל המשרדים
```
GET /api/offices/summary
```
**דוגמה:**
```bash
GET https://localhost:7095/api/offices/summary
```

---

### 3️⃣ POST - הוספת משרד שטח ✨ חדש!
```
POST /api/offices/field
```
**Body:**
```json
{
  "officeCode": "HFA-003",
  "name": "משרד חיפה",
  "phone": "04-1234567",
  "hasPublicReception": true,
  "receptionAddress": "רח' הרצל 25, חיפה"
}
```

---

### 4️⃣ POST - הוספת משרד הנהלה ✨ חדש!
```
POST /api/offices/management
```
**Body:**
```json
{
  "officeCode": "BSH-MGT",
  "name": "הנהלת באר שבע",
  "phone": "08-9876543",
  "professionalManager": "דוד כהן"
}
```

---

### 5️⃣ POST - הוספת קריאת שירות ✨ חדש!
```
POST /api/offices/tickets
```
**Body:**
```json
{
  "officeId": 1,
  "requestType": "מחשוב",
  "description": "צריך מדפסת חדשה"
}
```

---

### 6️⃣ PATCH - עדכון סטטוס קריאה ✨ חדש!
```
PATCH /api/offices/tickets/{id}/status
```
**דוגמה:**
```
PATCH /api/offices/tickets/1/status
```
**Body:**
```json
{
  "status": "טופל"
}
```
**אפשרויות סטטוס:** `פתוח`, `בטיפול`, `טופל`

---

## 🧪 בדיקה ב-Swagger

1. הריצי את הפרויקט: `dotnet run`
2. פתחי: `https://localhost:7095/swagger`
3. תראי 6 APIs!

---

## 📊 תרחיש שלם:

```bash
# 1. הוסיפי משרד שטח חדש
POST /api/offices/field
{
  "officeCode": "HFA-003",
  "name": "משרד חיפה",
  "phone": "04-1234567",
  "hasPublicReception": true,
  "receptionAddress": "רח' הרצל 25"
}
# תקבלי: Id = 3

# 2. פתחי קריאת שירות למשרד
POST /api/offices/tickets
{
  "officeId": 3,
  "requestType": "ציוד",
  "description": "צריך כיסאות"
}
# תקבלי: Id = 6

# 3. שלפי את המשרד עם הקריאות
GET /api/offices/3/tickets

# 4. עדכני סטטוס לטופל
PATCH /api/offices/tickets/6/status
{
  "status": "טופל"
}

# 5. בדקי סיכום
GET /api/offices/summary
```

---

## 🎯 סיכום

יש לך עכשיו **6 APIs מלאים**:
- ✅ 2 GET (שליפה)
- ✅ 3 POST (הוספה)
- ✅ 1 PATCH (עדכון)

**CRUD מלא!** 🎉
