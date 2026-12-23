using System.Data;
using System.Data.SqlClient;
using TMS.Interface;
using TMS.Models;
using Dapper;
namespace TMS.Services
{
    public class TmsService: ITmsService
    {
        
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        public TmsService(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString(
                    "DefaultConnection"));
        }

       
        private async Task<string?> SavePdfFileAsync(IFormFile? file, string subFolder)
        {
            if (file == null || file.Length == 0) return null;

            // Validate PDF & 5 MB limit as per TMS manual
            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
                throw new ArgumentException("Only PDF files are allowed.");

            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("File size must not exceed 5 MB.");

            var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads", subFolder);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("Uploads", subFolder, uniqueFileName).Replace("\\", "/");
        }
        public async Task<string> RaiseTicketAsync(RaiseTicketRequest request, string clientIp)
        {
            var docPath = await SavePdfFileAsync(request.SupportingDocument, "IssueDocs");

            using var db = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@PurposeId", request.PurposeId);
            parameters.Add("@Issue", request.Issue);
            parameters.Add("@IssueDocFilePath", docPath);
            parameters.Add("@VillageCode", request.VillageCode);
            parameters.Add("@LpmNo", request.LpmNo);
            parameters.Add("@ApplicationNumber", request.ApplicationNumber);
            parameters.Add("@ContactPersonDesignation", request.ContactPersonDesignation);
            parameters.Add("@ContactPersonMobile", request.ContactPersonMobile);
            parameters.Add("@ContactPersonName", request.ContactPersonName);
            parameters.Add("@TicketRaisedByIp", clientIp);
            parameters.Add("@TechCategoryCode", request.TechCategoryCode);
            parameters.Add("@TechCategoryOther", request.TechCategoryOther);

            // Add the missing OUTPUT parameter required by sp_TMS_RaiseTicket
            parameters.Add("@GeneratedTicketId", dbType: DbType.String, size: 30, direction: ParameterDirection.Output);

            await db.ExecuteAsync(
                "sp_TMS_RaiseTicket", parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<string>("@GeneratedTicketId");
        }
        public async Task<DashboardStatsDto> GetDashboardStatsAsync(string? roleId, string? userId, DateTime? fromDate, DateTime? toDate)
        {
            using var db = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@RoleId", roleId);
            parameters.Add("@UserId", userId);
            parameters.Add("@FromDate", fromDate);
            parameters.Add("@ToDate", toDate);

            return await db.QueryFirstOrDefaultAsync<DashboardStatsDto>(
                "sp_TMS_GetDashboardStats",
                parameters,
                commandType: CommandType.StoredProcedure
            ) ?? new DashboardStatsDto();
        }
        // 1. Segregate Ticket
        public async Task SegregateTicketAsync(SegregateTicketRequest request)
        {
            using var db = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@TicketId", request.TicketId);
            parameters.Add("@SeparationCategory", request.SeparationCategory);
            parameters.Add("@SeparationRemarks", request.SeparationRemarks);
            parameters.Add("@SeperatedBy", request.SeperatedBy);

            await db.ExecuteAsync("sp_TMS_SegregateTicket", parameters, commandType: CommandType.StoredProcedure);
        }
        // 2. Forwarder Response (PDCMRO / DIG -> Return to NIC HoD)
        public async Task SubmitForwarderResponseAsync(ForwarderResponseRequest request, string clientIp)
        {
            var docPath = await SavePdfFileAsync(request.Document, "ForwarderDocs");

            using var db = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@TicketId", request.TicketId);
            parameters.Add("@ForwarderUserId", request.ForwarderUserId);
            parameters.Add("@ForwarderRoleId", request.ForwarderRoleId);
            parameters.Add("@ForwarderRemarks", request.ForwarderRemarks);
            parameters.Add("@ForwarderDocFilePath", docPath);
            parameters.Add("@ForwarderIp", clientIp);

            // Note exact SP name: sp_TMS_ForwarderResponse
            await db.ExecuteAsync("sp_TMS_ForwarderResponse", parameters, commandType: CommandType.StoredProcedure);
        }
        // 3. Resolve Ticket (Group B HoD)
        public async Task ResolveTicketAsync(ResolveTicketRequest request)
        {
            var docPath = await SavePdfFileAsync(request.ResolvedDocument, "ResolvedDocs");

            using var db = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@TicketId", request.TicketId);
            parameters.Add("@ResolvedBy", request.ResolvedBy);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@ResolvedDocPath", docPath);

            await db.ExecuteAsync("sp_TMS_ResolveTicket", parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<IEnumerable<TicketDetailsDto>> GetTicketsByStageAsync(string stage, string? userId = null)
        {
            using var db = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Stage", stage.ToUpper());
            parameters.Add("@UserId", userId);

            return await db.QueryAsync<TicketDetailsDto>(
                "sp_TMS_GetTicketsByStage", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
