using Chatter.Domain.Domains;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using Org.BouncyCastle.Crypto.Macs;

namespace Chatter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> SendEmailAsync(string from, string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("App Name", from));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;
            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var client = new SmtpClient();
            try
            {
                // Connect to SMTP server
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("fdevelopment180@gmail.com", "xhymeoikedqjsydw");

                await client.SendAsync(message);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }

            return Ok(message);
        }
        [HttpGet]
            public async Task<IActionResult> ReceiveEmailsAsync()
            {
                var emails = new List<EmailDto>();

                using var client = new ImapClient();
                await client.ConnectAsync("imap.gmail.com", 993, true);
                await client.AuthenticateAsync("fdevelopment180@gmail.com", "xhymeoikedqjsydw");

                     

                // Open inbox
                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                Console.WriteLine($"Total messages: {inbox.Count}");

                for (int i = 0; i < inbox.Count; i++)
                {
                var message = await inbox.GetMessageAsync(i);

                emails.Add(new EmailDto
                {
                    From = string.Join(", ", message.From.Select(f => f.ToString())),
                    To = string.Join(", ", message.To.Select(t => t.ToString())),
                    Subject = message.Subject,
                    Date = message.Date,
                    Body = message.HtmlBody // or message.HtmlBody
                });

                Console.WriteLine($"From: {message.From}, Subject: {message.Subject}");
            }

                await client.DisconnectAsync(true);

                return Ok(emails);
            }
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetSentEmailsAsync([FromRoute]int id)
        {
            var sentEmails = new List<MimeMessage>();

            using var client = new ImapClient();
            await client.ConnectAsync("imap.gmail.com", 993, true);
            await client.AuthenticateAsync("fdevelopment180@gmail.com", "xhymeoikedqjsydw");

            // Sent folder names vary by provider
            var sent = client.GetFolder(SpecialFolder.Sent);
            await sent.OpenAsync(FolderAccess.ReadOnly);

            for (int i = 0; i < sent.Count; i++)
            {
                var message = await sent.GetMessageAsync(i);
                sentEmails.Add(message);

                Console.WriteLine($"To: {message.To}, Subject: {message.Subject}");
            }

            await client.DisconnectAsync(true);

            return Ok(sentEmails);
        }





    }

   
}
