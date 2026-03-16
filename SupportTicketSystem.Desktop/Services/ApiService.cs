using SupportTicketSystem.API.DTOs;
//using SupportTicketSystem.API.Models;
using SupportTicketSystem.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using AddCommentDto = SupportTicketSystem.Desktop.Models.AddCommentDto;
using AssignTicketDto = SupportTicketSystem.Desktop.Models.AssignTicketDto;
using CreateTicketDto = SupportTicketSystem.Desktop.Models.CreateTicketDto;
using LoginDto = SupportTicketSystem.Desktop.Models.LoginDto;
using UpdateStatusDto = SupportTicketSystem.Desktop.Models.UpdateStatusDto;


namespace SupportTicketSystem.Desktop.Services
{
    

    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://localhost:7043/api/");
        }

        public async Task<User> Login(LoginDto login)
        {
            var response = await _client.PostAsJsonAsync("Auth/login", login);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<User>();
        }

        public async Task<List<Ticket>> GetTickets(int userId, string role)
        {
            var response = await _client.GetAsync($"Tickets/list?userId={userId}&role={role}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<List<Ticket>>();
        }
        public async Task<bool> CreateTicket(CreateTicketDto ticket)
        {
            var response = await _client.PostAsJsonAsync("Tickets/create", ticket);

            return response.IsSuccessStatusCode;
        }
        public async Task<TicketDetailsDto> GetTicketDetails(int ticketId)
        {
            var response = await _client.GetAsync($"Tickets/details/{ticketId}");

            return await response.Content.ReadFromJsonAsync<TicketDetailsDto>();
        }

        public async Task<bool> AddComment(AddCommentDto comment)
        {
            var response = await _client.PostAsJsonAsync("Tickets/add-comment", comment);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AssignTicket(AssignTicketDto request)
        {
            var response = await _client.PostAsJsonAsync("Tickets/assign", request);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateStatus(UpdateStatusDto request)
        {
            var response = await _client.PostAsJsonAsync("Tickets/update-status", request);
            return response.IsSuccessStatusCode;
        }


    }
}
