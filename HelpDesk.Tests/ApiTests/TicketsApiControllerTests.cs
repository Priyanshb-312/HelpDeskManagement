using HelpDesk.Api.Controllers;
using HelpDesk.Api.DTOs;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.ApiTests
{
    public class TicketsApiControllerTests
    {
        private readonly Mock<ITicketRepository> _mockRepo;
        private readonly Mock<ILogger<TicketsController>> _mockLogger;
        private readonly TicketsController _controller;

        public TicketsApiControllerTests()
        {
            _mockRepo = new Mock<ITicketRepository>();
            _mockLogger = new Mock<ILogger<TicketsController>>();
            _controller = new TicketsController(_mockRepo.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkResultWithListOfTickets()
        {
            // Arrange
            var sampleTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Test 1", Description = "Desc 1", Priority = TicketPriority.Low, Status = TicketStatus.Open, RaisedBy = "User 1" },
                new Ticket { Id = 2, Title = "Test 2", Description = "Desc 2", Priority = TicketPriority.High, Status = TicketStatus.Closed, RaisedBy = "User 2" }
            };
            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(sampleTickets);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<TicketResponseDto>>(okResult.Value);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkResultWithTicket()
        {
            // Arrange
            var ticket = new Ticket { Id = 1, Title = "Test 1", Description = "Desc 1", Priority = TicketPriority.Medium, Status = TicketStatus.Open, RaisedBy = "User 1" };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(ticket);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<TicketResponseDto>(okResult.Value);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Test 1", dto.Title);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Ticket?)null);

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetByStatus_ValidStatus_ReturnsMatchingTickets()
        {
            // Arrange
            var openTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Open 1", Status = TicketStatus.Open, Description = "D1", RaisedBy = "R1" }
            };
            _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync(TicketStatus.Open)).ReturnsAsync(openTickets);

            // Act
            var result = await _controller.GetByStatus("Open");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<TicketResponseDto>>(okResult.Value);
            Assert.Single(dtos);
        }

        [Fact]
        public async Task GetByStatus_InvalidStatus_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetByStatus("InvalidStatusValue");

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ValidModel_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new TicketCreateDto
            {
                Title = "New Bug",
                Description = "Bug desc",
                Priority = TicketPriority.High,
                Status = TicketStatus.Open,
                RaisedBy = "Tester"
            };

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Ticket>()))
                .Callback<Ticket>(t => t.Id = 10)
                .Returns(Task.CompletedTask);
            _mockRepo.Setup(repo => repo.SaveChangesAsync()).ReturnsAsync(true);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdAtResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var responseDto = Assert.IsType<TicketResponseDto>(createdAtResult.Value);
            Assert.Equal(10, responseDto.Id);
            Assert.Equal("New Bug", responseDto.Title);
        }

        [Fact]
        public async Task Update_ExistingTicket_ReturnsOkResult()
        {
            // Arrange
            var existingTicket = new Ticket { Id = 5, Title = "Old Title", Description = "Old Desc", RaisedBy = "User" };
            var updateDto = new TicketUpdateDto
            {
                Title = "Updated Title",
                Description = "Updated Desc",
                Priority = TicketPriority.Critical,
                Status = TicketStatus.InProgress,
                RaisedBy = "User"
            };

            _mockRepo.Setup(repo => repo.GetByIdAsync(5)).ReturnsAsync(existingTicket);
            _mockRepo.Setup(repo => repo.SaveChangesAsync()).ReturnsAsync(true);

            // Act
            var result = await _controller.Update(5, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<TicketResponseDto>(okResult.Value);
            Assert.Equal("Updated Title", dto.Title);
            Assert.Equal(TicketStatus.InProgress, dto.Status);
        }

        [Fact]
        public async Task Delete_ExistingTicket_ReturnsNoContent()
        {
            // Arrange
            var existingTicket = new Ticket { Id = 3, Title = "To Delete", Description = "Desc", RaisedBy = "User" };
            _mockRepo.Setup(repo => repo.GetByIdAsync(3)).ReturnsAsync(existingTicket);
            _mockRepo.Setup(repo => repo.SaveChangesAsync()).ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(3);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockRepo.Verify(repo => repo.Delete(existingTicket), Times.Once);
        }
    }
}
