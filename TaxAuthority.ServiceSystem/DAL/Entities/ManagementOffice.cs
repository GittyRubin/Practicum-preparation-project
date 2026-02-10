using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities;

public class ManagementOffice : Office
{
    public string? ProfessionalManager { get; set; } // מנהל מקצועי
    // הערה: Phone ורש מ-Office (טלפון שדה משותף)
}