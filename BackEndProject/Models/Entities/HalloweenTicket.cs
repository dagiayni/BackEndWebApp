// Models/Entities/HalloweenTicket.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models.Entities
{
    public class HalloweenTicket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TicketNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(20)]
        public string CostumePreference { get; set; } // "Yes", "No", "Maybe"

        public int NumberOfTickets { get; set; }

        // Store guest names as JSON array
        public string GuestNamesJson { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // "Telebirr", "Bank Transfer"

        // Store payment proof file path or bytes
        public byte[] PaymentProof { get; set; }
        public string PaymentProofFileName { get; set; }
        public string PaymentProofContentType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TicketPrice { get; set; } = 0; // Could be dynamic pricing

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public bool IsVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public bool Attended { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedAt { get; set; }
        public DateTime? AttendedAt { get; set; }

        // Helper properties (not mapped to database)
        [NotMapped]
        public List<string> GuestNames 
        { 
            get => string.IsNullOrEmpty(GuestNamesJson) 
                ? new List<string>() 
                : System.Text.Json.JsonSerializer.Deserialize<List<string>>(GuestNamesJson);
            set => GuestNamesJson = System.Text.Json.JsonSerializer.Serialize(value);
        }
    }
}