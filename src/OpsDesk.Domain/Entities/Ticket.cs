using OpsDesk.Domain.Common;
using OpsDesk.Domain.Enums;


namespace OpsDesk.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        public TicketStatus Status { get; private set; }
        public TicketPriority Priority { get; private set; }

        private Ticket()
        {

        }

        public Ticket(string title, string description, TicketPriority priority) 
        {

            ValidateTitle(title);
            ValidateDescription(description);
            ValidatePriority(priority);


            Title = title.Trim();
            Description = description.Trim();
            Priority = priority;
            Status = TicketStatus.Open;
        }

        public void SetTitle(string title) 
        {
            ValidateTitle(title);

            Title = title.Trim();
            MarkAsUpdated();
        }

        public void SetDescription(string description)
        {
            ValidateDescription(description);

            Description = description.Trim();
            MarkAsUpdated();
        }

        public void ChangePriority(TicketPriority priority)
        {
            ValidatePriority(priority);

            Priority = priority;
            MarkAsUpdated();
        }

        public void ChangeStatus(TicketStatus status)
        {
            if (!Enum.IsDefined(status))
                throw new ArgumentException("Invalid ticket status.");

            var isValidTransition = Status switch
            {
                TicketStatus.Open =>
                    status is TicketStatus.InProgress or TicketStatus.Cancelled,

                TicketStatus.InProgress =>
                    status is TicketStatus.WaitingForUser
                        or TicketStatus.Resolved
                        or TicketStatus.Cancelled,

                TicketStatus.WaitingForUser =>
                    status is TicketStatus.InProgress or TicketStatus.Cancelled,

                TicketStatus.Resolved =>
                    status is TicketStatus.Closed or TicketStatus.InProgress,

                TicketStatus.Closed => false,

                TicketStatus.Cancelled => false,

                _ => false
            };

            if (!isValidTransition)
                throw new InvalidOperationException($"Cannot change ticket status from {Status} to {status}.");

            Status = status;
            MarkAsUpdated();

        }

        private static void ValidateTitle(string title)
        {

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Ticket title is required.");
            if (title.Length > 150)
                throw new ArgumentException("Ticket title cannot exceed 150 characters.");

        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Ticket description is required.");

            if (description.Length > 2000)
                throw new ArgumentException("Ticket description cannot exceed 2000 characters.");
        }

        private static void ValidatePriority(TicketPriority priority)
        {
            if (!Enum.IsDefined(priority))
                throw new ArgumentException("Invalid ticket priority.");
        }


    }
}
