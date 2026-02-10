using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.DTOs
{
    public class OfficeSummaryDto
    {
        public int OfficeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int OpenTicketsCount { get; set; }
    }
}
