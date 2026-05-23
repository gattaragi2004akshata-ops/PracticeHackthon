using Microsoft.EntityFrameworkCore;
using HotelManagementSytem_admin.Models;

namespace HotelManagementSytem_admin.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<CancellationRequest> CancellationRequests { get; set; }

        public DbSet<AdminAuditLog> AdminAuditLogs { get; set; }
    }
}