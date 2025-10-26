// Models/DTOs/Requests/VerifyTicketRequestDTO.cs
using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs.Requests
{
    public class VerifyTicketRequestDTO
    {
        [Required]
        public string TicketNumber { get; set; }
        
        public string VerifiedBy { get; set; } // Admin who verified
    }
}
