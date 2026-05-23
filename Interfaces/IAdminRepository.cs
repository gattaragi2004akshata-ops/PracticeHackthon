using HotelManagementSytem_admin.Models;

namespace HotelManagementSytem_admin.Interfaces
{
    public interface IAdminRepository
    {
        void AddRoom(Room room);
        IEnumerable<Room> GetAllRooms();
        IEnumerable<Booking> GetAllBookings();
        Room? GetRoomById(int id);
        void UpdateRoom(Room room);
        void UpdateCancellationRequest(CancellationRequest request);
        IEnumerable<CancellationRequest> GetAllCancellationRequests();
        CancellationRequest? GetCancellationRequestById(int id);


        void AddAuditLog(AdminAuditLog log);
        void Save();
    }
}