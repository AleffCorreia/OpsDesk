using Microsoft.AspNetCore.Mvc;
using OpsDesk.Application.Features.Tickets.DTOs;
using OpsDesk.Application.Features.Tickets.Services;

namespace OpsDesk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly TicketService _ticketService;

        public TicketsController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpPost]
        public async Task<ActionResult<TicketResponse>> Create(
            CreateTicketRequest request,
            CancellationToken cancellation = default)
        {
            var ticket = await _ticketService.CreateAsync(
                request,
                cancellation);

            return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ticket
            );

        }
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<TicketResponse>> Update(
           Guid id,
           UpdateTicketRequest request,
           CancellationToken cancellationToken = default)
        {
            var ticket = await _ticketService.UpdateAsync(id, request, cancellationToken);

            if (ticket is null)
                return NotFound();

            return Ok(ticket);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TicketResponse>> GetById(
           Guid id,
           CancellationToken cancellationToken = default)
        {
            var ticket = await _ticketService.GetByIdAsync(
                id,
                cancellationToken);

            if (ticket is null)
                return NotFound();

            return Ok(ticket);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TicketResponse>>> GetAll(
            CancellationToken cancellationToken = default)
        {
            var tickets = await _ticketService.GetAllAsync();

            return Ok(tickets);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<TicketResponse>> ChangeStatus(
            Guid id,
            ChangeTicketStatusRequest request,
            CancellationToken cancellationToken)
        {
            var ticket = await _ticketService.ChangeStatusAsync(id, request, cancellationToken);

            if (ticket is null)
                return NotFound();

            return Ok(ticket);
        }
    }
}
