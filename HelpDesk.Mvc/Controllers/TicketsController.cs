using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ITicketApiService _apiService;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(ITicketApiService apiService, ILogger<TicketsController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        // GET: /Tickets or /Tickets/Index?status=Open&search=VPN
        public async Task<IActionResult> Index(string? status, string? search)
        {
            var dashboardVm = await _apiService.GetDashboardDataAsync(status, search);
            return View(dashboardVm);
        }

        // GET: /Tickets/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _apiService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket with ID #{id} was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(ticket);
        }

        // GET: /Tickets/Create
        public IActionResult Create()
        {
            var model = new TicketCreateViewModel
            {
                Priority = TicketPriority.Medium,
                Status = TicketStatus.Open
            };
            return View(model);
        }

        // POST: /Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var createdTicket = await _apiService.CreateTicketAsync(model);
            if (createdTicket != null)
            {
                TempData["SuccessMessage"] = $"Ticket '{createdTicket.Title}' was created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Unable to create ticket via API service. Please try again.");
            return View(model);
        }

        // GET: /Tickets/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _apiService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket with ID #{id} was not found.";
                return RedirectToAction(nameof(Index));
            }

            var editVm = new TicketEditViewModel
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = ticket.Status,
                RaisedBy = ticket.RaisedBy
            };

            return View(editVm);
        }

        // POST: /Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TicketEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _apiService.UpdateTicketAsync(id, model);
            if (success)
            {
                TempData["SuccessMessage"] = $"Ticket #{id} was updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Unable to update ticket via API service. Please try again.");
            return View(model);
        }

        // GET: /Tickets/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _apiService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket with ID #{id} was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(ticket);
        }

        // POST: /Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _apiService.DeleteTicketAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"Ticket #{id} was deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to delete ticket #{id} via API service.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
