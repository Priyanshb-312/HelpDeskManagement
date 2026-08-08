using HelpDesk.Api.DTOs;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(ITicketRepository ticketRepository, ILogger<TicketsController> logger)
        {
            _ticketRepository = ticketRepository;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all tickets.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TicketResponseDto>))]
        public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetAll()
        {
            var tickets = await _ticketRepository.GetAllAsync();
            var dtos = tickets.Select(MapToResponseDto);
            return Ok(dtos);
        }

        /// <summary>
        /// Retrieves a ticket by its ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TicketResponseDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TicketResponseDto>> GetById(int id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket with ID {id} not found." });
            }

            return Ok(MapToResponseDto(ticket));
        }

        /// <summary>
        /// Filter tickets by status (e.g. Open, InProgress, Resolved, Closed or 1, 2, 3, 4).
        /// </summary>
        [HttpGet("status/{statusStr}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TicketResponseDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetByStatus(string statusStr)
        {
            if (!Enum.TryParse<TicketStatus>(statusStr, true, out var status))
            {
                if (int.TryParse(statusStr, out int statusInt) && Enum.IsDefined(typeof(TicketStatus), statusInt))
                {
                    status = (TicketStatus)statusInt;
                }
                else
                {
                    return BadRequest(new { message = $"Invalid status '{statusStr}'. Valid values are: Open, InProgress, Resolved, Closed." });
                }
            }

            var tickets = await _ticketRepository.GetTicketsByStatusAsync(status);
            var dtos = tickets.Select(MapToResponseDto);
            return Ok(dtos);
        }

        /// <summary>
        /// Creates a new ticket.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TicketResponseDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TicketResponseDto>> Create([FromBody] TicketCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ticket = new Ticket
            {
                Title = createDto.Title,
                Description = createDto.Description,
                Priority = createDto.Priority,
                Status = createDto.Status,
                RaisedBy = createDto.RaisedBy,
                CreatedDate = DateTime.UtcNow
            };

            await _ticketRepository.AddAsync(ticket);
            await _ticketRepository.SaveChangesAsync();

            var responseDto = MapToResponseDto(ticket);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, responseDto);
        }

        /// <summary>
        /// Updates an existing ticket.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TicketResponseDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TicketResponseDto>> Update(int id, [FromBody] TicketUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket with ID {id} not found." });
            }

            ticket.Title = updateDto.Title;
            ticket.Description = updateDto.Description;
            ticket.Priority = updateDto.Priority;
            ticket.Status = updateDto.Status;
            ticket.RaisedBy = updateDto.RaisedBy;

            _ticketRepository.Update(ticket);
            await _ticketRepository.SaveChangesAsync();

            return Ok(MapToResponseDto(ticket));
        }

        /// <summary>
        /// Deletes a ticket by ID.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket with ID {id} not found." });
            }

            _ticketRepository.Delete(ticket);
            await _ticketRepository.SaveChangesAsync();

            return NoContent();
        }

        private static TicketResponseDto MapToResponseDto(Ticket ticket)
        {
            return new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = ticket.Status,
                RaisedBy = ticket.RaisedBy,
                CreatedDate = ticket.CreatedDate
            };
        }
    }
}
