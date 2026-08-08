using HelpDesk.Mvc.Controllers;
using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.MvcTests
{
    public class TicketsMvcControllerTests
    {
        private readonly Mock<ITicketApiService> _mockApiService;
        private readonly Mock<ILogger<TicketsController>> _mockLogger;
        private readonly TicketsController _controller;

        public TicketsMvcControllerTests()
        {
            _mockApiService = new Mock<ITicketApiService>();
            _mockLogger = new Mock<ILogger<TicketsController>>();
            _controller = new TicketsController(_mockApiService.Object, _mockLogger.Object)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
            };
        }

        [Fact]
        public async Task Index_ReturnsViewResultWithDashboardViewModel()
        {
            // Arrange
            var dashboardVm = new DashboardViewModel
            {
                TotalCount = 5,
                OpenCount = 2,
                ClosedCount = 3,
                Tickets = new List<TicketViewModel>()
            };

            _mockApiService.Setup(s => s.GetDashboardDataAsync(It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(dashboardVm);

            // Act
            var result = await _controller.Index(null, null);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<DashboardViewModel>(viewResult.Model);
            Assert.Equal(5, model.TotalCount);
        }

        [Fact]
        public async Task Details_ExistingId_ReturnsViewResultWithTicket()
        {
            // Arrange
            var ticket = new TicketViewModel { Id = 1, Title = "Sample Ticket" };
            _mockApiService.Setup(s => s.GetTicketByIdAsync(1)).ReturnsAsync(ticket);

            // Act
            var result = await _controller.Details(1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<TicketViewModel>(viewResult.Model);
            Assert.Equal(1, model.Id);
        }

        [Fact]
        public async Task Details_InvalidId_RedirectsToIndexWithError()
        {
            // Arrange
            _mockApiService.Setup(s => s.GetTicketByIdAsync(99)).ReturnsAsync((TicketViewModel?)null);

            // Act
            var result = await _controller.Details(99);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.NotNull(_controller.TempData["ErrorMessage"]);
        }

        [Fact]
        public async Task Create_PostValidModel_RedirectsToIndexWithSuccessMessage()
        {
            // Arrange
            var model = new TicketCreateViewModel { Title = "New Issue", Description = "Desc", RaisedBy = "Alice" };
            var createdTicket = new TicketViewModel { Id = 10, Title = "New Issue" };
            _mockApiService.Setup(s => s.CreateTicketAsync(model)).ReturnsAsync(createdTicket);

            // Act
            var result = await _controller.Create(model);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.NotNull(_controller.TempData["SuccessMessage"]);
        }

        [Fact]
        public async Task DeleteConfirmed_Post_RedirectsToIndex()
        {
            // Arrange
            _mockApiService.Setup(s => s.DeleteTicketAsync(3)).ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteConfirmed(3);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.NotNull(_controller.TempData["SuccessMessage"]);
        }
    }
}
