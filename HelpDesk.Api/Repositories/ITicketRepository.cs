using HelpDesk.Api.Models;

namespace HelpDesk.Api.Repositories
{
    public interface ITicketRepository : IRepository<Ticket>
    {
        Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(TicketStatus status);
    }
}
