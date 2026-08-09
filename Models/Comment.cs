namespace MPOnlineHelpDesk.API.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public int TicketId { get; set; }

        public string Message { get; set; } = string.Empty;

        public string CommentedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

