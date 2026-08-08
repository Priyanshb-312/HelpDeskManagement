using System.ComponentModel.DataAnnotations;
using HelpDesk.Api.Models;

namespace HelpDesk.Api.DTOs
{
    public class TicketCreateDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Required(ErrorMessage = "Status is required.")]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required(ErrorMessage = "RaisedBy is required.")]
        [StringLength(100, ErrorMessage = "RaisedBy cannot exceed 100 characters.")]
        public string RaisedBy { get; set; } = string.Empty;
    }

    public class TicketUpdateDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Required(ErrorMessage = "Status is required.")]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required(ErrorMessage = "RaisedBy is required.")]
        [StringLength(100, ErrorMessage = "RaisedBy cannot exceed 100 characters.")]
        public string RaisedBy { get; set; } = string.Empty;
    }

    public class TicketResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; }
        public string PriorityName => Priority.ToString();
        public TicketStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public string RaisedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}
