using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Mvc.Models;

namespace HelpDesk.Mvc.Services
{
    public class TicketApiService : ITicketApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TicketApiService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public TicketApiService(HttpClient httpClient, ILogger<TicketApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };
            _jsonOptions.Converters.Add(new JsonStringEnumConverter());
        }

        public async Task<IEnumerable<TicketViewModel>> GetAllTicketsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/tickets");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var tickets = JsonSerializer.Deserialize<List<TicketViewModel>>(content, _jsonOptions);
                    return tickets ?? new List<TicketViewModel>();
                }

                _logger.LogWarning("Failed to fetch tickets. API Status: {StatusCode}", response.StatusCode);
                return Enumerable.Empty<TicketViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while getting all tickets from API: {Message}", ex.Message);
                return Enumerable.Empty<TicketViewModel>();
            }
        }

        public async Task<TicketViewModel?> GetTicketByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/tickets/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TicketViewModel>(content, _jsonOptions);
                }

                _logger.LogWarning("Failed to fetch ticket {Id}. API Status: {StatusCode}", id, response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while getting ticket {Id} from API.", id);
                return null;
            }
        }

        public async Task<IEnumerable<TicketViewModel>> GetTicketsByStatusAsync(string status)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/tickets/status/{Uri.EscapeDataString(status)}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var tickets = JsonSerializer.Deserialize<List<TicketViewModel>>(content, _jsonOptions);
                    return tickets ?? new List<TicketViewModel>();
                }

                _logger.LogWarning("Failed to fetch tickets by status '{Status}'. API Status: {StatusCode}", status, response.StatusCode);
                return Enumerable.Empty<TicketViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while getting tickets by status '{Status}' from API.", status);
                return Enumerable.Empty<TicketViewModel>();
            }
        }

        public async Task<TicketViewModel?> CreateTicketAsync(TicketCreateViewModel model)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/tickets", model, _jsonOptions);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TicketViewModel>(content, _jsonOptions);
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Failed to create ticket. API Status: {StatusCode}, Error: {Error}", response.StatusCode, errorContent);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while creating ticket.");
                return null;
            }
        }

        public async Task<bool> UpdateTicketAsync(int id, TicketEditViewModel model)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/tickets/{id}", model, _jsonOptions);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Failed to update ticket {Id}. API Status: {StatusCode}, Error: {Error}", id, response.StatusCode, errorContent);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while updating ticket {Id}.", id);
                return false;
            }
        }

        public async Task<bool> DeleteTicketAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/tickets/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                _logger.LogWarning("Failed to delete ticket {Id}. API Status: {StatusCode}", id, response.StatusCode);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while deleting ticket {Id}.", id);
                return false;
            }
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync(string? statusFilter = null, string? searchQuery = null)
        {
            var allTickets = (await GetAllTicketsAsync()).ToList();

            var totalCount = allTickets.Count;
            var openCount = allTickets.Count(t => t.Status == TicketStatus.Open);
            var closedCount = allTickets.Count(t => t.Status == TicketStatus.Closed);
            var inProgressCount = allTickets.Count(t => t.Status == TicketStatus.InProgress);
            var resolvedCount = allTickets.Count(t => t.Status == TicketStatus.Resolved);

            IEnumerable<TicketViewModel> filteredTickets = allTickets;

            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                if (Enum.TryParse<TicketStatus>(statusFilter, true, out var parsedStatus))
                {
                    filteredTickets = filteredTickets.Where(t => t.Status == parsedStatus);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var query = searchQuery.Trim().ToLower();
                filteredTickets = filteredTickets.Where(t =>
                    t.Title.ToLower().Contains(query) ||
                    t.Description.ToLower().Contains(query) ||
                    t.RaisedBy.ToLower().Contains(query)
                );
            }

            return new DashboardViewModel
            {
                TotalCount = totalCount,
                OpenCount = openCount,
                ClosedCount = closedCount,
                InProgressCount = inProgressCount,
                ResolvedCount = resolvedCount,
                Tickets = filteredTickets.ToList(),
                SelectedStatusFilter = statusFilter,
                SearchQuery = searchQuery
            };
        }
    }
}
