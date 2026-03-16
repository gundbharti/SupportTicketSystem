using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Desktop.Models
{
    public class UpdateStatusDto
    {
        public int TicketId { get; set; }
        public string NewStatus { get; set; }
        public int UpdatedBy { get; set; }
    }
}
