using SupportTicketSystem.API.DTOs;
using SupportTicketSystem.API.Models;

namespace SupportTicketSystem.API.Services
{
    public interface IAuthService
    {
        User Login(LoginDto request);
    }
}