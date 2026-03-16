using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Desktop.Models
{
    public class AddCommentDto
    {
        public int TicketId { get; set; }

        public string Comment { get; set; }

        public int CreatedBy { get; set; }
    }
}
