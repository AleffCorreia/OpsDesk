using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpsDesk.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpsDesk.Infrastructure.Data.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Tickets");

            builder.HasKey(ticket => ticket.Id);

            builder.Property(ticket => ticket.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(ticket => ticket.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(ticket => ticket.Priority)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(ticket => ticket.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(ticket => ticket.CreatedAt)
                .IsRequired();

            builder.Property(ticket => ticket.UpdatedAt)
                .IsRequired(false);
        }
    }
}
