using System.Net;
using System.Text.Json;
using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Xunit;

namespace HelpDesk.Tests.MvcTests
{
    public class TicketApiServiceTests
    {
        private readonly Mock<HttpMessageHandler> _handlerMock;
        private readonly HttpClient _httpClient;
        private readonly Mock<ILogger<TicketApiService>> _loggerMock;
        private readonly TicketApiService _service;

        public TicketApiServiceTests()
        {
            _handlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_handlerMock.Object)
            {
                BaseAddress = new Uri("http://localhost:5000/")
            };
            _loggerMock = new Mock<ILogger<TicketApiService>>();
            _service = new TicketApiService(_httpClient, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllTicketsAsync_ReturnsTickets_WhenApiReturns200OK()
        {
            // Arrange
            var sampleTickets = new List<TicketViewModel>
            {
                new TicketViewModel { Id = 1, Title = "Test Ticket", Priority = TicketPriority.High, Status = TicketStatus.Open }
            };

            var jsonResponse = JsonSerializer.Serialize(sampleTickets);

            _handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(jsonResponse)
                });

            // Act
            var result = await _service.GetAllTicketsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Test Ticket", result.First().Title);
        }

        [Fact]
        public async Task GetTicketByIdAsync_ReturnsTicket_WhenFound()
        {
            // Arrange
            var ticket = new TicketViewModel { Id = 5, Title = "Found Ticket", Description = "Desc" };
            var jsonResponse = JsonSerializer.Serialize(ticket);

            _handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().Contains("api/tickets/5")),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(jsonResponse)
                });

            // Act
            var result = await _service.GetTicketByIdAsync(5);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result!.Id);
        }

        [Fact]
        public async Task CreateTicketAsync_ReturnsCreatedTicket_WhenSuccessful()
        {
            // Arrange
            var model = new TicketCreateViewModel { Title = "New", Description = "Desc", RaisedBy = "User" };
            var responseVm = new TicketViewModel { Id = 10, Title = "New", Description = "Desc", RaisedBy = "User" };
            var jsonResponse = JsonSerializer.Serialize(responseVm);

            _handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Created,
                    Content = new StringContent(jsonResponse)
                });

            // Act
            var result = await _service.CreateTicketAsync(model);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result!.Id);
        }

        [Fact]
        public async Task DeleteTicketAsync_ReturnsTrue_WhenApiReturns204NoContent()
        {
            // Arrange
            _handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Delete),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NoContent
                });

            // Act
            var result = await _service.DeleteTicketAsync(1);

            // Assert
            Assert.True(result);
        }
    }
}
