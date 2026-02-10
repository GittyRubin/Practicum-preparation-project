namespace BL.DTOs;

public class CreateFieldOfficeDto
{
    public string OfficeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool HasPublicReception { get; set; }
    public string? ReceptionAddress { get; set; }
}

public class CreateManagementOfficeDto
{
    public string OfficeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? ProfessionalManager { get; set; }
}

public class CreateTicketDto
{
    public int OfficeId { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class UpdateTicketStatusDto
{
    public string Status { get; set; } = string.Empty; // פתוח/בטיפול/טופל
}
