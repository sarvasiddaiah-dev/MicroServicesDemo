namespace TMS.Models
{
    public class TicketDetailsDto
    {
        public string TicketId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? RaisedByName { get; set; }
        public int PurposeId { get; set; }
        public string Issue { get; set; } = string.Empty;
        public string? IssueDocFilePath { get; set; }
        public DateTime Timestamp { get; set; }
        public string Status { get; set; } = string.Empty;
        public string VillageCode { get; set; } = string.Empty;
        public string LpmNo { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string ContactPersonName { get; set; } = string.Empty;
        public string ContactPersonDesignation { get; set; } = string.Empty;
        public string ContactPersonMobile { get; set; } = string.Empty;
        public bool IsSeparated { get; set; }
        public string? SeparationCategory { get; set; }
        public string? SeparationRemarks { get; set; }
        public DateTime? SeparationDateTime { get; set; }
        public bool IsForwarderRespond { get; set; }
        public string? ForwarderRemarks { get; set; }
        public DateTime? ForwarderRespAt { get; set; }
        public string? ForwarderDocFilePath { get; set; }
        public string? ResolvedBy { get; set; }
        public string? ResolvedByName { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ResolvedReason { get; set; }
        public string? ResolvedDocPath { get; set; }
    }
}
