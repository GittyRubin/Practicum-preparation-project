using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities;

public abstract class Office // public כדי ששכבת ה-BL תכיר אותו
{
    public int Id { get; set; }
    public string OfficeCode { get; set; } = string.Empty; // קוד משרד ייחודי
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; } // טלפון (שדה משותף)

    // קשר 1 לרבים: משרד אחד מכיל הרבה קריאות
    public ICollection<ServiceTicket> Tickets { get; set; } = new List<ServiceTicket>();
}