using System.ComponentModel.DataAnnotations;

namespace MPOnlineHelpDesk.API.DTOs
{
    public class CommentDto
    {
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CommentedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
