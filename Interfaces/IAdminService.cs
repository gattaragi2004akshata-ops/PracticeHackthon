using HotelManagementSytem_admin.DTOs;
using HotelManagementSytem_admin.Models;

namespace HotelManagementSytem_admin.Interfaces
{
    public interface IAdminService
    {
        Room CreateRoom(CreateRoomDto dto);
        IEnumerable<Room> GetAllRooms();
        IEnumerable<Booking> GetAllBookings();
        IEnumerable<CancellationRequest> GetAllCancellationRequests();
        bool ProcessCancellationDecision(CancellationDecisionDto dto);
        DashboardReportDto GetDashboardReport();
        Room? GetRoomById(int id);
        bool UpdateRoom(int id, UpdateRoomDto dto);
        bool DeleteRoom(int id);
    }
}