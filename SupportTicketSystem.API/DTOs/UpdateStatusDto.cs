namespace SupportTicketSystem.API.DTOs
{
    public class UpdateStatusDto
    {
        public int TicketId { get; set; }

        public string NewStatus { get; set; }

        public int UpdatedBy { get; set; }
    }
}