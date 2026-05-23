namespace HotelManagementSytem_admin.Models
{
    public class CancellationRequest
    {
        public int CancellationRequestId { get; set; }

        public int BookingId { get; set; }

        public int RequestedBy { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewedAt { get; set; }

        public int? ReviewedBy { get; set; }
    }
}