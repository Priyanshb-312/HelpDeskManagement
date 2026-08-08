using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HelpDesk.Mvc.Models
{
    public enum TicketPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        Resolved = 3,
        Closed = 4
    }

    public class TicketViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public string? PriorityName { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public string? StatusName { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Raised By")]
        public string RaisedBy { get; set; } = string.Empty;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }
    }

    public class TicketCreateViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Required(ErrorMessage = "Status is required.")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required(ErrorMessage = "Raised By is required.")]
        [StringLength(100, ErrorMessage = "Raised By cannot exceed 100 characters.")]
        [Display(Name = "Raised By")]
        public string RaisedBy { get; set; } = string.Empty;
    }

    public class TicketEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Required(ErrorMessage = "Status is required.")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required(ErrorMessage = "Raised By is required.")]
        [StringLength(100, ErrorMessage = "Raised By cannot exceed 100 characters.")]
        [Display(Name = "Raised By")]
        public string RaisedBy { get; set; } = string.Empty;
    }

    public class DashboardViewModel
    {
        public int TotalCount { get; set; }
        public int OpenCount { get; set; }
        public int ClosedCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }

        public IEnumerable<TicketViewModel> Tickets { get; set; } = new List<TicketViewModel>();
        public string? SelectedStatusFilter { get; set; }
        public string? SearchQuery { get; set; }
    }
}
