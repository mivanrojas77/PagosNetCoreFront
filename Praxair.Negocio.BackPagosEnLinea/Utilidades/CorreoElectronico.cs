using System.Net;
using System.Net.Mail;
using System.Text;
using EmailSender;

namespace Praxair.Negocio.BackPagosEnLinea.Utilidades
{
    class CorreoElectronico
    {
        private static string _host = "";
        private static int _port = -1;
        private static bool _ssl = false;
        private static string _usu = "";
        private static string _pas = "";

        private static void ValoresCorreoElectronico() {
            _host = System.Configuration.ConfigurationManager.AppSettings["002"];
            _port = int.Parse( System.Configuration.ConfigurationManager.AppSettings["003"]);
            _usu = System.Configuration.ConfigurationManager.AppSettings["004"];
            _pas = System.Configuration.ConfigurationManager.AppSettings["005"];
            _ssl = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["006"]);

        }

        public static bool EnvioMail(string correo, string asunto, string link) {
            bool salida = false;
            ValoresCorreoElectronico();
            MailMessage email = new MailMessage();
            try
            {
//                SmtpMail oMail = new SmtpMail("TryIt");

//                // Your Offic 365 email address
//                oMail.From = _usu;
//                // Set recipient email address
//                oMail.To = correo;

//                // Set email subject
//                oMail.Subject = asunto;
//                // Set email body
//                oMail.TextBody = @"Por favor no conteste este correo.

//De click sobre el siguiente link para poder cambia la contraseña: " + link + @".

//Muchas gracias";

//                // Your Office 365 SMTP server address,
//                // You should get it from outlook web access.
//                SmtpServer oServer = new SmtpServer(_host);

//                // user authentication should use your
//                // email address as the user name.
//                oServer.User = _usu;
//                oServer.Password = _pas;

//                // Set 587 port
//                oServer.Port = _port;

//                // detect SSL/TLS connection automatically
//                oServer.ConnectType = SmtpConnectType.ConnectSSLAuto;

//                Console.WriteLine("start to send email over SSL...");

//                EASendMail.SmtpClient oSmtp = new EASendMail.SmtpClient();
//                oSmtp.SendMail(oServer, oMail);

//                Console.WriteLine("email was sent successfully!");

                salida = true;
            }
            catch (Exception ep)
            {
                Console.WriteLine("failed to send email with the following error:");
                Console.WriteLine(ep.Message);
                salida = false;
            }
            return salida;
        }
        public static bool EnvioCorreo(string correo, string asunto, string link)
        {
            string arroba = System.Configuration.ConfigurationManager.AppSettings["018"];
            ValoresCorreoElectronico();
            MailMessage email = new MailMessage();
            System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient(_host, _port);

            email.From = new System.Net.Mail.MailAddress(arroba);
            email.To.Add(new System.Net.Mail.MailAddress(correo));


            email.Subject = "Cambio de contraseña";
            email.Body = @"Por favor no conteste este correo.

        De click sobre el siguiente link para poder cambia la contraseña: " + link + @" .

        Muchas gracias";

            email.IsBodyHtml = false;
            smtp.EnableSsl = _ssl;
            smtp.UseDefaultCredentials = false;

            //smtp.Credentials = new NetworkCredential(_usu, _pas);
            smtp.Credentials = new NetworkCredential(arroba, _pas);

            try
            {
                smtp.Send(email);
                email.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }
        }


        public static bool SendEmail(string correo, string asunto, string link)
        {
            bool salida = false;
            Dalc.EnvioCorreo oCorreo = new Dalc.EnvioCorreo();
            try {
                string arroba = System.Configuration.ConfigurationManager.AppSettings["018"];
                ValoresCorreoElectronico();
                //Send teh High priority Email  
                EmailManager mailMan = new EmailManager(_host);

                EmailSendConfigure myConfig = new EmailSendConfigure();
                // replace with your email userName  
                myConfig.ClientCredentialUserName = _usu;
                myConfig.ClientCredentialPassword = _pas;
                myConfig.TOs = new string[] { correo };
                myConfig.CCs = new string[] { };
                myConfig.From = _usu;
                myConfig.FromDisplayName = "Sistemas";
                myConfig.Priority = System.Net.Mail.MailPriority.Normal;
                myConfig.Subject = asunto;

                EmailContent myContent = new EmailContent();
                myContent.Content = @"Por favor no conteste este correo.

        De click sobre el siguiente link para poder cambia la contraseña: " + link + @".

        Muchas gracias";

                salida = oCorreo.AdicionarRegistro("PAGOELECTRONICO", 99, correo, myContent.Content, "Gestión de contraseña");

                //mailMan.SendMail(myConfig, myContent);
                return salida;
            }
            catch(Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }

        }

        public static string ObtenerLink(string usuario) {
            var s = new Dalc.Sesion();
            var t = usuario + ";" + s.ObtenerTokenCorreo(usuario) + ";" + DateTime.Now.TimeOfDay;

            var textPlano = Encoding.UTF8.GetBytes(t);
            string encodedText = Convert.ToBase64String(textPlano);

            return encodedText;
        } 
        
    }
}
