
using Microsoft.EntityFrameworkCore;
using OpsDesk.Application.Features.Tickets.Interfaces;
using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;
using OpsDesk.Infrastructure.Data;

namespace OpsDesk.Infrastructure.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly AppDbContext _context;

        public TicketRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<Ticket?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Tickets
                    .FirstOrDefaultAsync(
                    ticket => ticket.Id == id,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<Ticket>> GetAllAsync(
            CancellationToken cancellationToken = default)
        { 
            return await _context.Tickets
                    .OrderByDescending(ticket => ticket.CreatedAt)
                    .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(
            Ticket ticket,
            CancellationToken cancellationToken = default)
        {
            await _context.AddAsync(ticket, cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }


    }
}
