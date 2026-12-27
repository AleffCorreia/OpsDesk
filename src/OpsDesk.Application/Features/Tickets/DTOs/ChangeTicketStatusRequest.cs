using OpsDesk.Domain.Enums;

namespace OpsDesk.Application.Features.Tickets.DTOs
{
    public class ChangeTicketStatusRequest
    {
        public TicketStatus Status { get; set; }
        
    }
}
