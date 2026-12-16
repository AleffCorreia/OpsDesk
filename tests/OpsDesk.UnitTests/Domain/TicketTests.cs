using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace OpsDesk.UnitTests.Domain
{
    public class TicketTests
    {
        [Fact]
        public void Create_ShouldInitializeTicketCurrently()
        {
            //Arrange
            var title = "Computer not wordking";
            var description = "The computer does not turn on.";

            //Arc
            var ticket = new Ticket(title, description, TicketPriority.High);

            //Assert
            Assert.Equal(title, ticket.Title);
            Assert.Equal(description, ticket.Description);
            Assert.Equal(TicketStatus.Open, ticket.Status);
            Assert.Equal(TicketPriority.High, ticket.Priority);
            Assert.Null(ticket.UpdatedAt);

        }

        [Fact]
        public void Create_ShouldThrowException_WhenTitleIsEmpty()
        {
            //Arc
            var action = () => new Ticket("", "Description", TicketPriority.Low);

            //Asset
            Assert.Throws<ArgumentException>(action);

        }

        [Fact]
        public void ChangeStatus_ShouldUpdateTicketStatus()
        {
            //Arrange

            var ticket = new Ticket("Test Title", "Test description", TicketPriority.Medium);

            //Arc
            ticket.ChangeStatus(TicketStatus.InProgress);

            //Asset
            Assert.Equal(TicketStatus.InProgress, ticket.Status);
            Assert.NotNull(ticket.UpdatedAt);
        }
    }
}
