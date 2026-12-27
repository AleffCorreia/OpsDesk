using OpsDesk.Domain.Entities;


namespace OpsDesk.Application.Features.Tickets.Interfaces
{
    public interface ITicketRepository
    {
        Task<Ticket?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Ticket>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Ticket ticket, 
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

    }
}
