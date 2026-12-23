using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class ForwarderResponseRequest
    {
        [Required] public string TicketId { get; set; } = string.Empty;
        [Required] public string ForwarderRemarks { get; set; } = string.Empty;
        [Required] public string ForwarderUserId { get; set; } = string.Empty;
        [Required] public string ForwarderRoleId { get; set; }
        public IFormFile? Document { get; set; } // Optional PDF, max 5 MB
    }
}
