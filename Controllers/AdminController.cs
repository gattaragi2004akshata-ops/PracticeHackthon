using Microsoft.AspNetCore.Mvc;
using HotelManagementSytem_admin.DTOs;
using HotelManagementSytem_admin.Interfaces;

namespace HotelManagementSytem_admin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("rooms")]
        public IActionResult CreateRoom(CreateRoomDto dto)
        {
            var room = _adminService.CreateRoom(dto);

            return Ok(new
            {
                Message = "Room created successfully",
                RoomId = room.RoomId
            });
        }

        [HttpGet("rooms")]
        public IActionResult GetAllRooms()
        {
            var rooms = _adminService.GetAllRooms();
            return Ok(rooms);
        }

        [HttpGet("rooms/{id}")]
        public IActionResult GetRoomById(int id)
        {
            var room = _adminService.GetRoomById(id);

            if (room == null)
                return NotFound("Room not found");

            return Ok(room);
        }

        [HttpGet("bookings")]
        public IActionResult GetAllBookings()
        {
            var bookings = _adminService.GetAllBookings();
            return Ok(bookings);
        }

        [HttpGet("cancellations")]
        public IActionResult GetAllCancellationRequests()
        {
            var requests = _adminService.GetAllCancellationRequests();
            return Ok(requests);
        }
        [HttpGet("dashboard")]
        public IActionResult GetDashboardReport()
        {
            var report = _adminService.GetDashboardReport();
            return Ok(report);
        }

        [HttpPut("cancellations/decision")]
        public IActionResult ProcessCancellationDecision(CancellationDecisionDto dto)
        {
            var result = _adminService.ProcessCancellationDecision(dto);

            if (!result)
                return NotFound("Cancellation request not found");

            return Ok("Cancellation processed successfully");
        }

        [HttpDelete("rooms/{id}")]
        public IActionResult DeleteRoom(int id)
        {
            var result = _adminService.DeleteRoom(id);

            if (!result)
                return NotFound("Room not found");

            return Ok("Room deleted successfully");
        }

        [HttpPut("rooms/{id}")]
        public IActionResult UpdateRoom(int id, UpdateRoomDto dto)
        {
            var result = _adminService.UpdateRoom(id, dto);

            if (!result)
                return NotFound("Room not found");

            return Ok("Room updated successfully");
        }
    }
}