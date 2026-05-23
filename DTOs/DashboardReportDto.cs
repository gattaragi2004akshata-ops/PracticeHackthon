namespace HotelManagementSytem_admin.DTOs
{
    public class DashboardReportDto
    {
        public int TotalRooms { get; set; }

        public int AvailableRooms { get; set; }

        public int TotalBookings { get; set; }

        public int CancelledBookings { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}