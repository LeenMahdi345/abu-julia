using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;
namespace Uni.PL.Utility;
public class EmailSender : IEmailSender
    {
    public Task SendEmailAsync(string email, string subject, string message)
        {

        var client = new SmtpClient("smtp.gmail.com", 587)
            {
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential("fryaljaber12@gmail.com", "esod grpf qesz zpwy"),
            EnableSsl = true
            };

        return client.SendMailAsync(
            new MailMessage(
                from: "fryaljaber12@gmail.com",
                to: email,
                subject,
                message
            )
                {
                IsBodyHtml = true
                }
            );
        }
    }


