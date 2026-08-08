using HelpDesk.Api.Data;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HelpDesk.Tests.ApiTests
{
    public class TicketRepositoryTests
    {
        private HelpDeskDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new HelpDeskDbContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsTicketToDatabase()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new TicketRepository(context);
            var ticket = new Ticket
            {
                Title = "InMemory Test",
                Description = "Testing EF Core in memory",
                Priority = TicketPriority.Medium,
                Status = TicketStatus.Open,
                RaisedBy = "Test Runner"
            };

            // Act
            await repository.AddAsync(ticket);
            await repository.SaveChangesAsync();

            // Assert
            var savedTicket = await context.Tickets.FirstOrDefaultAsync(t => t.Title == "InMemory Test");
            Assert.NotNull(savedTicket);
            Assert.Equal("Testing EF Core in memory", savedTicket.Description);
        }

        [Fact]
        public async Task GetTicketsByStatusAsync_ReturnsOnlyMatchingStatus()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            context.Tickets.AddRange(
                new Ticket { Title = "Open Ticket 1", Description = "D", RaisedBy = "R", Status = TicketStatus.Open },
                new Ticket { Title = "Closed Ticket 1", Description = "D", RaisedBy = "R", Status = TicketStatus.Closed },
                new Ticket { Title = "Open Ticket 2", Description = "D", RaisedBy = "R", Status = TicketStatus.Open }
            );
            await context.SaveChangesAsync();

            var repository = new TicketRepository(context);

            // Act
            var openTickets = await repository.GetTicketsByStatusAsync(TicketStatus.Open);

            // Assert
            Assert.Equal(2, openTickets.Count());
            Assert.All(openTickets, t => Assert.Equal(TicketStatus.Open, t.Status));
        }

        [Fact]
        public async Task Delete_RemovesTicketFromDatabase()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var ticket = new Ticket { Title = "ToDelete", Description = "D", RaisedBy = "R", Status = TicketStatus.Open };
            context.Tickets.Add(ticket);
            await context.SaveChangesAsync();

            var repository = new TicketRepository(context);

            // Act
            repository.Delete(ticket);
            await repository.SaveChangesAsync();

            // Assert
            var count = await context.Tickets.CountAsync();
            Assert.Equal(0, count);
        }
    }
}
