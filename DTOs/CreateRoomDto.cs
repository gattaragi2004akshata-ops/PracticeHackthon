using System.ComponentModel.DataAnnotations;

namespace HotelManagementSytem_admin.DTOs
{
    public class CreateRoomDto
    {
        [Required]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        public string RoomType { get; set; } = string.Empty;

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        public int Capacity { get; set; }

        public string Amenities { get; set; } = string.Empty;
    }
}