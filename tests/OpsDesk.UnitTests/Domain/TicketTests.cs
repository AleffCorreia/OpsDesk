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

        [Fact]
        public void ChangeStatus_ShouldAllowValidTransition()
        {
            var ticket = new Ticket(
                "Test ticket",
                "Test desctipion",
                TicketPriority.Medium);

            ticket.ChangeStatus(TicketStatus.InProgress);

            Assert.Equal(TicketStatus.InProgress, ticket.Status);
        }

        [Fact]
        public void ChangeStatus_ShouldThrowException_WhenTransitionIsInvalidValid()
        {
            var ticket = new Ticket(
                "Test ticket",
                "Test description",
                TicketPriority.Medium
                );

            ticket.ChangeStatus(TicketStatus.InProgress);
            ticket.ChangeStatus(TicketStatus.Resolved);
            ticket.ChangeStatus(TicketStatus.Closed);

            var action = () => ticket.ChangeStatus(TicketStatus.Open);

            Assert.Throws<InvalidOperationException>(action);

        }

        [Fact]
        public void ChangeStatus_ShouldThrowException_WhenStatusIsInvalid()
        {
            var ticket = new Ticket(
                "Test ticket",
                "Test description",
                TicketPriority.Medium);

            var action = () => ticket.ChangeStatus((TicketStatus)99);

            Assert.Throws<ArgumentException>(action);
        }

        [Theory]
        [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
        [InlineData(TicketStatus.Open, TicketStatus.Cancelled)]
        [InlineData(TicketStatus.InProgress, TicketStatus.WaitingForUser)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Cancelled)]
        [InlineData(TicketStatus.WaitingForUser, TicketStatus.InProgress)]
        [InlineData(TicketStatus.WaitingForUser, TicketStatus.Cancelled)]
        [InlineData(TicketStatus.Resolved, TicketStatus.Closed)]
        [InlineData(TicketStatus.Resolved, TicketStatus.InProgress)]
        public void ChangeStatus_ShouldAllowValidTransitions(
             TicketStatus currentStatus,
             TicketStatus newStatus)
        {
            var ticket = new Ticket(
                "Test ticket",
                "Test description",
                TicketPriority.Medium);

            // Move the ticket to the required initial status.
            if (currentStatus != TicketStatus.Open)
            {
                ticket.ChangeStatus(TicketStatus.InProgress);

                if (currentStatus == TicketStatus.WaitingForUser)
                    ticket.ChangeStatus(TicketStatus.WaitingForUser);

                if (currentStatus == TicketStatus.Resolved)
                    ticket.ChangeStatus(TicketStatus.Resolved);
            }

            ticket.ChangeStatus(newStatus);

            Assert.Equal(newStatus, ticket.Status);
        }

        [Theory]
        [InlineData(TicketStatus.Open, TicketStatus.Resolved)]
        [InlineData(TicketStatus.Open, TicketStatus.Closed)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Open)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Closed)]
        [InlineData(TicketStatus.WaitingForUser, TicketStatus.Resolved)]
        [InlineData(TicketStatus.Resolved, TicketStatus.Cancelled)]
        [InlineData(TicketStatus.Closed, TicketStatus.Open)]
        [InlineData(TicketStatus.Closed, TicketStatus.InProgress)]
        [InlineData(TicketStatus.Cancelled, TicketStatus.Open)]
        [InlineData(TicketStatus.Cancelled, TicketStatus.InProgress)]
        public void ChangeStatus_ShouldRejectInvalidTransitions(
            TicketStatus currentStatus,
            TicketStatus newStatus)
        {
            var ticket = new Ticket(
               "Test ticket",
               "Test description",
               TicketPriority.Medium);

            if (currentStatus != TicketStatus.Open)
            {
                ticket.ChangeStatus(TicketStatus.InProgress);

                if (currentStatus == TicketStatus.WaitingForUser)
                    ticket.ChangeStatus(TicketStatus.WaitingForUser);

                if (currentStatus == TicketStatus.Resolved)
                    ticket.ChangeStatus(TicketStatus.Resolved);

                if (currentStatus == TicketStatus.Closed)
                {
                    ticket.ChangeStatus(TicketStatus.Resolved);
                    ticket.ChangeStatus(TicketStatus.Closed);
                }

                if (currentStatus == TicketStatus.Cancelled)
                    ticket.ChangeStatus(TicketStatus.Cancelled);
            }
            ;

            var action = () => ticket.ChangeStatus(newStatus);

            Assert.Throws<InvalidOperationException>(action);
            Assert.Equal(currentStatus, ticket.Status);

        }

        [Fact]
        public void ChangeTitle_ShouldUpdateTitleAndUpdatedAt()
        {
            // Arrange
            var ticket = new Ticket(
                "Old title",
                "Test description",
                TicketPriority.Medium);

            // Act
            ticket.SetTitle("New title");

            // Assert
            Assert.Equal("New title", ticket.Title);
            Assert.NotNull(ticket.UpdatedAt);
        }

        [Fact]
        public void SetDescription_ShouldUpdateDescriptionAndUpdatedAt()
        {
            // Arrange
            var ticket = new Ticket(
                "Test title",
                "Old description",
                TicketPriority.Medium);

            // Act
            ticket.SetDescription("New description");

            // Assert
            Assert.Equal("New description", ticket.Description);
            Assert.NotNull(ticket.UpdatedAt);
        }

        [Fact]
        public void ChangePriority_ShouldUpdatePriorityAndUpdatedAt()
        {
            // Arrange
            var ticket = new Ticket(
                "Test title",
                "Test description",
                TicketPriority.Low);

            // Act
            ticket.ChangePriority(TicketPriority.High);

            // Assert
            Assert.Equal(TicketPriority.High, ticket.Priority);
            Assert.NotNull(ticket.UpdatedAt);
        }
    }
}
