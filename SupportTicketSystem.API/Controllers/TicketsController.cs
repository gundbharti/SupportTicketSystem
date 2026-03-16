using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.API.DTOs;
using SupportTicketSystem.API.Services;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost("create")]
    public IActionResult CreateTicket(CreateTicketDto request)
    {
        var result = _ticketService.CreateTicket(request);
        return Ok(result);
    }

    [HttpGet("list")]
    public IActionResult GetTickets(int userId, string role)
    {
        return Ok(_ticketService.GetTickets(userId, role));
    }

    [HttpGet("details/{ticketId}")]
    public IActionResult GetDetails(int ticketId)
    {
        return Ok(_ticketService.GetTicketDetails(ticketId));
    }

    [HttpPost("assign")]
    public IActionResult AssignTicket(AssignTicketDto request)
    {
        _ticketService.AssignTicket(request);
        return Ok("Ticket assigned");
    }

    [HttpPost("update-status")]
    public IActionResult UpdateStatus(UpdateStatusDto request)
    {
        _ticketService.UpdateStatus(request);
        return Ok("Status updated");
    }

    [HttpPost("add-comment")]
    public IActionResult AddComment(AddCommentDto request)
    {
        _ticketService.AddComment(request);
        return Ok("Comment added");
    }
}