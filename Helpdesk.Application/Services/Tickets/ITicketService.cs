using Helpdesk.Application.DTOs.Tickets;

namespace Helpdesk.Application.Services.Tickets;

public interface ITicketService
{
    Task<IEnumerable<TicketResponse>> GetAllAsync();
    Task<TicketResponse> GetByIdAsync(int id);
    Task<TicketResponse> CreateAsync(CreateTicketRequest request);
    Task<TicketResponse> UpdateAsync(int id, UpdateTicketRequest request);
    Task<bool> DeleteAsync(int id);
}
