using HotelManagementSytem_admin.DTOs;
using HotelManagementSytem_admin.Interfaces;
using HotelManagementSytem_admin.Models;

namespace HotelManagementSytem_admin.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public Room CreateRoom(CreateRoomDto dto)
        {
            if (dto.PricePerNight <= 0)
                throw new Exception("Price must be greater than zero");

            if (dto.Capacity <= 0)
                throw new Exception("Capacity must be greater than zero");

            var existingRoom = _adminRepository.GetAllRooms()
                .FirstOrDefault(r => r.RoomNumber == dto.RoomNumber);

            if (existingRoom != null)
                throw new Exception("Room number already exists");

            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                RoomType = dto.RoomType,
                PricePerNight = dto.PricePerNight,
                Capacity = dto.Capacity,
                Amenities = dto.Amenities,
                IsAvailable = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _adminRepository.AddRoom(room);
            _adminRepository.Save();

            var audit = new AdminAuditLog
            {
                AdminId = 1,
                Action = "Room Created",
                EntityName = "Room",
                EntityId = room.RoomId,
                CreatedAt = DateTime.UtcNow
            };

            _adminRepository.AddAuditLog(audit);
            _adminRepository.Save();

            return room;
        }

        public IEnumerable<Room> GetAllRooms()
        {
            return _adminRepository.GetAllRooms();
        }

        public Room? GetRoomById(int id)
        {
            return _adminRepository.GetRoomById(id);
        }
        public bool DeleteRoom(int id)
        {
            var room = _adminRepository.GetRoomById(id);

            if (room == null)
                return false;

            room.IsDeleted = true;
            room.IsAvailable = false;
            room.UpdatedAt = DateTime.UtcNow;

            _adminRepository.UpdateRoom(room);

            var audit = new AdminAuditLog
            {
                AdminId = 1,
                Action = "Room Deleted",
                EntityName = "Room",
                EntityId = room.RoomId,
                CreatedAt = DateTime.UtcNow
            };

            _adminRepository.AddAuditLog(audit);
            _adminRepository.Save();

            return true;
        }

        public IEnumerable<Booking> GetAllBookings()
        {
            return _adminRepository.GetAllBookings();
        }


        public bool UpdateRoom(int id, UpdateRoomDto dto)
        {
            var room = _adminRepository.GetRoomById(id);

            if (room == null)
                return false;

            if (dto.PricePerNight <= 0)
                throw new Exception("Invalid room price");

            if (dto.Capacity <= 0)
                throw new Exception("Invalid room capacity");

            room.RoomType = dto.RoomType;
            room.PricePerNight = dto.PricePerNight;
            room.Capacity = dto.Capacity;
            room.Amenities = dto.Amenities;
            room.IsAvailable = dto.IsAvailable;
            room.UpdatedAt = DateTime.UtcNow;

            _adminRepository.UpdateRoom(room);

            var audit = new AdminAuditLog
            {
                AdminId = 1,
                Action = "Room Updated",
                EntityName = "Room",
                EntityId = room.RoomId,
                CreatedAt = DateTime.UtcNow
            };

            _adminRepository.AddAuditLog(audit);
            _adminRepository.Save();

            return true;
        }
        public IEnumerable<CancellationRequest> GetAllCancellationRequests()
        {
            return _adminRepository.GetAllCancellationRequests();
        }

        public DashboardReportDto GetDashboardReport()
        {
            var rooms = _adminRepository.GetAllRooms();
            var bookings = _adminRepository.GetAllBookings();

            return new DashboardReportDto
            {
                TotalRooms = rooms.Count(),
                AvailableRooms = rooms.Count(r => r.IsAvailable),
                TotalBookings = bookings.Count(),
                CancelledBookings = bookings.Count(b => b.BookingStatus == "Cancelled"),
                TotalRevenue = bookings.Sum(b => b.TotalAmount)
            };
        }

        public bool ProcessCancellationDecision(CancellationDecisionDto dto)
        {
            var request = _adminRepository.GetCancellationRequestById(dto.RequestId);

            if (request == null)
                return false;

            if (request.Status != "Pending")
                throw new Exception("Request already processed");

            if (dto.Decision != "Approved" && dto.Decision != "Rejected")
                throw new Exception("Invalid decision");

            request.Status = dto.Decision;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewedBy = dto.AdminId;

            _adminRepository.UpdateCancellationRequest(request);

            var audit = new AdminAuditLog
            {
                AdminId = dto.AdminId,
                Action = $"Cancellation {dto.Decision}",
                EntityName = "CancellationRequest",
                EntityId = request.CancellationRequestId,
                CreatedAt = DateTime.UtcNow
            };

            _adminRepository.AddAuditLog(audit);
            _adminRepository.Save();

            return true;
        }
    }
}