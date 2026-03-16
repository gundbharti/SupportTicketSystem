using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Desktop.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        public string TicketNumber { get; set; }

        public string Subject { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? AssignedTo { get; set; }
    }
}
