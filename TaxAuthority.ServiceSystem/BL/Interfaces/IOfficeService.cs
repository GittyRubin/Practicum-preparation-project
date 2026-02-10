using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BL.Services;

using BL.DTOs;

public interface IOfficeService
{
    Task<OfficeDetailsDto?> GetOfficeWithTicketsAsync(int officeId);
    Task<List<OfficeSummaryDto>> GetOfficesSummaryAsync();
    Task<int> CreateFieldOfficeAsync(CreateFieldOfficeDto dto);
    Task<int> CreateManagementOfficeAsync(CreateManagementOfficeDto dto);
    Task<int> CreateTicketAsync(CreateTicketDto dto);
    Task<bool> UpdateTicketStatusAsync(int ticketId, string status);
}