using SupportTicketSystem.API.Data;
using SupportTicketSystem.API.DTOs;
using SupportTicketSystem.API.Models;

namespace SupportTicketSystem.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public User Login(LoginDto request)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Username == request.Username
                                  && x.Password == request.Password);

            return user;
        }
    }
}