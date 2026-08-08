using HelpDesk.Mvc.Models;

namespace HelpDesk.Mvc.Services
{
    public interface ITicketApiService
    {
        Task<IEnumerable<TicketViewModel>> GetAllTicketsAsync();
        Task<TicketViewModel?> GetTicketByIdAsync(int id);
        Task<IEnumerable<TicketViewModel>> GetTicketsByStatusAsync(string status);
        Task<TicketViewModel?> CreateTicketAsync(TicketCreateViewModel model);
        Task<bool> UpdateTicketAsync(int id, TicketEditViewModel model);
        Task<bool> DeleteTicketAsync(int id);
        Task<DashboardViewModel> GetDashboardDataAsync(string? statusFilter = null, string? searchQuery = null);
    }
}
