using SupportTicketSystem.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Desktop.Models
{
    public class TicketDetailsDto
    {
        public Ticket Ticket { get; set; }

        public List<TicketComment> Comments { get; set; }
    }
}
