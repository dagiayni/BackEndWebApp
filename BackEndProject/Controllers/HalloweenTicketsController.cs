// Controllers/HalloweenTicketsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models.Entities;
using Backend.Models.DTOs.Requests;
using Backend.Models.DTOs.Responses;
using Backend.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HalloweenTicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly HalloweenEmailService _emailService;
        private readonly IWebHostEnvironment _environment;

        public HalloweenTicketsController(
            ApplicationDbContext context, 
            HalloweenEmailService emailService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _emailService = emailService;
            _environment = environment;
        }

        [HttpPost("register")]
        public async Task<ActionResult<HalloweenTicketResponseDTO>> RegisterTicket([FromForm] HalloweenTicketRequestDTO request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Generate unique ticket number
                string ticketNumber = GenerateTicketNumber();

                // Process payment proof file
                byte[] paymentProofBytes = null;
                string fileName = null;
                string contentType = null;

                if (request.PaymentProof != null && request.PaymentProof.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await request.PaymentProof.CopyToAsync(memoryStream);
                        paymentProofBytes = memoryStream.ToArray();
                    }
                    fileName = request.PaymentProof.FileName;
                    contentType = request.PaymentProof.ContentType;
                }

                // Calculate total amount (could be dynamic pricing)
                decimal ticketPrice = 600.00m; // Example fixed price
                decimal totalAmount = ticketPrice * request.NumberOfTickets;

                // Create ticket
                var ticket = new HalloweenTicket
                {
                    TicketNumber = ticketNumber,
                    FullName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    CostumePreference = request.Costume,
                    NumberOfTickets = request.NumberOfTickets,
                    GuestNames = request.GuestNames,
                    PaymentMethod = request.PaymentMethod,
                    PaymentProof = paymentProofBytes,
                    PaymentProofFileName = fileName,
                    PaymentProofContentType = contentType,
                    TicketPrice = ticketPrice,
                    TotalAmount = totalAmount,
                    IsVerified = false,
                    IsActive = true,
                    Attended = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.HalloweenTickets.Add(ticket);
                await _context.SaveChangesAsync();

                // Send confirmation emails
                await _emailService.SendRegistrationConfirmationAsync(ticket);
                await _emailService.SendAdminNotificationAsync(ticket, paymentProofBytes);

                return Ok(new HalloweenTicketResponseDTO
                {
                    TicketNumber = ticket.TicketNumber,
                    FullName = ticket.FullName,
                    Email = ticket.Email,
                    PhoneNumber = ticket.PhoneNumber,
                    CostumePreference = ticket.CostumePreference,
                    NumberOfTickets = ticket.NumberOfTickets,
                    GuestNames = ticket.GuestNames,
                    PaymentMethod = ticket.PaymentMethod,
                    TotalAmount = ticket.TotalAmount,
                    IsVerified = ticket.IsVerified,
                    Attended = ticket.Attended,
                    CreatedAt = ticket.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("verify")]
        public async Task<ActionResult> VerifyTicket(VerifyTicketRequestDTO request)
        {
            try
            {
                var ticket = await _context.HalloweenTickets
                    .FirstOrDefaultAsync(t => t.TicketNumber == request.TicketNumber);

                if (ticket == null)
                    return NotFound("Ticket not found");

                if (ticket.IsVerified)
                    return BadRequest("Ticket already verified");

                ticket.IsVerified = true;
                ticket.VerifiedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Send verification confirmation
                await _emailService.SendVerificationConfirmationAsync(ticket, request.VerifiedBy);

                return Ok(new { message = "Ticket verified successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("attend")]
        public async Task<ActionResult> MarkAttendance(VerifyTicketRequestDTO request)
        {
            try
            {
                var ticket = await _context.HalloweenTickets
                    .FirstOrDefaultAsync(t => t.TicketNumber == request.TicketNumber);

                if (ticket == null)
                    return NotFound("Ticket not found");

                if (!ticket.IsVerified)
                    return BadRequest("Ticket must be verified before marking attendance");

                if (ticket.Attended)
                    return BadRequest("Ticket already marked as attended");

                ticket.Attended = true;
                ticket.AttendedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Attendance marked successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("status/{ticketNumber}")]
        public async Task<ActionResult<HalloweenTicketResponseDTO>> GetTicketStatus(string ticketNumber)
        {
            var ticket = await _context.HalloweenTickets
                .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);

            if (ticket == null)
                return NotFound("Ticket not found");

            return Ok(new HalloweenTicketResponseDTO
            {
                TicketNumber = ticket.TicketNumber,
                FullName = ticket.FullName,
                Email = ticket.Email,
                PhoneNumber = ticket.PhoneNumber,
                CostumePreference = ticket.CostumePreference,
                NumberOfTickets = ticket.NumberOfTickets,
                GuestNames = ticket.GuestNames,
                PaymentMethod = ticket.PaymentMethod,
                TotalAmount = ticket.TotalAmount,
                IsVerified = ticket.IsVerified,
                Attended = ticket.Attended,
                CreatedAt = ticket.CreatedAt
            });
        }

        [HttpGet("admin/all")]
        public async Task<ActionResult<List<AdminTicketResponseDTO>>> GetAllTickets()
        {
            var tickets = await _context.HalloweenTickets
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(tickets.Select(t => new AdminTicketResponseDTO
            {
                TicketNumber = t.TicketNumber,
                FullName = t.FullName,
                Email = t.Email,
                PhoneNumber = t.PhoneNumber,
                CostumePreference = t.CostumePreference,
                NumberOfTickets = t.NumberOfTickets,
                GuestNames = t.GuestNames,
                PaymentMethod = t.PaymentMethod,
                IsVerified = t.IsVerified,
                Attended = t.Attended,
                CreatedAt = t.CreatedAt,
                VerifiedAt = t.VerifiedAt,
                AttendedAt = t.AttendedAt
            }));
        }

        [HttpGet("admin/verified")]
        public async Task<ActionResult<List<AdminTicketResponseDTO>>> GetVerifiedTickets()
        {
            var tickets = await _context.HalloweenTickets
                .Where(t => t.IsVerified)
                .OrderByDescending(t => t.VerifiedAt)
                .ToListAsync();

            return Ok(tickets.Select(t => new AdminTicketResponseDTO
            {
                TicketNumber = t.TicketNumber,
                FullName = t.FullName,
                Email = t.Email,
                PhoneNumber = t.PhoneNumber,
                CostumePreference = t.CostumePreference,
                NumberOfTickets = t.NumberOfTickets,
                GuestNames = t.GuestNames,
                PaymentMethod = t.PaymentMethod,
                IsVerified = t.IsVerified,
                Attended = t.Attended,
                CreatedAt = t.CreatedAt,
                VerifiedAt = t.VerifiedAt,
                AttendedAt = t.AttendedAt
            }));
        }

        [HttpGet("admin/attended")]
        public async Task<ActionResult<List<AdminTicketResponseDTO>>> GetAttendedTickets()
        {
            var tickets = await _context.HalloweenTickets
                .Where(t => t.Attended)
                .OrderByDescending(t => t.AttendedAt)
                .ToListAsync();

            return Ok(tickets.Select(t => new AdminTicketResponseDTO
            {
                TicketNumber = t.TicketNumber,
                FullName = t.FullName,
                Email = t.Email,
                PhoneNumber = t.PhoneNumber,
                CostumePreference = t.CostumePreference,
                NumberOfTickets = t.NumberOfTickets,
                GuestNames = t.GuestNames,
                PaymentMethod = t.PaymentMethod,
                IsVerified = t.IsVerified,
                Attended = t.Attended,
                CreatedAt = t.CreatedAt,
                VerifiedAt = t.VerifiedAt,
                AttendedAt = t.AttendedAt
            }));
        }

        [HttpGet("stats")]
        public async Task<ActionResult<object>> GetStats()
        {
            var totalTickets = await _context.HalloweenTickets.CountAsync();
            var verifiedTickets = await _context.HalloweenTickets.CountAsync(t => t.IsVerified);
            var attendedTickets = await _context.HalloweenTickets.CountAsync(t => t.Attended);
            var totalRevenue = await _context.HalloweenTickets.Where(t => t.IsVerified).SumAsync(t => t.TotalAmount);

            var costumeStats = await _context.HalloweenTickets
                .GroupBy(t => t.CostumePreference)
                .Select(g => new { Costume = g.Key, Count = g.Count() })
                .ToListAsync();

            return Ok(new
            {
                TotalTickets = totalTickets,
                VerifiedTickets = verifiedTickets,
                AttendedTickets = attendedTickets,
                TotalRevenue = totalRevenue,
                CostumeStatistics = costumeStats
            });
        }

        private string GenerateTicketNumber()
        {
            string year = DateTime.Now.Year.ToString();
            string randomPart = new Random().Next(1000, 9999).ToString();
            return $"HWN-{year}-{randomPart}";
        }

        private decimal CalculateTicketPrice(int numberOfTickets)
        {
            // Implement your pricing logic here
            // Example: First ticket $20, additional tickets $15 each
            if (numberOfTickets == 1) return 20m;
            return 20m + (numberOfTickets - 1) * 15m;
        }
    }
}