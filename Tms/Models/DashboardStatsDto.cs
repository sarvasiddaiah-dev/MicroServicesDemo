namespace TMS.Models
{
    public class DashboardStatsDto
    {
        public int TotalTickets { get; set; }
        public int PendingSegregation { get; set; }
        public int PendingTechnical { get; set; }
        public int PendingNonTechnical { get; set; }
        public int PendingAtPdcmro { get; set; }
        public int ReadyToSolve { get; set; }
        public int ResolvedTickets { get; set; }
    }
}
