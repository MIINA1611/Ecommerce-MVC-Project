using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using SendGrid.Helpers.Mail;
using SendGrid;

namespace myShop.Infurastructure.Repository.Implementation
{
    public class EmailSender : IEmailSender
    {
        private readonly string apiKey = " ";

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var client = new SendGridClient(apiKey);

            // الإيميل اللي عملتله Verify في SendGrid
            var from = new EmailAddress("example@gmail.com", "MultiStation Shop");

            var to = new EmailAddress(email);
            var msg = MailHelper.CreateSingleEmail(from, to, subject, htmlMessage, htmlMessage);

            var response = await client.SendEmailAsync(msg);
        }
    }
}
