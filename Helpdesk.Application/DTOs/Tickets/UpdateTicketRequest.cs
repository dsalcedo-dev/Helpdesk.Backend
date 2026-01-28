namespace Helpdesk.Application.DTOs.Tickets;

public class UpdateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Enums se mandan como int desde API
    public int Priority { get; set; }
    public int Status { get; set; }
}

