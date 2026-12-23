using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class RaiseTicketRequest
    {
        [Required] public string UserId { get; set; } = string.Empty;
        [Required] public int PurposeId { get; set; }
        [Required] public string Issue { get; set; } = string.Empty;
        [Required] public string VillageCode { get; set; } = string.Empty;
        [Required] public string LpmNo { get; set; } = string.Empty;
        [Required] public string ApplicationNumber { get; set; } = string.Empty;
        [Required] public string ContactPersonDesignation { get; set; } = string.Empty;
        [Required] public string ContactPersonMobile { get; set; } = string.Empty;
        [Required] public string ContactPersonName { get; set; } = string.Empty;
        public string? TechCategoryCode { get; set; }
        public string? TechCategoryOther { get; set; }
        public IFormFile? SupportingDocument { get; set; } // PDF Upload
    }
}
