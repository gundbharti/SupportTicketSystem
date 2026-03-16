using System.ComponentModel.DataAnnotations;

namespace SupportTicketSystem.API.Models
{
    public class TicketStatusHistory
    {
        [Key]
        public int Id { get; set; }

        public int TicketId { get; set; }

        public string OldStatus { get; set; }

        public string NewStatus { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
