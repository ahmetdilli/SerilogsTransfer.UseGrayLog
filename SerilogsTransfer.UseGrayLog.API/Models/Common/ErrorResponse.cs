namespace SerilogsTransfer.UseGrayLog.API.Models.Common
{
    public sealed class ErrorResponse
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public string TraceId { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }
}
