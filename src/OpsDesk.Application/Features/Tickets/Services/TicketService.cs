
using OpsDesk.Application.Features.Tickets.DTOs;
using OpsDesk.Application.Features.Tickets.Interfaces;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Application.Features.Tickets.Services
{
    public class TicketService
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<TicketResponse> CreateAsync(
            CreateTicketRequest request,
            CancellationToken cancellationToken = default)
        {
            var ticket = new Ticket(
                request.Title,
                request.Description,
                request.Priority
            );

            await _ticketRepository.AddAsync(ticket, cancellationToken);
            await _ticketRepository.SaveChangesAsync(cancellationToken);
            return MapToResponse(ticket);
        }
        public async Task<IReadOnlyList<TicketResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
        {
            var tickets = await _ticketRepository.GetAllAsync(cancellationToken);

            return tickets.Select(MapToResponse).ToList();
        }

        public async Task<TicketResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken);

            if (ticket is null)
                return null;

            return MapToResponse(ticket);
        }

        public async Task<TicketResponse?> UpdateAsync(
            Guid id,
            UpdateTicketRequest request,
            CancellationToken cancellationToken = default)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken);

            if (ticket is null)
                return null;

            ticket.SetTitle(request.Title);
            ticket.SetDescription(request.Description);
            ticket.ChangePriority(request.Priority);

            await _ticketRepository.SaveChangesAsync(cancellationToken);

            return MapToResponse(ticket);

        }

        public async Task<TicketResponse?> ChangeStatusAsync(
            Guid id,
            ChangeTicketStatusRequest request,
            CancellationToken cancellationToken = default
        )
        {
            var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken);

            if (ticket is null)
                return null;

            ticket.ChangeStatus(request.Status);

            await _ticketRepository.SaveChangesAsync(cancellationToken);

            return MapToResponse(ticket);

        }

        private static TicketResponse MapToResponse(Ticket ticket)
        {
    
            return new TicketResponse
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt
            };
        }
    }
}
