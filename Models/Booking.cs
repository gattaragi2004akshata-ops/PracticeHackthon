namespace HotelBookingAPI.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public string? CustomerName { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Guests { get; set; }

        public int RoomId { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}