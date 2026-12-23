using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class SegregateTicketRequest
    {
        [Required] public string TicketId { get; set; } = string.Empty;
        [Required] public string SeparationCategory { get; set; } = string.Empty; // "Technical" or "Non-Technical"
        [Required] public string SeparationRemarks { get; set; } = string.Empty;
        [Required] public string SeperatedBy { get; set; } = string.Empty;
        public string? ForwarderUserId { get; set; }
        public int? ForwarderRoleId { get; set; }
    }
}
