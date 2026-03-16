using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Desktop.Models
{
    public class CreateTicketDto
    {
        public string Subject { get; set; }

        public string Description { get; set; }

        public string Priority { get; set; }

        public int CreatedBy { get; set; }
    }
}
