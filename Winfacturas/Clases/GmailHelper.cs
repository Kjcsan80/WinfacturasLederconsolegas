

using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
namespace Winfacturas.Clases
{

    //public class GmailHelper
    //{
    //    public static async Task SendBatchResponseViaGmailAsync(string respuestaBatch)
    //    {
    //        try
    //        {
    //            string smtpHost = ConfigurationManager.AppSettings["SmtpHost"]; 
    //            int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
    //            string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];         // tu Gmail
    //            string smtpPassword = ConfigurationManager.AppSettings["SmtpPassword"];         // contraseña de aplicación
    //            string fromEmail = ConfigurationManager.AppSettings["FromEmail"];
    //            string toEmail = ConfigurationManager.AppSettings["ToEmail"];
    //            string subject = "Respuesta Batch SAP B1";


    //            using (var client = new SmtpClient(smtpHost, smtpPort))
    //            {
    //                client.EnableSsl = true;
    //                client.UseDefaultCredentials = false;
    //                client.Credentials = new NetworkCredential(smtpUser, smtpPassword);

    //                var mail = new MailMessage(fromEmail, toEmail);
    //                mail.Subject = subject;
    //                mail.Body = "Se adjunta la respuesta de novedades del batch de SAP B1.";
    //                mail.IsBodyHtml = false;

    //                // Adjuntar JSON en memoria
    //                byte[] bytes = Encoding.UTF8.GetBytes(respuestaBatch);
    //                using (var stream = new MemoryStream(bytes))
    //                {
    //                    var attachment = new Attachment(stream, "RespuestaBatch.json", "application/json");
    //                    mail.Attachments.Add(attachment);

    //                    await client.SendMailAsync(mail);
    //                    Console.WriteLine("✅ Correo enviado correctamente via Gmail");
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine("❌ Error al enviar correo: " + ex.Message);
    //        }
    //    }
    //}



    public  class GmailHelper
    {
        public static async Task SendBatchResponseViaGmailAsync(string respuestaBatch)
        {
            string logPath = @"C:\Logs\EmailBatch.log";

            try
            {
                // 1️⃣ Leer configuración
              string smtpHost = ConfigurationManager.AppSettings["SmtpHost"];
                int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
                string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
                string smtpPassword = ConfigurationManager.AppSettings["SmtpPassword"]; // contraseña de aplicación
                string fromEmail = ConfigurationManager.AppSettings["FromEmail"];
                string toEmail = ConfigurationManager.AppSettings["ToEmail"];
                string subject = "Respuesta Batch SAP B1";

                // 2️⃣ Configurar cliente SMTP
                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpUser, smtpPassword);

                    // 3️⃣ Construir correo
                    using (var mail = new MailMessage())
                    {
                        mail.From = new MailAddress(fromEmail);
                        mail.To.Add(toEmail);
                        mail.Subject = subject;
                        mail.Body = "Se adjunta la respuesta de novedades del batch de SAP B1.";
                        mail.IsBodyHtml = false;

                        // 4️⃣ Adjuntar JSON en memoria
                        byte[] bytes = Encoding.UTF8.GetBytes(respuestaBatch);
                        using (var stream = new MemoryStream(bytes))
                        {
                            var attachment = new Attachment(stream, "RespuestaBatch.json", "application/json");
                            mail.Attachments.Add(attachment);

                            await client.SendMailAsync(mail);

                            string mensaje = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} ✅ Correo enviado correctamente a {toEmail}";
                            EscribirLog(logPath, mensaje);
                            Console.WriteLine(mensaje);
                        }
                    }
                }
            }
            catch (SmtpException smtpEx)
            {
                string mensaje = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} ❌ Error SMTP: {smtpEx.Message}";
                EscribirLog(logPath, mensaje);
                Console.WriteLine(mensaje);
            }
            catch (Exception ex)
            {
                string mensaje = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} ❌ Error general: {ex.Message}";
                EscribirLog(logPath, mensaje);
                Console.WriteLine(mensaje);
            }
        }

        private static void EscribirLog(string ruta, string mensaje)
        {
            try
            {
                string carpeta = Path.GetDirectoryName(ruta);
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                File.AppendAllText(ruta, mensaje + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ No se pudo escribir el log: {ex.Message}");
            }
        }
    }




}
