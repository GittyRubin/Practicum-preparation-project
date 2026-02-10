using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities;

public class FieldOffice : Office
{
    public bool HasPublicReception { get; set; } // האם יש קבלת קהל
    public string? ReceptionAddress { get; set; } // כתובת קבלת קהל
}