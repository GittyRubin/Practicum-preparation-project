using Microsoft.AspNetCore.Mvc;
using BL.Services;
using BL.DTOs;

namespace UI.Controllers;

[ApiController]
[Route("api/[controller]")] // הכתובת תהיה api/offices
public class OfficesController(IOfficeService officeService) : ControllerBase
{
    // א. קריאת API לשליפת משרד ספציפי + קריאות השירות שלו
    [HttpGet("{id}/tickets")]
    public async Task<ActionResult<OfficeDetailsDto>> GetOfficeTickets(int id)
    {
        var result = await officeService.GetOfficeWithTicketsAsync(id);

        if (result == null)
            return NotFound(new { Message = $"Office with ID {id} not found" });

        return Ok(result);
    }

    // ב. קריאת API לשליפת רשימת משרדים + כמות קריאות בסטטוס "Open"
    [HttpGet("summary")]
    public async Task<ActionResult<List<OfficeSummaryDto>>> GetOfficesSummary()
    {
        var result = await officeService.GetOfficesSummaryAsync();
        return Ok(result);
    }

    // הוספת משרד שטח
    [HttpPost("field")]
    public async Task<ActionResult<int>> CreateFieldOffice(CreateFieldOfficeDto dto)
    {
        var id = await officeService.CreateFieldOfficeAsync(dto);
        return CreatedAtAction(nameof(GetOfficeTickets), new { id }, id);
    }

    // הוספת משרד הנהלה
    [HttpPost("management")]
    public async Task<ActionResult<int>> CreateManagementOffice(CreateManagementOfficeDto dto)
    {
        var id = await officeService.CreateManagementOfficeAsync(dto);
        return CreatedAtAction(nameof(GetOfficeTickets), new { id }, id);
    }

    // הוספת קריאת שירות
    [HttpPost("tickets")]
    public async Task<ActionResult<int>> CreateTicket(CreateTicketDto dto)
    {
        var id = await officeService.CreateTicketAsync(dto);
        return CreatedAtAction(nameof(GetOfficeTickets), new { id = dto.OfficeId }, id);
    }

    // עדכון סטטוס קריאה
    [HttpPatch("tickets/{id}/status")]
    public async Task<ActionResult> UpdateTicketStatus(int id, UpdateTicketStatusDto dto)
    {
        var success = await officeService.UpdateTicketStatusAsync(id, dto.Status);
        if (!success) return NotFound();
        return NoContent();
    }
}