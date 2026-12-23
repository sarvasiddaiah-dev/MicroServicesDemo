using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMS.Interface;
using TMS.Models;

namespace TMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TmsController : ControllerBase
    {
        private readonly ITmsService _tmsService;

        public TmsController(ITmsService tmsService)
        {
            _tmsService = tmsService;
        }
        private string GetClientIp()
        {
            // API Gateway (Ocelot) నుండి వచ్చే X-Forwarded-For హెడర్‌ను కూడా చెక్ చేస్తుంది
            if (Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor))
                return forwardedFor.ToString().Split(',')[0].Trim();

            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
        }
        // 1. Group A: Raise a New Ticket (FormData with PDF)
        [HttpPost("raise")]
        public async Task<IActionResult> RaiseTicket([FromForm] RaiseTicketRequest request)
        {
            try
            {
                var ticketId = await _tmsService.RaiseTicketAsync(request, GetClientIp());
                return Ok(new { success = true, ticketId, message = "Ticket raised successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // 2. Dashboard Stats (Group A, B, C)
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard(
            [FromQuery] string? roleId = null,
            [FromQuery] string? userId = null,
            [FromQuery] string? fromDate = null,
            [FromQuery] string? toDate = null)
        {
            DateTime? parsedFrom = DateTime.TryParse(fromDate, out var f) ? f : null;
            DateTime? parsedTo = DateTime.TryParse(toDate, out var t) ? t : null;

            var stats = await _tmsService.GetDashboardStatsAsync(roleId, userId, parsedFrom, parsedTo);
            return Ok(new { success = true, data = stats });
        }
        // 3. Group B: Segregate Ticket (Technical / Non-Technical)
        [HttpPost("segregate")]
        public async Task<IActionResult> SegregateTicket([FromBody] SegregateTicketRequest request)
        {
            await _tmsService.SegregateTicketAsync(request);
            return Ok(new { success = true, message = $"Ticket segregated as {request.SeparationCategory}." });
        }

        // 4. Group C (PDCMRO / DIG): Return to NIC HoD with Remarks & Optional PDF
        [HttpPost("forwarder-respond")]
        public async Task<IActionResult> ForwarderRespond([FromForm] ForwarderResponseRequest request)
        {
            try
            {
                await _tmsService.SubmitForwarderResponseAsync(request, GetClientIp());
                return Ok(new { success = true, message = "Response submitted and returned to NIC HoD." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        // 5. Group B: Resolve Ticket
        [HttpPost("resolve")]
        public async Task<IActionResult> ResolveTicket([FromForm] ResolveTicketRequest request)
        {
            try
            {
                await _tmsService.ResolveTicketAsync(request);
                return Ok(new { success = true, message = "Ticket resolved successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        // 6. Get Tickets List by Stage
        // Stages: UNSEGREGATED | PENDING_TECH | PENDING_NONTECH | PDCMRO_PENDING | RESOLVED | USER_HISTORY
        [HttpGet("tickets/{stage}")]
        public async Task<IActionResult> GetTicketsByStage(string stage, [FromQuery] string? userId = null)
        {
            var tickets = await _tmsService.GetTicketsByStageAsync(stage, userId);
            return Ok(new { success = true, data = tickets });
        }
    }
}
