using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BL.Services;

using DAL.Data;
using DAL.Entities;
using BL.DTOs;
using Microsoft.EntityFrameworkCore;

public class OfficeService(TaxDbContext context) : IOfficeService
{
    // א. שליפת משרד ספציפי + קריאות שירות
    public async Task<OfficeDetailsDto?> GetOfficeWithTicketsAsync(int officeId)
    {
        return await context.Offices
            .Where(o => o.Id == officeId)
            .Select(o => new OfficeDetailsDto
            {
                Id = o.Id,
                OfficeCode = o.OfficeCode,
                Name = o.Name,
                Phone = o.Phone,
                OfficeType = o is FieldOffice ? "משרד שטח" : "משרד הנהלה",
                // שדות ספציפיים למשרד שטח
                HasPublicReception = o is FieldOffice ? ((FieldOffice)o).HasPublicReception : null,
                ReceptionAddress = o is FieldOffice ? ((FieldOffice)o).ReceptionAddress : null,
                // שדות ספציפיים למשרד הנהלה
                ProfessionalManager = o is ManagementOffice ? ((ManagementOffice)o).ProfessionalManager : null,
                Tickets = o.Tickets.Select(t => new TicketDto
                {
                    Id = t.Id,
                    RequestType = t.RequestType,
                    Description = t.Description,
                    Status = t.Status,
                    CreatedDate = t.CreatedDate,
                    UpdatedDate = t.UpdatedDate,
                    OfficeId = t.OfficeId
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    // ב. רשימת משרדים + כמות קריאות בסטטוס "פתוח"
    public async Task<List<OfficeSummaryDto>> GetOfficesSummaryAsync()
    {
        return await context.Offices
            .Select(o => new OfficeSummaryDto
            {
                OfficeId = o.Id,
                Name = o.Name,
                OpenTicketsCount = o.Tickets.Count(t => t.Status == "פתוח")
            })
            .ToListAsync();
    }

    public async Task<int> CreateFieldOfficeAsync(CreateFieldOfficeDto dto)
    {
        var office = new FieldOffice
        {
            OfficeCode = dto.OfficeCode,
            Name = dto.Name,
            Phone = dto.Phone,
            HasPublicReception = dto.HasPublicReception,
            ReceptionAddress = dto.ReceptionAddress
        };
        context.Offices.Add(office);
        await context.SaveChangesAsync();
        return office.Id;
    }

    public async Task<int> CreateManagementOfficeAsync(CreateManagementOfficeDto dto)
    {
        var office = new ManagementOffice
        {
            OfficeCode = dto.OfficeCode,
            Name = dto.Name,
            Phone = dto.Phone,
            ProfessionalManager = dto.ProfessionalManager
        };
        context.Offices.Add(office);
        await context.SaveChangesAsync();
        return office.Id;
    }

    public async Task<int> CreateTicketAsync(CreateTicketDto dto)
    {
        var ticket = new ServiceTicket
        {
            OfficeId = dto.OfficeId,
            RequestType = dto.RequestType,
            Description = dto.Description,
            Status = "פתוח",
            CreatedDate = DateTime.Now
        };
        context.ServiceTickets.Add(ticket);
        await context.SaveChangesAsync();
        return ticket.Id;
    }

    public async Task<bool> UpdateTicketStatusAsync(int ticketId, string status)
    {
        var ticket = await context.ServiceTickets.FindAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = status;
        ticket.UpdatedDate = DateTime.Now;
        await context.SaveChangesAsync();
        return true;
    }
}