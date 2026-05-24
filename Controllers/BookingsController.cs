using Microsoft.AspNetCore.Mvc;
using HotelBookingAPI.Data;
using HotelBookingAPI.Models;

namespace HotelBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public BookingsController(HotelDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateBooking(Booking booking)
        {
            try
            {
                booking.BookingDate = DateTime.Now;

                _context.Bookings.Add(booking);

                var room = _context.Rooms.Find(booking.RoomId);

                if (room != null)
                {
                    room.IsAvailable = false;
                }

                _context.SaveChanges();

                return Ok(new
                {
                    message = "Booking Successful"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
        [HttpGet]

        public IActionResult GetBookings()
        {
            var bookings =
                _context.Bookings.ToList();

            return Ok(bookings);
        }
    }
}