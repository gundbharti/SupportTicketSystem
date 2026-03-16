using SupportTicketSystem.API.Data;
using SupportTicketSystem.API.DTOs;
using SupportTicketSystem.API.Models;

namespace SupportTicketSystem.API.Services
{
    public class TicketService : ITicketService
    {
        private readonly AppDbContext _context;

        public TicketService(AppDbContext context)
        {
            _context = context;
        }

        public Ticket CreateTicket(CreateTicketDto request)
        {
            var lastTicket = _context.Tickets
                .OrderByDescending(t => t.TicketId)
                .FirstOrDefault();

            int nextNumber = lastTicket == null ? 1 : lastTicket.TicketId + 1;

            string ticketNumber = "TKT-" + nextNumber.ToString("D4");

            var ticket = new Ticket
            {
                TicketNumber = ticketNumber,
                Subject = request.Subject,
                Description = request.Description,
                Priority = request.Priority,
                Status = "Open",
                CreatedDate = DateTime.Now,
                CreatedBy = request.CreatedBy
            };

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return ticket;
        }

        public List<Ticket> GetTickets(int userId, string role)
        {
            if (role == "Admin")
            {
                return _context.Tickets.ToList();
            }

            return _context.Tickets
                .Where(t => t.CreatedBy == userId)
                .ToList();
        }

        public object GetTicketDetails(int ticketId)
        {
            var ticket = _context.Tickets
                .FirstOrDefault(t => t.TicketId == ticketId);

            var comments = _context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .ToList();

            var history = _context.TicketStatusHistory
                .Where(h => h.TicketId == ticketId)
                .ToList();

            return new
            {
                Ticket = ticket,
                Comments = comments,
                History = history
            };
        }

        public void AssignTicket(AssignTicketDto request)
        {
            var ticket = _context.Tickets
                .FirstOrDefault(t => t.TicketId == request.TicketId);

            ticket.AssignedTo = request.AdminId;

            _context.SaveChanges();
        }

        public void UpdateStatus(UpdateStatusDto request)
        {
            var ticket = _context.Tickets
                .FirstOrDefault(t => t.TicketId == request.TicketId);

            var oldStatus = ticket.Status;

            ticket.Status = request.NewStatus;

            var history = new TicketStatusHistory
            {
                TicketId = request.TicketId,
                OldStatus = oldStatus,
                NewStatus = request.NewStatus,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = DateTime.Now
            };

            _context.TicketStatusHistory.Add(history);

            _context.SaveChanges();
        }

        public void AddComment(AddCommentDto request)
        {
            var comment = new TicketComment
            {
                TicketId = request.TicketId,
                Comment = request.Comment,
                CreatedBy = request.CreatedBy,
                CreatedDate = DateTime.Now
            };

            _context.TicketComments.Add(comment);

            _context.SaveChanges();
        }
    }
}