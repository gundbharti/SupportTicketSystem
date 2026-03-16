using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SupportTicketSystem.API.Models
{
    public class TicketComment
    {
        [Key]
        public int CommentId { get; set; }

        public int TicketId { get; set; }

        public string Comment { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreatedBy { get; set; }
    }
}
