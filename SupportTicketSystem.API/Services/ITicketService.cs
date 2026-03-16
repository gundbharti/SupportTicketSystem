using SupportTicketSystem.API.DTOs;
using SupportTicketSystem.API.Models;

namespace SupportTicketSystem.API.Services
{
    public interface ITicketService
    {
        Ticket CreateTicket(CreateTicketDto request);

        List<Ticket> GetTickets(int userId, string role);

        object GetTicketDetails(int ticketId);

        void AssignTicket(AssignTicketDto request);

        void UpdateStatus(UpdateStatusDto request);

        void AddComment(AddCommentDto request);
    }
}