using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace LeaveSell.BusinessClass
{
    public class EmailClass
    {
        public string mailservername { get; set; }
        public string fromEmail { get; set; }

        public string mailToUser { get; set; }

        public string mailToPayroll{ get; set; }
        public string mailSubject { get; set; }

        public string attachment { get; set; }

        public string mailBody { get; set; }


        public void SendMail()
        {


            SmtpClient smtp = new SmtpClient();
            smtp.Host = mailservername;

            MailMessage mail = new MailMessage();

            MailAddress from_email = new MailAddress(fromEmail);
            mail.From = from_email;



            if (!string.IsNullOrEmpty(mailToUser))
            {
                mail.To.Add(new MailAddress(mailToUser));
            }

            if (!string.IsNullOrEmpty(mailToPayroll))
            {
                mail.To.Add(new MailAddress(mailToPayroll));
            }

            if (!string.IsNullOrEmpty(attachment))
            {
                mail.Attachments.Add(new Attachment(attachment));
            }


            mail.Subject = mailSubject;

            mail.IsBodyHtml = true;

            mail.Body = mailBody;

            smtp.Send(mail);
            mail.Dispose();

        }


    }
}