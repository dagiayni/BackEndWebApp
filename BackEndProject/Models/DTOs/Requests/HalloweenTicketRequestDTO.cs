// Models/DTOs/Requests/HalloweenTicketRequestDTO.cs
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Models.DTOs.Requests
{
    public class HalloweenTicketRequestDTO
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Costume { get; set; } // "Yes", "No", "Maybe"

        [Required]
        [Range(1, 10)]
        public int NumberOfTickets { get; set; } = 1;

        public List<string> GuestNames { get; set; } = new List<string>();

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public IFormFile PaymentProof { get; set; }
    }
}
