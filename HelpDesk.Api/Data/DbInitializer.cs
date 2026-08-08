using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace HelpDesk.Api.Data
{
    public static class DbInitializer
    {
        public static void Initialize(HelpDeskDbContext context)
        {
            try
            {
                var databaseCreator = context.Database.GetService<IRelationalDatabaseCreator>();
                if (databaseCreator != null)
                {
                    try
                    {
                        databaseCreator.CreateTables();
                    }
                    catch
                    {
                        // Tables already exist or partially created
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization note: {ex.Message}");
            }

            try
            {
                if (context.Tickets.Any())
                {
                    return; // Database has been seeded
                }
            }
            catch
            {
                // Fallback if table creation requires retry
                try
                {
                    context.Database.EnsureCreated();
                }
                catch { }

                if (!context.Tickets.Any())
                {
                    // Continue to seed
                }
                else
                {
                    return;
                }
            }

            var sampleTickets = new Ticket[]
            {
                new Ticket
                {
                    Title = "VPN Connection Issue",
                    Description = "Unable to connect to company VPN from home network.",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.Open,
                    RaisedBy = "John Doe",
                    CreatedDate = DateTime.UtcNow.AddHours(-10)
                },
                new Ticket
                {
                    Title = "Email Client Crashing",
                    Description = "Outlook crashes whenever opening attachments larger than 5MB.",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.InProgress,
                    RaisedBy = "Sarah Smith",
                    CreatedDate = DateTime.UtcNow.AddDays(-1)
                },
                new Ticket
                {
                    Title = "Printer Jam in West Wing",
                    Description = "Paper jam error code 402 on HP LaserJet Pro.",
                    Priority = TicketPriority.Low,
                    Status = TicketStatus.Resolved,
                    RaisedBy = "Michael Johnson",
                    CreatedDate = DateTime.UtcNow.AddDays(-2)
                },
                new Ticket
                {
                    Title = "Database Server High CPU",
                    Description = "DB-SERVER-01 running at 99% CPU utilization causing app latency.",
                    Priority = TicketPriority.Critical,
                    Status = TicketStatus.Open,
                    RaisedBy = "DevOps Team",
                    CreatedDate = DateTime.UtcNow.AddHours(-3)
                },
                new Ticket
                {
                    Title = "New Employee Onboarding Kit",
                    Description = "Request laptop, monitor, and software licenses for new hire starting Monday.",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.Closed,
                    RaisedBy = "HR Dept",
                    CreatedDate = DateTime.UtcNow.AddDays(-5)
                }
            };

            context.Tickets.AddRange(sampleTickets);
            context.SaveChanges();
        }
    }
}
