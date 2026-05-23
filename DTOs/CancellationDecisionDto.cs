using System.ComponentModel.DataAnnotations;

namespace HotelManagementSytem_admin.DTOs
{
    public class CancellationDecisionDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public string Decision { get; set; } = string.Empty;

        [Required]
        public int AdminId { get; set; }
    }
}