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


            Title = title;
            Description = description;
            Priority = priority;
            Status = TicketStatus.Open;
        }

        public void SetTitle(string title) 
        {
            ValidateTitle(title);

            title = title.Trim();
            MarkAsUpdated();
        }

        public void SetDescription(string description)
        {
            ValidateDescription(description);

            Description = description.Trim();
            MarkAsUpdated();
        }

        public void ChangePriotiry(TicketPriority priority)
        {
            ValidatePriority(priority);

            Priority = priority;
            MarkAsUpdated();
        }

        public void ChangeStatus(TicketStatus status)
        {
            if (!Enum.IsDefined(status))
                throw new ArgumentException("Invalid ticket status.");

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
                throw new ArgumentException("Ticket description cannot exeed 2000 characters.");
        }

        private static void ValidatePriority(TicketPriority priority)
        {
            if (!Enum.IsDefined(priority))
                throw new ArgumentException("Invalid ticket priority.");
        }


    }
}
