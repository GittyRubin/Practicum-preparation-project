using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BL.DTOs;

public class TicketDto
{
    public int Id { get; set; }
    public string RequestType { get; set; } = string.Empty; // מחשוב/תחזוקה/ציוד
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // פתוח/בטיפול/טופל
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int OfficeId { get; set; }
}