// Services/HalloweenEmailService.cs
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Backend.Models.Entities;
using System.Collections.Generic;
using System.IO;
using System;

namespace Backend.Service
{
    public class HalloweenEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly IConfiguration _configuration;
        private readonly ILogger<HalloweenEmailService> _logger;

        public HalloweenEmailService(IConfiguration configuration, ILogger<HalloweenEmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>()
                ?? throw new InvalidOperationException("EmailSettings configuration is missing or invalid.");

            _logger.LogInformation("Email Service Initialized. SMTP: {SmtpServer}:{SmtpPort}, From: {SenderEmail}",
                _emailSettings.SmtpServer, _emailSettings.SmtpPort, _emailSettings.SenderEmail);
        }

        // 🎃 REGISTRATION CONFIRMATION EMAIL
        public async Task<bool> SendRegistrationConfirmationAsync(HalloweenTicket ticket)
        {
            try
            {
                var eventName = _configuration["AppSettings:EventName"] ?? "Spooky Halloween Party 2024";
                var eventDate = _configuration["AppSettings:EventDate"] ?? "October 31, 2024";
                var eventLocation = _configuration["AppSettings:EventLocation"] ?? "Haunted Mansion";

                var subject = $"🎃 You’re Registered for the {eventName} – Pending Verification";
                var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Arial', sans-serif; background-color: #F0F0F0; color: #333; margin: 0; padding: 20px; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: #FFFFFF; border-radius: 10px; overflow: hidden; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: linear-gradient(135deg, #ff6a00 0%, #ff3d00 100%); padding: 30px; text-align: center; color: white; }}
                        .content {{ padding: 30px; color: #333; }}
                        .ticket-info {{ background: #F8F8F8; padding: 20px; border-radius: 10px; border-left: 4px solid #ff6a00; margin: 20px 0; color: #333; }}
                        .footer {{ background: #E0E0E0; padding: 20px; text-align: center; color: #666; }}
                        h1 {{ margin: 0; color: white; }}
                        h2 {{ color: #ff6a00; }}
                        h3 {{ color: #333; }}
                        .ticket-info strong {{ color: #ff3d00; }}
                        .status {{ color: #ffa500; font-weight: bold; }}
                        @media (max-width: 600px) {{
                            .container {{ width: 100%; padding: 10px; }}
                            .header, .footer {{ padding: 15px; }}
                            .content {{ padding: 15px; }}
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>🦇 SPOOKY HALLOWEEN PARTY 2024 🎃</h1>
                            <p style='color: white;'>WHERE SCARES MEET THRILLS!</p>
                        </div>
                        <div class='content'>
                            <h2>Hey {ticket.FullName},</h2>
                            <p>Thank you for registering for <strong>{eventName}</strong>! 👻<br>
                            We’ve received your information and your registration is currently <strong>pending payment verification.</strong></p>

                            <div class='ticket-info'>
                                <h3>🧾 YOUR REGISTRATION DETAILS</h3>
                                <p><strong>Ticket Number:</strong> {ticket.TicketNumber}</p>
                                <p><strong>Name:</strong> {ticket.FullName}</p>
                                <p><strong>Costume:</strong> {ticket.CostumePreference}</p>
                                <p><strong>Number of Tickets:</strong> {ticket.NumberOfTickets}</p>
                                <p><strong>Total Amount:</strong> ${ticket.TotalAmount}</p>
                                <p><strong>Status:</strong> <span class='status'>⏳ Pending Verification</span></p>
                            </div>

                            <p>🕒 <strong>What’s Next?</strong><br>
                            Our spooky team will review your payment and confirm your ticket within 24 hours.<br>
                            Once verified, you’ll receive a confirmation email with your official E-Ticket!</p>

                            <p><strong>Event Details:</strong><br>
                            📅 {eventDate}<br>
                            📍 {eventLocation}</p>
                        </div>
                        <div class='footer'>
                            <p>© 2024 Spooky Halloween Party | Get ready for a night full of chills and thrills! 🎃</p>
                        </div>
                    </div>
                </body>
                </html>";

                await SendEmailAsync(ticket.Email, subject, body);
                _logger.LogInformation("Registration confirmation sent to {Email} for ticket {TicketNumber}",
                    ticket.Email, ticket.TicketNumber);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send registration confirmation to {Email}", ticket.Email);
                return false;
            }
        }

        // ✅ VERIFIED TICKET EMAIL
        public async Task<bool> SendVerificationConfirmationAsync(HalloweenTicket ticket, string verifiedBy)
        {
            try
            {
                var eventName = _configuration["AppSettings:EventName"] ?? "Spooky Halloween Party 2024";

                var subject = $"✅ Your Halloween Ticket Is Verified – You’re In! 🎃";
                var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Arial', sans-serif; background-color: #F0F0F0; color: #333; margin: 0; padding: 20px; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: #FFFFFF; border-radius: 10px; overflow: hidden; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: linear-gradient(135deg, #39FF14 0%, #0f9b0f 100%); padding: 30px; text-align: center; color: white; }}
                        .content {{ padding: 30px; color: #333; }}
                        .ticket {{ background: #F8F8F8; padding: 25px; border-radius: 15px; border: 2px solid #39FF14; text-align: center; margin: 20px 0; color: #333; }}
                        .footer {{ background: #E0E0E0; padding: 20px; text-align: center; color: #666; }}
                        h1 {{ margin: 0; color: white; }}
                        h2 {{ color: #333; }}
                        h3 {{ color: #0f9b0f; }}
                        .ticket strong {{ color: #333; }}
                        .verified {{ color: #39FF14; font-weight: bold; }}
                        @media (max-width: 600px) {{
                            .container {{ width: 100%; padding: 10px; }}
                            .header, .footer {{ padding: 15px; }}
                            .content {{ padding: 15px; }}
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>🎉 TICKET VERIFIED! 🎉</h1>
                            <p style='color: white;'>YOU'RE OFFICIALLY INVITED TO THE SPOOKIEST NIGHT OF THE YEAR!</p>
                        </div>
                        <div class='content'>
                            <h2>Congratulations {ticket.FullName}! 🕷️</h2>
                            <p>Your Halloween ticket has been <span class='verified'>officially verified</span>!<br>
                            You’re all set to join the fun — no tricks, just treats! 🍬</p>

                            <div class='ticket'>
                                <h3>🎫 YOUR E-TICKET</h3>
                                <h1 style='color: #39FF14;'>{ticket.TicketNumber}</h1>
                                <p><strong>Name:</strong> {ticket.FullName}</p>
                                <p><strong>Tickets:</strong> {ticket.NumberOfTickets}</p>
                                <p><strong>Verified By:</strong> {verifiedBy}</p>
                                <p class='verified'>✅ ENTRY APPROVED</p>
                            </div>

                            <p><strong>Reminder:</strong> Bring this ticket (printed or digital) to enter the venue.<br>
                            Don’t forget your best costume — surprises await! 🦇</p>

                            <p>We can’t wait to see you at <strong>{eventName}</strong>.<br>Let the night begin! 👻</p>
                        </div>
                        <div class='footer'>
                            <p>© 2024 Spooky Halloween Party | See you in the shadows... 🌑</p>
                        </div>
                    </div>
                </body>
                </html>";

                await SendEmailAsync(ticket.Email, subject, body);
                _logger.LogInformation("Verification confirmation sent to {Email} for ticket {TicketNumber}",
                    ticket.Email, ticket.TicketNumber);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send verification confirmation to {Email}", ticket.Email);
                return false;
            }
        }

        // 🧛 ADMIN NOTIFICATION EMAIL
        public async Task<bool> SendAdminNotificationAsync(HalloweenTicket ticket, byte[] paymentProof = null)
        {
            try
            {
                var adminEmail = _configuration["AppSettings:AdminEmail"] ?? "admin@halloweenparty.com";
                var eventName = _configuration["AppSettings:EventName"] ?? "Spooky Halloween Party 2024";

                var subject = $"🦇 New Halloween Registration: {ticket.FullName}";
                var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Arial', sans-serif; background-color: #F0F0F0; color: #333; margin: 0; padding: 20px; }}
                        .container {{ max-width: 600px; margin: 0 auto; background: #FFFFFF; border-radius: 10px; overflow: hidden; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                        .header {{ background: #ff6a00; padding: 20px; text-align: center; color: white; }}
                        .content {{ padding: 20px; color: #333; }}
                        .ticket-info {{ background: #F8F8F8; padding: 15px; margin: 10px 0; border-radius: 5px; color: #333; }}
                        .ticket-info strong {{ color: #ff6a00; }}
                        h2 {{ margin: 0; color: white; }}
                        @media (max-width: 600px) {{
                            .container {{ width: 100%; padding: 10px; }}
                            .header, .footer {{ padding: 15px; }}
                            .content {{ padding: 15px; }}
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h2>🎃 NEW HALLOWEEN REGISTRATION ALERT 🎃</h2>
                        </div>
                        <div class='content'>
                            <p>A new participant has registered for <strong>{eventName}</strong>.</p>
                            <div class='ticket-info'>
                                <p><strong>Ticket:</strong> {ticket.TicketNumber}</p>
                                <p><strong>Name:</strong> {ticket.FullName}</p>
                                <p><strong>Email:</strong> {ticket.Email}</p>
                                <p><strong>Phone:</strong> {ticket.PhoneNumber}</p>
                                <p><strong>Costume:</strong> {ticket.CostumePreference}</p>
                                <p><strong>Tickets:</strong> {ticket.NumberOfTickets}</p>
                                <p><strong>Payment Method:</strong> {ticket.PaymentMethod}</p>
                                <p><strong>Total Amount:</strong> ${ticket.TotalAmount}</p>
                            </div>
                            <p>🧾 Please verify this registration in the admin panel to confirm payment and issue the ticket.</p>
                            {(paymentProof != null ? "<p><strong>Note:</strong> Payment proof is attached to this email.</p>" : "<p><strong>Note:</strong> No payment proof attached.</p>")}
                        </div>
                    </div>
                </body>
                </html>";

                await SendEmailWithAttachmentAsync(adminEmail, subject, body, paymentProof, ticket.TicketNumber);

                _logger.LogInformation("Admin notification sent for ticket {TicketNumber}", ticket.TicketNumber);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send admin notification for ticket {TicketNumber}", ticket.TicketNumber);
                return false;
            }
        }

        // ✉️ GENERIC EMAIL SENDER (No attachments)
        private async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = builder.ToMessageBody();

            await SendInternalAsync(message);
        }

        // ✉️ EMAIL SENDER with Optional Attachment
        private async Task SendEmailWithAttachmentAsync(string to, string subject, string htmlBody, byte[] attachmentBytes, string ticketNumber)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            email.To.Add(new MailboxAddress("Admin", to));
            email.Subject = subject;

            var multipart = new Multipart("mixed");
            multipart.Add(new TextPart("html") { Text = htmlBody });

            if (attachmentBytes != null && attachmentBytes.Length > 0)
            {
                var attachment = new MimePart("image", "jpeg")
                {
                    Content = new MimeContent(new MemoryStream(attachmentBytes)),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = $"payment_{ticketNumber}.jpg"
                };
                multipart.Add(attachment);
            }

            email.Body = multipart;

            await SendInternalAsync(email);
        }

        // ⚙️ CORE SMTP SENDING LOGIC
        private async Task SendInternalAsync(MimeMessage message)
        {
            using var client = new SmtpClient();
            client.Timeout = 30000; // 30 seconds timeout

            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }

    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
    }
}