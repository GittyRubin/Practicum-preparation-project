using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.DTOs;

public class OfficeDetailsDto
{
    public int Id { get; set; }
    public string OfficeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string OfficeType { get; set; } = string.Empty; // "שטח" או "הנהלה"
    
    // שדות ספציפיים למשרד שטח
    public bool? HasPublicReception { get; set; }
    public string? ReceptionAddress { get; set; }
    
    // שדות ספציפיים למשרד הנהלה
    public string? ProfessionalManager { get; set; }

    public List<TicketDto> Tickets { get; set; } = new();
}