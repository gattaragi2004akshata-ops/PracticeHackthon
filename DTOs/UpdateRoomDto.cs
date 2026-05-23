using System.ComponentModel.DataAnnotations;

namespace HotelManagementSytem_admin.DTOs
{
    public class UpdateRoomDto
    {
        [Required]
        public string RoomType { get; set; } = string.Empty;

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        public int Capacity { get; set; }

        public string Amenities { get; set; } = string.Empty;

        [Required]
        public bool IsAvailable { get; set; }
    }
}