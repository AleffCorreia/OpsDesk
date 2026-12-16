using System;
using System.Collections.Generic;
using System.Text;

namespace OpsDesk.Domain.Enums
{
    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        WaitingForUser = 3,
        Resolved = 4,
        Closed = 5,
        Cancelled = 6
    }
}
