using TMS.Models;

namespace TMS.Interface
{
    public interface ITmsService
    {
        Task<string> RaiseTicketAsync(RaiseTicketRequest request, string clientIp);
        Task<DashboardStatsDto> GetDashboardStatsAsync(string? roleId, string? userId, DateTime? fromDate, DateTime? toDate);
        Task SegregateTicketAsync(SegregateTicketRequest request);
        Task SubmitForwarderResponseAsync(ForwarderResponseRequest request, string clientIp);
        Task ResolveTicketAsync(ResolveTicketRequest request);
        Task<IEnumerable<TicketDetailsDto>> GetTicketsByStageAsync(string stage, string? userId = null);
    }
}
