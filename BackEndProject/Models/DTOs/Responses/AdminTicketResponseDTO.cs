// Models/DTOs/Responses/AdminTicketResponseDTO.cs
namespace Backend.Models.DTOs.Responses
{
    public class AdminTicketResponseDTO
    {
        public string TicketNumber { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CostumePreference { get; set; }
        public int NumberOfTickets { get; set; }
        public List<string> GuestNames { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsVerified { get; set; }
        public bool Attended { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime? AttendedAt { get; set; }
    }
}