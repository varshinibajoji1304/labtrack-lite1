using LabTrack.Api.Models;

namespace LabTrack.Api.Services;

public interface ITicketService
{
    Task<PagedResult<Ticket>> GetTicketsAsync(int page, int pageSize);
    Task<Ticket?> GetTicketByIdAsync(int id);
    Task<ServiceResult<Ticket>> CreateTicketAsync(Ticket ticket);
    Task<ServiceResult<Ticket>> UpdateTicketAsync(int id, Ticket ticket);
    Task<ServiceResult<bool>> DeleteTicketAsync(int id);
    Task<IEnumerable<Comment>> GetCommentsAsync(int ticketId);
    Task<ServiceResult<Comment>> AddCommentAsync(int ticketId, Comment comment);
}
