using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities;

public class ServiceTicket
{
    public int Id { get; set; }
    public string RequestType { get; set; } = string.Empty; // סוג בקשה: מחשוב/תחזוקה/ציוד
    public string Description { get; set; } = string.Empty; // תיאור הקריאה
    public string Status { get; set; } = "פתוח"; // ברירת מחדל: פתוח/בטיפול/טופל
    public DateTime CreatedDate { get; set; } = DateTime.Now; // תאריך יצירה
    public DateTime? UpdatedDate { get; set; } // תאריך עדכון אחרון

    // מפתח זר למשרד
    public int OfficeId { get; set; }
    public Office Office { get; set; } = null!;
}