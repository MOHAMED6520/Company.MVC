using System.Net;
using System.Net.Mail;

namespace Company.MVC.PL.Dtos
{
    public static class EmailSettings
    {
        public static bool SendEmail (Email email)
        {
            //smtpclient
            try
            {
                var client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("mohamedhf652@gmail.com", "hqoajkcfdvqjugnj");
                client.Send("mohamedhf652@gmail.com", email.To, email.Subject, email.Body); //send
                return true;
            }catch(Exception)
            {
                return false;
            }
         

        }
    }
}
