using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class ResolveTicketRequest
    {
        [Required] public string TicketId { get; set; } = string.Empty;
        [Required] public string ResolvedBy { get; set; } = string.Empty;
        [Required] public string Remarks { get; set; } = string.Empty;
        [Required] public string VillageCode { get; set; } = string.Empty;
        [Required] public string LpmNo { get; set; } = string.Empty;
        public IFormFile? ResolvedDocument { get; set; }
    }
}
