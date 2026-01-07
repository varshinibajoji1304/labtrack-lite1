using Microsoft.EntityFrameworkCore;
using LabTrack.Api.Data;
using LabTrack.Api.Models;

namespace LabTrack.Api.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Ticket>> GetTicketsAsync(int page, int pageSize)
    {
        var query = _context.Tickets.Include(t => t.CreatedByUser).AsQueryable();
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Ticket>(items, totalCount, page, pageSize);
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await _context.Tickets
            .Include(t => t.CreatedByUser)
            .Include(t => t.Comments)
                .ThenInclude(c => c.CreatedByUser)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<ServiceResult<Ticket>> CreateTicketAsync(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return new ServiceResult<Ticket>(true, "Ticket created successfully", ticket);
    }

    public async Task<ServiceResult<Ticket>> UpdateTicketAsync(int id, Ticket ticket)
    {
        var existingTicket = await _context.Tickets.FindAsync(id);
        if (existingTicket == null)
        {
            return new ServiceResult<Ticket>(false, "Ticket not found");
        }

        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Status = ticket.Status;
        existingTicket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return new ServiceResult<Ticket>(true, "Ticket updated successfully", existingTicket);
    }

    public async Task<ServiceResult<bool>> DeleteTicketAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
        {
            return new ServiceResult<bool>(false, "Ticket not found");
        }

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return new ServiceResult<bool>(true, "Ticket deleted successfully", true);
    }

    public async Task<IEnumerable<Comment>> GetCommentsAsync(int ticketId)
    {
        return await _context.Comments
            .Where(c => c.TicketId == ticketId)
            .Include(c => c.CreatedByUser)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<ServiceResult<Comment>> AddCommentAsync(int ticketId, Comment comment)
    {
        var ticket = await _context.Tickets.FindAsync(ticketId);
        if (ticket == null)
        {
            return new ServiceResult<Comment>(false, "Ticket not found");
        }

        comment.TicketId = ticketId;
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return new ServiceResult<Comment>(true, "Comment added successfully", comment);
    }
}
