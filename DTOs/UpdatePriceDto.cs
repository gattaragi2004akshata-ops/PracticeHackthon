using System.ComponentModel.DataAnnotations;

namespace HotelManagementSytem_admin.DTOs
{
    public class UpdatePriceDto
    {
        [Required]
        public int RoomId { get; set; }

        [Required]
        public decimal NewPrice { get; set; }

        [Required]
        public int AdminId { get; set; }
    }
}