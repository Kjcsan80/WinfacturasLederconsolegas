using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using System.Collections.Generic;
using System;
using System.Configuration;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public static class EmailService
    {
        private static readonly string LogPath = @"C:\Logs\EmailService.log";

        public static async Task SendEmailAsync(
            string to,
            string subject,
            string body,
            IEnumerable<EmailAttachment> attachments = null)
        {
            try
            {
                string host = ConfigurationManager.AppSettings["SmtpHost"];
                int port = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
                string user = ConfigurationManager.AppSettings["SmtpUser"];
                string pass = ConfigurationManager.AppSettings["SmtpPassword"];
                string from = ConfigurationManager.AppSettings["FromEmail"];

                

              



                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("", from));

         
                message.Subject = subject;

                var builder = new BodyBuilder { TextBody = body };

                foreach (var mail in to.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    message.To.Add(new MailboxAddress("", mail.Trim()));
                }

                // Adjuntos
                if (attachments != null)
                {
                    foreach (var att in attachments)
                    {
                        builder.Attachments.Add(
                            att.FileName,
                            att.Data,
                            new ContentType(att.ContentType, att.ContentSubtype)
                        );
                    }
                }

                message.Body = builder.ToMessageBody();

                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    client.CheckCertificateRevocation = false;

                    await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(user, pass);

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                Log($"✅ Email enviado a {to} - Asunto: {subject}");
            }
            catch (Exception ex)
            {
                Log($"❌ Error enviando correo: {ex.Message}");
                throw;
            }
        }

        private static void Log(string msg)
        {
            try
            {
                string folder = Path.GetDirectoryName(LogPath);
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {msg}{Environment.NewLine}");
            }
            catch { }
        }
    }

    // Clase para adjuntos
    public class EmailAttachment
    {
        public string FileName { get; set; }
        public byte[] Data { get; set; }
        public string ContentType { get; set; } = "application";
        public string ContentSubtype { get; set; } = "octet-stream";
    }
}
