using OpsDesk.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpsDesk.Application.Features.Tickets.DTOs
{
    public class UpdateTicketRequest
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }
    }
}
