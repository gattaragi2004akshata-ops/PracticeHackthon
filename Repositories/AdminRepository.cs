using HotelManagementSytem_admin.Data;
using HotelManagementSytem_admin.Interfaces;
using HotelManagementSytem_admin.Models;

namespace HotelManagementSytem_admin.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddRoom(Room room)
        {
            _context.Rooms.Add(room);
        }

        public IEnumerable<Room> GetAllRooms()
        {
            return _context.Rooms.Where(r => !r.IsDeleted).ToList();
        }

        public Room? GetRoomById(int id)
        {
            return _context.Rooms.FirstOrDefault(r => r.RoomId == id && !r.IsDeleted);
        }

        public void UpdateRoom(Room room)
        {
            _context.Rooms.Update(room);
        }

        public IEnumerable<CancellationRequest> GetAllCancellationRequests()
        {
            return _context.CancellationRequests.ToList();
        }

        public CancellationRequest? GetCancellationRequestById(int id)
        {
            return _context.CancellationRequests.FirstOrDefault(r => r.CancellationRequestId == id);
        }

        public void UpdateCancellationRequest(CancellationRequest request)
        {
            _context.CancellationRequests.Update(request);
        }
        public void AddAuditLog(AdminAuditLog log)
        {
            _context.AdminAuditLogs.Add(log);
        }
        public IEnumerable<Booking> GetAllBookings()
        {
            return _context.Bookings.ToList();
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}