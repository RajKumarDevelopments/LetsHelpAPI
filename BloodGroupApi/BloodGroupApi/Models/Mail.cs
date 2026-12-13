using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using static BloodGroupApi.Models.Models;

namespace BloodGroupApi.Models
{
    public class Mail
    {

        #region declarations -- Shekar
        StringBuilder sbDesignAdmin = new StringBuilder();
        StringBuilder sbDesign = new StringBuilder();
        StringBuilder maildesignPart1 = new StringBuilder();
        StringBuilder maildesignPart2 = new StringBuilder();
        Database db = new Database();
        Exceptions exp = new Exceptions();
        //YKLABS_XmlProviders xml = new YKLABS_XmlProviders();
        DataSet ds = new DataSet();
        string MSG = "";
        #endregion

        public void saveExceptions(string ex, string UserID, string source)
        {
            db.GetDataWithThreeParameters(SPS.BG_Webapi_Exceptions.ToString(), UserID, ex, source);
            //mail.MailForExceptions(ex);
        }

        #region  EnquiryMailTo_BloodCustomer5 -- Deeksha,Amrutha 
        public dynamic EnquiryMailTo_BloodCustomer5(string Email)
        {
            try
            {
                List<EnquiryInfo> Ticket = new JavaScriptSerializer().Deserialize<List<EnquiryInfo>>(Email);
                string str = Ticket[0].FarmerName;
                char[] a = str.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                string CustomerName = new string(a);
                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">A new enquiry has been submitted through the portal with the following details:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Name", Ticket[0].FullName),
                        new KeyValuePair<string, string>("Email", Ticket[0].Address),
                        new KeyValuePair<string, string>("Comments", Ticket[0].Comments)
                    };
                    sbContent.Append(BuildDataTable(items));

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Enquiry Details");
                    var subject = "Enquiry Details";
                    var Mail = SendMail2(Ticket[0].Email, bodyHtml, subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                //exp.ExceptionHandler(ex);
                throw ex;
            }
        }

        #endregion


        #region Send Mail Dynamic
        public string SendMail2(string Email, string sbDesign, string subject)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();

                if (listsmtpdetails == null || listsmtpdetails.Count == 0)
                {
                    throw new Exception("SMTP details not found.");
                }

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(
                        listsmtpdetails[0].fromaddress,
                        "Let's Help",
                        Encoding.UTF8
                    );

                    // TO → Admin (Required)
                    if (!string.IsNullOrWhiteSpace(listsmtpdetails[0].ToAddress))
                    {
                        mail.To.Add(listsmtpdetails[0].ToAddress);
                    }
                    else
                    {
                        throw new Exception("Admin email (ToAddress) is missing in MailDetails table.");
                    }

                    //// CC → User (Optional)
                    //if (!string.IsNullOrWhiteSpace(Email) &&
                    //    !Email.Equals("undefined", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    mail.CC.Add(Email);
                    //}

                    // BCC (Optional)
                    if (!string.IsNullOrWhiteSpace(listsmtpdetails[0].BccAddress))
                    {
                        mail.Bcc.Add(listsmtpdetails[0].BccAddress);
                    }

                    mail.Subject = subject;
                    mail.Body = sbDesign;
                    mail.IsBodyHtml = true;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.Priority = MailPriority.High;

                    using (SmtpClient smtp = new SmtpClient())
                    {
                        smtp.Host = listsmtpdetails[0].host;
                        smtp.Port = listsmtpdetails[0].port;
                        smtp.EnableSsl = (bool)listsmtpdetails[0].enableSsl;
                        smtp.UseDefaultCredentials = false;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.Credentials = new NetworkCredential(
                            listsmtpdetails[0].fromaddress,
                            listsmtpdetails[0].frompassword
                        );

                        smtp.Send(mail);
                    }
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        #endregion


        #region Send mail2 ----Amrutha/Upendra
        public string SendMailAccepted(string Email, string CreatedByEmail, string sbDesign, string subject)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(
                    listsmtpdetails[0].fromaddress,
                    "Let's Help",
                    Encoding.UTF8
                );
                mail.To.Add(CreatedByEmail);
                if (!string.IsNullOrEmpty(Email) && Email != "undefined")
                {
                    mail.CC.Add(Email);
                }



                mail.Subject = subject;
                mail.IsBodyHtml = true;
                mail.Body = sbDesign;
                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;

                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;

                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                    listsmtpdetails[0].fromaddress,
                    listsmtpdetails[0].frompassword
                );

                smtp.EnableSsl = true;
                smtp.Send(mail);

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Send mail  --deeksha,Amrutha
        public string SendMail(string EmailId, string sbDesign, string subject)
        {
            try
            {

                List<SmtpDetails> listsmtpdetails = new List<SmtpDetails>();
                listsmtpdetails = GetMailsmtpdetails();
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(listsmtpdetails[0].fromaddress, "Let's Help", System.Text.Encoding.UTF8);

                if (!string.IsNullOrEmpty(EmailId) && EmailId != "undefined")
                {
                    mail.To.Add(EmailId);
                }


                mail.IsBodyHtml = true;
                mail.Subject = subject;
                Label body = new Label();
                body.Text = sbDesign.ToString();
                mail.Body = body.Text;

                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;
                NetworkCredential credentials = new NetworkCredential();
                smtp.UseDefaultCredentials = true;


                string password = listsmtpdetails[0].frompassword;

                smtp.Credentials = new NetworkCredential(listsmtpdetails[0].fromaddress, listsmtpdetails[0].frompassword);


                smtp.EnableSsl = true;
                smtp.Send(mail);
                return "SUCCESS";


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region Send mail3  -- upendra
        public string SendMail3(string EmailId1, string EmailId2, string sbDesign, string subject)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = new List<SmtpDetails>();
                listsmtpdetails = GetMailsmtpdetails();

                MailMessage mail = new MailMessage();

                // FROM (must match SMTP authenticated user)
                mail.From = new MailAddress(listsmtpdetails[0].fromaddress, "Let's Help", System.Text.Encoding.UTF8);

                // TO Email
                if (!string.IsNullOrEmpty(EmailId1) && EmailId1 != "undefined")
                {
                    mail.To.Add(new MailAddress(EmailId1));
                }
                // CC as fromaddress itself
                mail.CC.Add(new MailAddress(EmailId2));
                mail.IsBodyHtml = true;
                mail.Subject = subject;
                mail.Body = sbDesign.ToString();
                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;

                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(listsmtpdetails[0].fromaddress, listsmtpdetails[0].frompassword);
                smtp.EnableSsl = true;

                smtp.Send(mail);

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region Send mail4  -- upendra
        public string SendMail4(string EmailId1, string EmailId2, string sbDesign, string subject, string attachmentPath = null)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();

                using (MailMessage mail = new MailMessage())
                {
                    // FROM (must match SMTP authenticated user)
                    mail.From = new MailAddress(listsmtpdetails[0].fromaddress, "Let's Help", System.Text.Encoding.UTF8);


                    if (!string.IsNullOrEmpty(EmailId1) && EmailId1 != "undefined")
                    {

                        mail.To.Add(new MailAddress(EmailId1));
                    }
                    else
                    {

                        var adminEmail = listsmtpdetails[0].ToAddress?.Trim();

                        if (!string.IsNullOrWhiteSpace(adminEmail) && adminEmail.Contains("@"))
                        {
                            mail.To.Add(new MailAddress(adminEmail));
                        }
                        else
                        {
                            throw new Exception("Invalid Admin Email configured in DB");
                        }

                    }


                    // CC
                    if (!string.IsNullOrEmpty(EmailId2))
                    {
                        var userEmail = EmailId2?.Trim();

                        if (!string.IsNullOrWhiteSpace(userEmail) &&
                            userEmail != "undefined" &&
                            userEmail.Contains("@"))
                        {
                            mail.CC.Add(new MailAddress(userEmail));
                        }

                    }

                    mail.IsBodyHtml = true;
                    mail.Subject = subject;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.Priority = MailPriority.High;

                    // Handle attachment (both embed + attach)
                    if (!string.IsNullOrEmpty(attachmentPath))
                    {
                        try
                        {
                            using (var client = new WebClient())
                            {
                                byte[] fileData = client.DownloadData(attachmentPath);
                                var stream = new MemoryStream(fileData);
                                string fileName = Path.GetFileName(attachmentPath);

                                // 1️⃣ Add as attachment
                                mail.Attachments.Add(new Attachment(new MemoryStream(fileData), fileName));
                            }
                        }
                        catch (Exception ex)
                        {
                            sbDesign += $"<p style='color:red'>[Image could not be loaded: {ex.Message}]</p>";
                        }
                    }

                    // Append signature
                    if (!sbDesign.Contains("Let's Help Foundation"))
                    {
                        sbDesign += GetEmailFooter();
                    }

                    mail.Body = sbDesign;

                    using (SmtpClient smtp = new SmtpClient(listsmtpdetails[1].host))
                    {
                        smtp.Port = listsmtpdetails[1].port;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(listsmtpdetails[1].fromaddress, listsmtpdetails[1].frompassword);
                        smtp.EnableSsl = true;

                        smtp.Send(mail);
                    }
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw new Exception("Mail sending failed: " + ex.Message, ex);
            }
        }
        #endregion


        #region SendMail23 --manohar
        public string SendMail23(string EmailId, string sbDesign, string subject)
        {
            try
            {

                List<SmtpDetails> listsmtpdetails = new List<SmtpDetails>();
                listsmtpdetails = GetMailsmtpdetails();
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(listsmtpdetails[0].fromaddress, "Let's Help", System.Text.Encoding.UTF8);
                //  mail.CC.Add("suraj.t@gagriglobal.com");
                mail.To.Add("suraj.t@gagriglobal.com");



                mail.IsBodyHtml = true;
                mail.Subject = subject;
                Label body = new Label();
                body.Text = sbDesign.ToString();
                mail.Body = body.Text;

                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;
                NetworkCredential credentials = new NetworkCredential();
                smtp.UseDefaultCredentials = true;


                string password = listsmtpdetails[0].frompassword;
                smtp.Credentials = new System.Net.NetworkCredential(listsmtpdetails[0].fromaddress, password);
                smtp.EnableSsl = true;
                smtp.Send(mail);


                return "SUCCESS";


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region Send OTP to mail when login      -- Suresh
        public string SendOTPtoMail(string EmailId, string Content)
        {
            try
            {
                var subject = "Login OTP";
                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">Please use the verification details below to log in to your account:</p>");
                sbContent.Append($"<div style=\"margin: 20px 0; padding: 16px; background-color: #fdf2f8; border: 1px solid #fbcfe8; border-radius: 6px; font-size: 16px; font-weight: 600; color: #d7127b; text-align: center;\">{Content}</div>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 13px; color: #6b7280;\">Please do not share this information with anyone. If you did not request this code, please ignore this email.</p>");

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Login Verification");
                SendMail2(EmailId, bodyHtml, subject);
                sbDesign.Clear();
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region GetMailsmtpdetails--->manohar db
        public dynamic GetMailsmtpdetails()
        {
            try
            {
                List<SmtpDetails> Dashboard = new List<SmtpDetails>();
                ds = db.GetData(SPS.GetSmtpDetails.ToString());
                bool checkdata = db.CheckDatainDS(ds, 0);
                if (checkdata == true)
                {
                    Dashboard = ds.Tables[0].AsEnumerable().Select(A => new SmtpDetails()
                    {
                        Id = A.Field<Int32?>("Id") + 0,
                        host = A.Field<string>("host") + "",
                        fromaddress = A.Field<string>("fromaddress") + "",
                        frompassword = A.Field<string>("frompassword") + "",
                        ToAddress = A.Field<string>("ToAddress") + "",
                        BccAddress = A.Field<string>("BccAddress") + "",
                        enableSsl = A.Field<Boolean?>("enableSsl") ?? null,
                        port = A.Field<int>("port") + 0,

                    }).ToList();
                }
                return Dashboard;
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);

                return " ";
            }
        }
        #endregion


        public class PasswordEncryption
        {
            public static string HashPassword(string password)
            {
                byte[] salt;
                byte[] buffer2;
                if (password == null)
                {
                    throw new ArgumentNullException("password");
                }
                using (SHA256Managed managed = new SHA256Managed())
                {
                    salt = managed.ComputeHash(Encoding.UTF8.GetBytes("salt"));
                    buffer2 = managed.ComputeHash(Encoding.UTF8.GetBytes(password));
                }
                byte[] dst = new byte[salt.Length + buffer2.Length];
                Buffer.BlockCopy(salt, 0, dst, 0, salt.Length);
                Buffer.BlockCopy(buffer2, 0, dst, salt.Length, buffer2.Length);
                return Convert.ToBase64String(dst);
            }



        }

        #region Send mail1 -- Amrutha 19/12/2025
        public string SendMail1CCC(string Email, string sbDesign, string Subject)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                var smtpDetails = listsmtpdetails[0];

                MailMessage mail = new MailMessage();

                // FROM
                mail.From = new MailAddress(
                    smtpDetails.fromaddress,
                    "Let's Help",
                    Encoding.UTF8
                );

                // ✅ TO → Admin mail (from DB)
                if (!string.IsNullOrWhiteSpace(smtpDetails.ToAddress))
                {
                    mail.To.Add(smtpDetails.ToAddress);
                }
                else
                {
                    throw new Exception("Admin email (ToAddress) is missing in MailDetails table");
                }

                // ✅ CC → Sender mail
                if (!string.IsNullOrWhiteSpace(Email) && Email != "undefined")
                {
                    mail.CC.Add(Email);
                }

                // mail.To.Add(Email);
                mail.Subject = Subject; // Set the subject of the email
                mail.IsBodyHtml = true;

                Label body = new Label();
                body.Text = sbDesign.ToString();
                mail.Body = body.Text;

                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;
                NetworkCredential credentials = new NetworkCredential();
                smtp.UseDefaultCredentials = true;

                string password = listsmtpdetails[0].frompassword;
                smtp.Credentials = new System.Net.NetworkCredential(listsmtpdetails[0].fromaddress, password);
                smtp.EnableSsl = true;
                smtp.Send(mail);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion






        #region Send mail1 -- upendra 
        public string SendMail1CCC12(string Email, string sbDesign, string Subject)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = new List<SmtpDetails>();
                listsmtpdetails = GetMailsmtpdetails();
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(listsmtpdetails[0].fromaddress, "Let's Help", System.Text.Encoding.UTF8);
                if (!string.IsNullOrEmpty(Email) && Email != "undefined")
                {
                    mail.To.Add(Email);
                }

                // mail.To.Add(Email);
                mail.Subject = Subject; // Set the subject of the email
                mail.IsBodyHtml = true;

                Label body = new Label();
                body.Text = sbDesign.ToString();
                mail.Body = body.Text;

                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;
                NetworkCredential credentials = new NetworkCredential();
                smtp.UseDefaultCredentials = true;

                string password = listsmtpdetails[0].frompassword;
                smtp.Credentials = new System.Net.NetworkCredential(listsmtpdetails[0].fromaddress, password);
                smtp.EnableSsl = true;
                smtp.Send(mail);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Send mail1 -- upendra 
        public string SendMail1CCC1(string Email, string sbDesign, string Subject)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = new List<SmtpDetails>();
                listsmtpdetails = GetMailsmtpdetails();
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(listsmtpdetails[0].fromaddress, "Let's Help", System.Text.Encoding.UTF8);
                if (!string.IsNullOrEmpty(Email) && Email != "undefined")
                {
                    mail.To.Add(Email);
                }

                // mail.To.Add(Email);
                mail.Subject = Subject; // Set the subject of the email
                mail.IsBodyHtml = true;

                Label body = new Label();
                body.Text = sbDesign.ToString();
                mail.Body = body.Text;

                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                smtp.Port = listsmtpdetails[0].port;
                NetworkCredential credentials = new NetworkCredential();
                smtp.UseDefaultCredentials = true;

                string password = listsmtpdetails[0].frompassword;
                smtp.Credentials = new System.Net.NetworkCredential(listsmtpdetails[0].fromaddress, password);
                smtp.EnableSsl = true;
                smtp.Send(mail);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        private void SafeLogEmail(string message)
        {
            try
            {
                string logDir = null;
                if (System.Web.Hosting.HostingEnvironment.IsHosted)
                {
                    logDir = System.Web.Hosting.HostingEnvironment.MapPath("~/");
                }
                else if (HttpContext.Current != null && HttpContext.Current.Server != null)
                {
                    logDir = HttpContext.Current.Server.MapPath("~/");
                }

                if (string.IsNullOrEmpty(logDir))
                {
                    logDir = AppDomain.CurrentDomain.BaseDirectory;
                }

                string logFile = Path.Combine(logDir, "EmailLog.txt");
                File.AppendAllText(logFile, message);
            }
            catch
            {
                // Safe logging must never throw exceptions or interrupt business flow
            }
        }

        private string GetAssetFilePath(string fileName)
        {
            try
            {
                if (System.Web.Hosting.HostingEnvironment.IsHosted)
                {
                    string path = System.Web.Hosting.HostingEnvironment.MapPath("~/Image/" + fileName);
                    if (File.Exists(path)) return path;
                }
                if (HttpContext.Current != null && HttpContext.Current.Server != null)
                {
                    string path = HttpContext.Current.Server.MapPath("~/Image/" + fileName);
                    if (File.Exists(path)) return path;
                }
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string localPath = Path.Combine(baseDir, "Image", fileName);
                if (File.Exists(localPath)) return localPath;

                string devPath = Path.Combine(@"C:\BloodDonatioProject\LetsHelpAPI\BloodGroupApi\BloodGroupApi\Image", fileName);
                if (File.Exists(devPath)) return devPath;
            }
            catch { }
            return null;
        }

        private System.Drawing.Image GetWelcomeCardAsset(string fileName)
        {
            try
            {
                // 1. Try System.Web.Hosting.HostingEnvironment.MapPath (Works when hosted on IIS / webservices virtual path)
                try
                {
                    if (System.Web.Hosting.HostingEnvironment.IsHosted)
                    {
                        string path = System.Web.Hosting.HostingEnvironment.MapPath("~/Image/" + fileName);
                        if (File.Exists(path))
                        {
                            return System.Drawing.Image.FromFile(path);
                        }
                    }
                }
                catch { }

                // 2. Try HttpContext.Current Server.MapPath
                try
                {
                    if (HttpContext.Current != null)
                    {
                        string path = HttpContext.Current.Server.MapPath("~/Image/" + fileName);
                        if (File.Exists(path))
                        {
                            return System.Drawing.Image.FromFile(path);
                        }
                    }
                }
                catch { }

                // 3. Try AppDomain BaseDirectory
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string localPath = Path.Combine(baseDir, "Image", fileName);
                if (File.Exists(localPath))
                {
                    return System.Drawing.Image.FromFile(localPath);
                }

                // 4. Try local dev workspace path
                string devPath = Path.Combine(@"C:\BloodDonatioProject\LetsHelpAPI\BloodGroupApi\BloodGroupApi\Image", fileName);
                if (File.Exists(devPath))
                {
                    return System.Drawing.Image.FromFile(devPath);
                }

                // 5. Fallback to production URL path
                string remoteUrl = "https://letshelp.in/webservices/Image/" + fileName;
                using (WebClient wc = new WebClient())
                {
                    byte[] bytes = wc.DownloadData(remoteUrl);
                    MemoryStream ms = new MemoryStream(bytes);
                    return System.Drawing.Image.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                SafeLogEmail($"[{DateTime.Now}] Error loading Welcome Card asset {fileName}: {ex.Message}\n");
                return null;
            }
        }

        public byte[] GenerateWelcomeCard(string firstName, string memberId, string regDate, string referralCode = "")
        {
            try
            {
                using (System.Drawing.Image templateImage = GetWelcomeCardAsset("WelcomeCardTemplate.jpg"))
                {
                    if (templateImage == null)
                    {
                        return null;
                    }

                    using (System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(templateImage))
                    {
                        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bitmap))
                        {
                            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                            float scale = bitmap.Width / 703.25f;

                            // 1. Font Selection (Gordita Medium -> fallback Segoe UI / Trebuchet MS / Arial)
                            System.Drawing.FontFamily greetingFamily;
                            try { greetingFamily = new System.Drawing.FontFamily("Gordita"); }
                            catch
                            {
                                try { greetingFamily = new System.Drawing.FontFamily("Segoe UI"); }
                                catch { greetingFamily = System.Drawing.FontFamily.GenericSansSerif; }
                            }

                            // Draw "Hi, I'm <FirstName>." (Font Size: 22px as specified)
                            string nameToDraw = string.IsNullOrWhiteSpace(firstName) ? "Member" : firstName.Trim();
                            string prefixText = "Hi, I'm ";
                            string suffixText = nameToDraw + ".";

                            using (System.Drawing.Font fontPrefix = new System.Drawing.Font(greetingFamily, 22f * scale, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel))
                            using (System.Drawing.Font fontSuffix = new System.Drawing.Font(greetingFamily, 22f * scale, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                            using (System.Drawing.Brush brushDark = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(17, 17, 17)))
                            using (System.Drawing.Brush brushRed = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(166, 25, 25)))
                            {
                                System.Drawing.SizeF prefixSize = g.MeasureString(prefixText, fontPrefix);
                                System.Drawing.SizeF suffixSize = g.MeasureString(suffixText, fontSuffix);
                                float totalWidth = prefixSize.Width + suffixSize.Width;

                                float startX = (bitmap.Width - totalWidth) / 2f;
                                float startY = 246f * scale;

                                g.DrawString(prefixText, fontPrefix, brushDark, startX, startY);
                                g.DrawString(suffixText, fontSuffix, brushRed, startX + prefixSize.Width - (4f * scale), startY);
                            }

                            // 2. Draw QR Code (centered inside the red box outline)
                            using (System.Drawing.Image qrImage = GetWelcomeCardAsset("app_qr_code.png"))
                            {
                                if (qrImage != null)
                                {
                                    float qrBoxX = 273.125f * scale;
                                    float qrBoxY = 528f * scale;
                                    float qrBoxW = 180f * scale;
                                    float qrBoxH = 180f * scale;

                                    g.DrawImage(qrImage, qrBoxX, qrBoxY, qrBoxW, qrBoxH);
                                }
                            }

                            // 3. Font Selection (Lato Bold -> fallback Segoe UI / Arial)
                            System.Drawing.FontFamily latoFamily;
                            try { latoFamily = new System.Drawing.FontFamily("Lato"); }
                            catch
                            {
                                try { latoFamily = new System.Drawing.FontFamily("Segoe UI"); }
                                catch { latoFamily = System.Drawing.FontFamily.GenericSansSerif; }
                            }

                            // 3. Draw Reference Code / Referral Code (Font Size: 18px, Lato Bold as specified)
                            if (!string.IsNullOrWhiteSpace(referralCode))
                            {
                                string refLabelText = "Referral Code : ";
                                string refCodeText = referralCode.Trim();

                                using (System.Drawing.Font fontRef = new System.Drawing.Font(latoFamily, 18f * scale, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                                using (System.Drawing.Brush brushDark = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(17, 17, 17)))
                                using (System.Drawing.Brush brushRed = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(166, 25, 25)))
                                {
                                    System.Drawing.SizeF refLabelSize = g.MeasureString(refLabelText, fontRef);
                                    System.Drawing.SizeF refCodeSize = g.MeasureString(refCodeText, fontRef);
                                    float refTotalWidth = refLabelSize.Width + refCodeSize.Width;

                                    float refStartX = (bitmap.Width - refTotalWidth) / 2f;
                                    float refStartY = 3180f;

                                    g.DrawString(refLabelText, fontRef, brushDark, refStartX, refStartY);
                                    g.DrawString(refCodeText, fontRef, brushRed, refStartX + refLabelSize.Width - (4f * scale), refStartY);
                                }
                            }

                            // 4. Draw Member ID and Registration Date (Font Size: 21.5px, Lato Bold as specified)
                            using (System.Drawing.Font fontIdDate = new System.Drawing.Font(latoFamily, 21.5f * scale, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
                            using (System.Drawing.Brush brushRed = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(166, 25, 25)))
                            {
                                // Draw Member ID (under "Member ID:")
                                string memberIdText = string.IsNullOrWhiteSpace(memberId) ? "LH0000011" : memberId.Trim();
                                g.DrawString(memberIdText, fontIdDate, brushRed, 181.5f * scale, 3755f);

                                // Draw Registration Date (under "Proud Member Since:")
                                string regDateText = string.IsNullOrWhiteSpace(regDate) ? DateTime.Now.ToString("dd MMMM yyyy") : regDate.Trim();
                                g.DrawString(regDateText, fontIdDate, brushRed, 436f * scale, 3755f);
                            }
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            return ms.ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SafeLogEmail($"[{DateTime.Now}] Error generating card image: {ex.Message}\n{ex.StackTrace}\n");
                return null;
            }
        }

        public byte[] GenerateLeaderIDCardFront(string fullName, string memberId, string title, string bloodGroup, string email, string phoneNo, string middleName = "", string surName = "", string firstName = "")
        {
            try
            {
                using (System.Drawing.Image templateImage = GetWelcomeCardAsset("LeaderIDCardFront.jpg"))
                {
                    if (templateImage == null)
                    {
                        return null;
                    }

                    using (System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(templateImage))
                    {
                        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bitmap))
                        {
                            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                            // 1. Font for Name (Alegreya -> fallback Times New Roman / Georgia / Segoe UI)
                            System.Drawing.Text.PrivateFontCollection pfc = null;
                            System.Drawing.FontFamily nameFamily = null;
                            try
                            {
                                string alegreyaPath = GetAssetFilePath("Alegreya.ttf");
                                if (!string.IsNullOrEmpty(alegreyaPath) && File.Exists(alegreyaPath))
                                {
                                    pfc = new System.Drawing.Text.PrivateFontCollection();
                                    pfc.AddFontFile(alegreyaPath);
                                    if (pfc.Families.Length > 0)
                                    {
                                        nameFamily = pfc.Families[0];
                                    }
                                }
                            }
                            catch { }

                            if (nameFamily == null)
                            {
                                try { nameFamily = new System.Drawing.FontFamily("Alegreya"); }
                                catch
                                {
                                    try { nameFamily = new System.Drawing.FontFamily("Times New Roman"); }
                                    catch { nameFamily = System.Drawing.FontFamily.GenericSerif; }
                                }
                            }

                            // Draw Full Name (Centered - Format: FirstName MiddleName SurName)
                            List<string> nameParts = new List<string>();
                            if (!string.IsNullOrWhiteSpace(firstName)) nameParts.Add(firstName.Trim());
                            if (!string.IsNullOrWhiteSpace(middleName)) nameParts.Add(middleName.Trim());
                            if (!string.IsNullOrWhiteSpace(surName)) nameParts.Add(surName.Trim());

                            string displayName = string.Join(" ", nameParts);
                            if (string.IsNullOrWhiteSpace(displayName))
                            {
                                displayName = string.IsNullOrWhiteSpace(fullName) ? "Leader Member" : fullName.Trim();
                            }

                            float nameFontSize = 90f;
                            using (System.Drawing.Brush nameBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(25, 25, 25)))
                            {
                                using (System.Drawing.Font testFont = new System.Drawing.Font(nameFamily, nameFontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel))
                                {
                                    System.Drawing.SizeF size = g.MeasureString(displayName, testFont);
                                    if (size.Width > 1600f)
                                    {
                                        nameFontSize = nameFontSize * (1600f / size.Width);
                                    }
                                }

                                using (System.Drawing.Font nameFont = new System.Drawing.Font(nameFamily, nameFontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel))
                                {
                                    System.Drawing.SizeF nameSize = g.MeasureString(displayName, nameFont);
                                    float nameX = (bitmap.Width - nameSize.Width) / 2f;
                                    float nameY = 1320f;
                                    g.DrawString(displayName, nameFont, nameBrush, nameX, nameY);
                                }
                            }

                            // 2. Font for Details (Times New Roman -> fallback Georgia / Segoe UI)
                            System.Drawing.FontFamily detailsFamily;
                            try { detailsFamily = new System.Drawing.FontFamily("Times New Roman"); }
                            catch
                            {
                                try { detailsFamily = new System.Drawing.FontFamily("Georgia"); }
                                catch { detailsFamily = System.Drawing.FontFamily.GenericSerif; }
                            }

                            float valX = 835f;
                            float detailsFontSize = 58f;
                            using (System.Drawing.Brush valBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(35, 35, 35)))
                            using (System.Drawing.Font valFont = new System.Drawing.Font(detailsFamily, detailsFontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel))
                            {
                                // USER ID
                                string displayUserId = string.IsNullOrWhiteSpace(memberId) ? "LHF000123" : memberId.Trim();
                                g.DrawString(displayUserId, valFont, valBrush, valX, 1538f);

                                // TITLE
                                string displayTitle = string.IsNullOrWhiteSpace(title) ? "Community Leader" : title.Trim();
                                g.DrawString(displayTitle, valFont, valBrush, valX, 1724f);

                                // BLOOD GRP
                                string displayBloodGroup = string.IsNullOrWhiteSpace(bloodGroup) ? "-" : bloodGroup.Trim();
                                g.DrawString(displayBloodGroup, valFont, valBrush, valX, 1904f);

                                // EMAIL
                                string displayEmail = string.IsNullOrWhiteSpace(email) ? "-" : email.Trim();
                                System.Drawing.SizeF emailSize = g.MeasureString(displayEmail, valFont);
                                if (emailSize.Width > 1050f)
                                {
                                    float emailFontSize = detailsFontSize * (1050f / emailSize.Width);
                                    using (System.Drawing.Font emailFont = new System.Drawing.Font(detailsFamily, emailFontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel))
                                    {
                                        g.DrawString(displayEmail, emailFont, valBrush, valX, 2085f + (detailsFontSize - emailFontSize) / 2f);
                                    }
                                }
                                else
                                {
                                    g.DrawString(displayEmail, valFont, valBrush, valX, 2085f);
                                }

                                // PHONE NO
                                string displayPhone = string.IsNullOrWhiteSpace(phoneNo) ? "-" : phoneNo.Trim();
                                if (!displayPhone.StartsWith("+") && displayPhone.Length == 10)
                                {
                                    displayPhone = "+91 " + displayPhone;
                                }
                                g.DrawString(displayPhone, valFont, valBrush, valX, 2275f);
                            }

                            if (pfc != null)
                            {
                                pfc.Dispose();
                            }
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            return ms.ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SafeLogEmail($"[{DateTime.Now}] Error generating Leader ID Card Front: {ex.Message}\n{ex.StackTrace}\n");
                return null;
            }
        }

        public byte[] GenerateLeaderIDCardBack()
        {
            try
            {
                using (System.Drawing.Image templateImage = GetWelcomeCardAsset("LeaderIDCardBack.jpg"))
                {
                    if (templateImage == null)
                    {
                        return null;
                    }

                    using (System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(templateImage))
                    {
                        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bitmap))
                        {
                            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                            using (System.Drawing.Image qrImage = GetWelcomeCardAsset("app_qr_code.png"))
                            {
                                if (qrImage != null)
                                {
                                    // Golden square frame bounds: X: 569..1432 (W: 863), Y: 1219..2077 (H: 858)
                                    int qrX = 569 + 15;
                                    int qrY = 1219 + 15;
                                    int qrW = 863 - 30;
                                    int qrH = 858 - 30;
                                    g.DrawImage(qrImage, qrX, qrY, qrW, qrH);
                                }
                            }
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            return ms.ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SafeLogEmail($"[{DateTime.Now}] Error generating Leader ID Card Back: {ex.Message}\n{ex.StackTrace}\n");
                return null;
            }
        }

        public string SendLeaderWelcomeEmail(string email, string firstName, string base64Image, out string savedImagePath, string roleId = "4", string memberId = "", string regId = "", string fullName = "", string bloodGroup = "", string phoneNumber = "", string title = "", string referralCode = "", string middleName = "", string surName = "")
        {
            savedImagePath = null;
            try
            {
                SafeLogEmail($"\n[{DateTime.Now}] Starting SendLeaderWelcomeEmail for {email} (RoleId: {roleId}, MemberId: {memberId}, ReferralCode: {referralCode})...\n");

                byte[] imageBytes = null;
                if (!string.IsNullOrEmpty(base64Image))
                {
                    string base64Data = base64Image;
                    if (base64Image.Contains(","))
                    {
                        base64Data = base64Image.Substring(base64Image.IndexOf(",") + 1);
                    }
                    imageBytes = Convert.FromBase64String(base64Data);
                    SafeLogEmail($"[{DateTime.Now}] Base64 image provided from client. Size: {imageBytes.Length} bytes.\n");
                }

                string cardMemberId = memberId;
                if (string.IsNullOrWhiteSpace(cardMemberId) && !string.IsNullOrWhiteSpace(regId))
                {
                    cardMemberId = "LH" + regId.PadLeft(7, '0');
                }

                if (imageBytes == null || imageBytes.Length == 0)
                {
                    SafeLogEmail($"[{DateTime.Now}] Generating Welcome Card image on server side...\n");
                    string cardRegDate = DateTime.Now.ToString("dd MMMM yyyy");
                    imageBytes = GenerateWelcomeCard(firstName, cardMemberId, cardRegDate, referralCode);
                    if (imageBytes != null && imageBytes.Length > 0)
                    {
                        SafeLogEmail($"[{DateTime.Now}] Server-side Welcome Card successfully generated. Size: {imageBytes.Length} bytes.\n");
                    }
                    else
                    {
                        SafeLogEmail($"[{DateTime.Now}] WARNING: Server-side Welcome Card generation returned null or empty.\n");
                    }
                }

                bool isLeader = (roleId == "4");
                bool isDonor = (roleId == "2");

                string logoPath = GetAssetFilePath("logo.png");
                bool hasLocalLogo = !string.IsNullOrEmpty(logoPath) && File.Exists(logoPath);
                string logoSrc = hasLocalLogo ? "cid:letshelplogo" : "https://letshelp.in/webservices/Image/logo.png";

                string saluteTarget = !string.IsNullOrWhiteSpace(firstName)
                    ? firstName.Trim()
                    : (!string.IsNullOrWhiteSpace(fullName) ? fullName.Trim() : string.Empty);
                string defaultRoleTitle = isDonor ? "Donor" : "Leader";
                string greeting = string.IsNullOrWhiteSpace(saluteTarget)
                    ? $"Dear {defaultRoleTitle},"
                    : $"Dear {HttpUtility.HtmlEncode(saluteTarget)},";

                StringBuilder sbDesign = new StringBuilder();
                sbDesign.Append("<!DOCTYPE html>");
                sbDesign.Append("<html lang=\"en\">");
                sbDesign.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                sbDesign.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbDesign.Append("<div style=\"max-width: 650px; padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbDesign.Append($"<p style=\"margin: 0 0 16px 0;\">{greeting}</p>");

                if (isDonor)
                {
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Welcome to the <strong>Let's Help Foundation</strong> family!</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Thank you for registering as a blood donor. Your decision to step forward can bring hope to someone in need. By joining this community, you are contributing towards building a future where no one suffers due to the unavailability of blood.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\"><strong>Getting Started</strong></p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">As a registered donor, you can receive notifications whenever a blood request matches your blood group and location, keep your donation status updated, and inspire others to become blood donors.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\"><strong>Your Welcome Attachments</strong></p>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\">We've attached two documents to help you get started:</p>");
                    sbDesign.Append("<ol style=\"margin: 0 0 16px 0; padding-left: 28px;\">");
                    sbDesign.Append("<li style=\"margin: 0 0 10px 0;\"><strong>Welcome &amp; Referral Card:</strong> Your personalized membership card featuring your Member ID and referral QR code. Share it with your friends and family, post it as your WhatsApp Status, or share it on LinkedIn to encourage others to join.</li>");
                    sbDesign.Append("<li style=\"margin: 0;\"><strong>Let's Help App Guide:</strong> A guide explaining the app's features and how to make the most of the platform.</li>");
                    sbDesign.Append("</ol>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\"><strong>Show Your Association on LinkedIn</strong></p>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\">We encourage you to showcase your association with Let's Help Foundation by adding an ongoing project to your LinkedIn profile.</p>");
                    sbDesign.Append("<ul style=\"margin: 0 0 16px 0; padding-left: 28px;\">");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Project Title:</strong> Supporting the Let's Help Blood Donor Community</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Organization:</strong> Let's Help Foundation</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Start Date:</strong> Your app registration date</li>");
                    sbDesign.Append("<li style=\"margin: 0;\"><strong>End Date:</strong> Present</li>");
                    sbDesign.Append("</ul>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Search for <strong>Let's Help Foundation</strong> on LinkedIn and associate it with your project.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Thank you for being part of this meaningful mission. Every donor matters, and every effort counts.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 24px 0;\"><strong>Let's build a future where no one has to wait for blood.</strong></p>");
                }
                else
                {
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Congratulations, and welcome to the <strong>Let's Help Leadership Team!</strong></p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Thank you for stepping forward to make a difference. By becoming a Let's Help Leader, you've joined a community committed to creating awareness, encouraging voluntary blood donation, and helping save lives.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\"><strong>As a Let's Help Leader, you can:</strong></p>");
                    sbDesign.Append("<ul style=\"margin: 0 0 16px 0; padding-left: 28px;\">");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\">Organize blood donation awareness presentations in schools, colleges, organizations, and communities.</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\">Personally deliver awareness presentations to educate and encourage people to become blood donors.</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\">Register blood donors who may not be able to use the app themselves.</li>");
                    sbDesign.Append("<li style=\"margin: 0;\">Spread awareness using our official brochures, banners, videos, and social media materials.</li>");
                    sbDesign.Append("</ul>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\"><strong>To help you get started, we've attached the following:</strong></p>");
                    sbDesign.Append("<ul style=\"margin: 0 0 16px 0; padding-left: 28px;\">");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Welcome &amp; Referral Card</strong> &ndash; Your personalized membership card featuring your Member ID and referral QR code. Share it on your WhatsApp Status, in WhatsApp groups, with friends and family, colleagues, and across your social media platforms to spread awareness and encourage more people to join the Let's Help community.</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Leader ID Card</strong> &ndash; Your official identification as a Let's Help Leader.</li>");
                    sbDesign.Append("<li style=\"margin: 0;\"><strong>Leader Guide</strong> &ndash; A guide explaining your role, responsibilities, and the Leader features available in the app.</li>");
                    sbDesign.Append("</ul>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\"><strong>Update Your LinkedIn Profile</strong></p>");
                    sbDesign.Append("<p style=\"margin: 0 0 12px 0;\">We encourage you to showcase your association with Let's Help Foundation on LinkedIn by adding it under <strong>Volunteer Experience</strong>.</p>");
                    sbDesign.Append("<ul style=\"margin: 0 0 16px 0; padding-left: 28px;\">");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Title:</strong> Let's Help Leader</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Organization:</strong> Let's Help Foundation</li>");
                    sbDesign.Append("<li style=\"margin: 0 0 8px 0;\"><strong>Start Date:</strong> Your date of joining</li>");
                    sbDesign.Append("<li style=\"margin: 0;\"><strong>End Date:</strong> Present</li>");
                    sbDesign.Append("</ul>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Search for <strong>Let's Help Foundation</strong> on LinkedIn and add your association to your profile.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Every person you reach, every donor you register, and every awareness presentation you deliver can make a difference.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">Thank you once again for becoming a Let's Help Leader. We look forward to the positive impact you'll create.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 24px 0;\"><strong>Together, let's build a future where no one has to wait for blood.</strong></p>");
                }

                sbDesign.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"border-collapse: collapse; margin-top: 8px;\">");
                sbDesign.Append("<tr>");
                sbDesign.Append("<td style=\"padding: 0 16px 0 0; vertical-align: middle;\">");
                sbDesign.Append($"<img src=\"{logoSrc}\" alt=\"Let's Help\" width=\"110\" height=\"76\" style=\"width: 110px; height: 76px; display: block; border: 0;\" />");
                sbDesign.Append("</td>");
                sbDesign.Append("<td style=\"border-left: 2px solid #d32f2f; padding: 2px 0 2px 16px; vertical-align: middle; font-family: Arial, Helvetica, sans-serif;\">");
                sbDesign.Append("<div style=\"margin: 0 0 2px 0; font-size: 13px; color: #6b7280; line-height: 1.4;\">Warm regards,</div>");
                sbDesign.Append("<div style=\"margin: 0 0 3px 0; font-size: 17px; font-weight: 700; color: #1f2937; line-height: 1.3;\">RK</div>");
                sbDesign.Append("<div style=\"margin: 0 0 3px 0; font-size: 13px; font-weight: 700; color: #d32f2f; line-height: 1.3;\">Director</div>");
                sbDesign.Append("<div style=\"margin: 0; font-size: 15px; font-weight: 700; color: #1f2937; line-height: 1.3;\">Let's Help Foundation</div>");
                sbDesign.Append("</td>");
                sbDesign.Append("</tr>");
                sbDesign.Append("</table>");
                sbDesign.Append("</div>");
                sbDesign.Append("</body>");
                sbDesign.Append("</html>");

                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                if (listsmtpdetails == null || listsmtpdetails.Count == 0)
                {
                    SafeLogEmail($"[{DateTime.Now}] ERROR: SMTP Details table is empty.\n");
                    throw new Exception("SMTP configuration details not found");
                }
                var smtpDetails = listsmtpdetails[0];
                SafeLogEmail($"[{DateTime.Now}] Fetched SMTP Details: Host={smtpDetails.host}, Port={smtpDetails.port}, From={smtpDetails.fromaddress}\n");

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(smtpDetails.fromaddress, "Let's Help", Encoding.UTF8);

                if (!string.IsNullOrWhiteSpace(email) && email != "undefined")
                {
                    mail.To.Add(email.Trim());
                }
                else
                {
                    SafeLogEmail($"[{DateTime.Now}] ERROR: User email is missing or undefined.\n");
                    throw new Exception("User email is missing");
                }

                mail.Subject = isDonor ? "Welcome to Let's Help Foundation!" : "Welcome to the Let's Help Leadership Team!";
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                mail.BodyEncoding = Encoding.UTF8;

                MemoryStream msLogo = null;
                try
                {
                    if (hasLocalLogo)
                    {
                        byte[] logoBytes = File.ReadAllBytes(logoPath);
                        msLogo = new MemoryStream(logoBytes);
                        AlternateView htmlView = AlternateView.CreateAlternateViewFromString(sbDesign.ToString(), Encoding.UTF8, MediaTypeNames.Text.Html);
                        LinkedResource logoResource = new LinkedResource(msLogo, "image/png");
                        logoResource.ContentId = "letshelplogo";
                        logoResource.TransferEncoding = TransferEncoding.Base64;
                        htmlView.LinkedResources.Add(logoResource);
                        mail.AlternateViews.Add(htmlView);
                    }
                    else
                    {
                        mail.Body = sbDesign.ToString();
                    }

                    // 1. Attach Welcome Card
                    if (imageBytes != null && imageBytes.Length > 0)
                    {
                        MemoryStream msAttachment = new MemoryStream(imageBytes);
                        mail.Attachments.Add(new Attachment(msAttachment, "Welcome_Card.png", "image/png"));
                        SafeLogEmail($"[{DateTime.Now}] Attached Welcome_Card.png ({imageBytes.Length} bytes).\n");
                    }

                    // 2. If Leader (roleId == "4"), generate and attach Leader ID Cards (Front and Back)
                    if (isLeader)
                    {
                        SafeLogEmail($"[{DateTime.Now}] Generating Leader ID Cards for Leader role...\n");
                        List<string> cardNameParts = new List<string>();
                        if (!string.IsNullOrWhiteSpace(firstName)) cardNameParts.Add(firstName.Trim());
                        if (!string.IsNullOrWhiteSpace(middleName)) cardNameParts.Add(middleName.Trim());
                        if (!string.IsNullOrWhiteSpace(surName)) cardNameParts.Add(surName.Trim());

                        string cardFullName;
                        if (cardNameParts.Count > 0)
                        {
                            cardFullName = string.Join(" ", cardNameParts);
                        }
                        else if (!string.IsNullOrWhiteSpace(fullName))
                        {
                            cardFullName = fullName.Trim();
                        }
                        else
                        {
                            cardFullName = "Leader Member";
                        }

                        string cardTitle = !string.IsNullOrWhiteSpace(title) ? title : "Community Leader";
                        string cardBloodGroup = !string.IsNullOrWhiteSpace(bloodGroup) ? bloodGroup : "-";
                        string cardPhone = !string.IsNullOrWhiteSpace(phoneNumber) ? phoneNumber : "-";

                        byte[] frontBytes = GenerateLeaderIDCardFront(cardFullName, cardMemberId, cardTitle, cardBloodGroup, email, cardPhone, middleName, surName, firstName);
                        if (frontBytes != null && frontBytes.Length > 0)
                        {
                            MemoryStream msFront = new MemoryStream(frontBytes);
                            mail.Attachments.Add(new Attachment(msFront, "Leader_ID_Card_Front.png", "image/png"));
                            SafeLogEmail($"[{DateTime.Now}] Successfully generated and attached Leader_ID_Card_Front.png ({frontBytes.Length} bytes).\n");
                        }
                        else
                        {
                            SafeLogEmail($"[{DateTime.Now}] WARNING: GenerateLeaderIDCardFront returned null or empty.\n");
                        }

                        byte[] backBytes = GenerateLeaderIDCardBack();
                        if (backBytes != null && backBytes.Length > 0)
                        {
                            MemoryStream msBack = new MemoryStream(backBytes);
                            mail.Attachments.Add(new Attachment(msBack, "Leader_ID_Card_Back.png", "image/png"));
                            SafeLogEmail($"[{DateTime.Now}] Successfully generated and attached Leader_ID_Card_Back.png ({backBytes.Length} bytes).\n");
                        }
                        else
                        {
                            SafeLogEmail($"[{DateTime.Now}] WARNING: GenerateLeaderIDCardBack returned null or empty.\n");
                        }

                        // Attach LeaderGuide.pdf
                        try
                        {
                            string leaderGuidePath = GetAssetFilePath("LeaderGuide.pdf");
                            if (!string.IsNullOrEmpty(leaderGuidePath) && File.Exists(leaderGuidePath))
                            {
                                byte[] pdfBytes = File.ReadAllBytes(leaderGuidePath);
                                if (pdfBytes != null && pdfBytes.Length > 0)
                                {
                                    MemoryStream msPdf = new MemoryStream(pdfBytes);
                                    mail.Attachments.Add(new Attachment(msPdf, "LeaderGuide.pdf", "application/pdf"));
                                    SafeLogEmail($"[{DateTime.Now}] Successfully attached LeaderGuide.pdf ({pdfBytes.Length} bytes).\n");
                                }
                            }
                            else
                            {
                                SafeLogEmail($"[{DateTime.Now}] WARNING: LeaderGuide.pdf file not found.\n");
                            }
                        }
                        catch (Exception exPdf)
                        {
                            SafeLogEmail($"[{DateTime.Now}] LeaderGuide.pdf file not found: {exPdf.Message}\n");
                        }

                    }

                    // 3. If Donor (roleId == "2"), attach APPGuide.pdf
                    if (isDonor)
                    {
                        try
                        {
                            string appGuidePath = GetAssetFilePath("APPGuide.pdf");
                            if (string.IsNullOrEmpty(appGuidePath) || !File.Exists(appGuidePath))
                            {
                                appGuidePath = GetAssetFilePath("APPGuide");
                            }

                            if (!string.IsNullOrEmpty(appGuidePath) && File.Exists(appGuidePath))
                            {
                                byte[] pdfBytes = File.ReadAllBytes(appGuidePath);
                                if (pdfBytes != null && pdfBytes.Length > 0)
                                {
                                    MemoryStream msPdf = new MemoryStream(pdfBytes);
                                    mail.Attachments.Add(new Attachment(msPdf, "APPGuide.pdf", "application/pdf"));
                                    SafeLogEmail($"[{DateTime.Now}] Successfully attached APPGuide.pdf ({pdfBytes.Length} bytes).\n");
                                }
                            }
                            else
                            {
                                SafeLogEmail($"[{DateTime.Now}] WARNING: APPGuide.pdf file not found.\n");
                            }
                        }
                        catch (Exception exPdf)
                        {
                            SafeLogEmail($"[{DateTime.Now}] ERROR attaching APPGuide.pdf: {exPdf.Message}\n");
                        }
                    }

                    SafeLogEmail($"[{DateTime.Now}] Configuring SmtpClient...\n");
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // Ensure modern TLS is used
                    SmtpClient smtp = new SmtpClient(smtpDetails.host);
                    smtp.Port = smtpDetails.port;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(smtpDetails.fromaddress, smtpDetails.frompassword);
                    smtp.EnableSsl = (smtpDetails.enableSsl ?? true);

                    SafeLogEmail($"[{DateTime.Now}] Attempting to send email via SMTP...\n");
                    smtp.Send(mail);
                    SafeLogEmail($"[{DateTime.Now}] Email sent successfully via SMTP!\n");
                }
                finally
                {
                    if (msLogo != null)
                    {
                        msLogo.Dispose();
                    }
                }

                if (imageBytes != null && imageBytes.Length > 0)
                {
                    try
                    {
                        // 1. Determine directory path for WelcomeTemplate
                        string folderPath = null;
                        if (HttpContext.Current != null && HttpContext.Current.Server != null)
                        {
                            folderPath = HttpContext.Current.Server.MapPath("~/Image/WelcomeTemplate/");
                        }
                        else if (System.Web.Hosting.HostingEnvironment.IsHosted)
                        {
                            folderPath = System.Web.Hosting.HostingEnvironment.MapPath("~/Image/WelcomeTemplate/");
                        }

                        if (string.IsNullOrEmpty(folderPath))
                        {
                            folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", "WelcomeTemplate");
                        }

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        // 2. Generate unique filename (using memberId/regId + timestamp)
                        string idForFile = !string.IsNullOrWhiteSpace(cardMemberId) ? cardMemberId.Trim() : (!string.IsNullOrWhiteSpace(regId) ? regId.Trim() : "user");
                        foreach (char c in Path.GetInvalidFileNameChars())
                        {
                            idForFile = idForFile.Replace(c, '_');
                        }

                        string fileName = $"WelcomeCard_{idForFile}_{DateTime.Now:yyyyMMdd_HHmmssfff}.png";
                        string fullSavePath = Path.Combine(folderPath, fileName);

                        // 3. Save physical file to disk in .png format
                        File.WriteAllBytes(fullSavePath, imageBytes);
                        SafeLogEmail($"[{DateTime.Now}] Welcome template card image saved to {fullSavePath}\n");

                        // 4. Return relative path for database storage and future access
                        savedImagePath = "Image/WelcomeTemplate/" + fileName;
                    }
                    catch (Exception exSave)
                    {
                        SafeLogEmail($"[{DateTime.Now}] WARNING: Failed to save welcome template card image file: {exSave.Message}\n{exSave.StackTrace}\n");
                    }
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                SafeLogEmail($"[{DateTime.Now}] EXCEPTION: {ex.Message}\nStack Trace: {ex.StackTrace}\n");
                throw ex;
            }
        }

        //public string SendMail1CC(string Email, string sbDesign, string Subject, byte[] attachmentBytes)
        //{
        //    try
        //    {
        //        List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
        //        var smtpDetails = listsmtpdetails[0];

        //        MailMessage mail = new MailMessage();

        //        // FROM
        //        mail.From = new MailAddress(
        //            smtpDetails.fromaddress,
        //            "Let's Help",
        //            Encoding.UTF8
        //        );

        //        //User email
        //        if (!string.IsNullOrWhiteSpace(Email) && Email != "undefined")
        //        {
        //            mail.To.Add(Email);
        //        }
        //        else
        //        {
        //            throw new Exception("User email is missing");
        //        }

        //        // Admin email
        //        if (!string.IsNullOrWhiteSpace(smtpDetails.ToAddress))
        //        {
        //            mail.CC.Add(smtpDetails.ToAddress);
        //        }

        //        mail.Subject = Subject;
        //        mail.IsBodyHtml = true;
        //        mail.Body = sbDesign;
        //        mail.BodyEncoding = Encoding.UTF8;
        //        mail.Priority = MailPriority.High;

        //        //Attach PDF
        //        if (attachmentBytes != null && attachmentBytes.Length > 0)
        //        {
        //            MemoryStream ms = new MemoryStream(attachmentBytes);
        //            mail.Attachments.Add(
        //                new Attachment(ms, "BloodDonationCertificate.pdf", "application/pdf")
        //            );
        //        }
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

        //        using (SmtpClient client = new SmtpClient("smtp.gmail.com", 465))
        //        {
        //            client.EnableSsl = true;
        //            client.UseDefaultCredentials = false;
        //            client.Credentials = new NetworkCredential("admin@letshelp.in", "khcx ftr iuzi urte");
        //            client.DeliveryMethod = SmtpDeliveryMethod.Network;
        //            client.Send(mail);
        //            return "SUCCESS";
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        public string SendMail1CC(string Email, string sbDesign, string Subject, byte[] attachmentBytes)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                var smtpDetails = listsmtpdetails[0];
                using (MailMessage mail = new MailMessage())
                {
                    // FROM
                    mail.From = new MailAddress(smtpDetails.fromaddress, "Let's Help", Encoding.UTF8);
                    // USER EMAIL
                    if (!string.IsNullOrWhiteSpace(Email) &&
                        Email != "undefined")
                    {
                        mail.To.Add(Email);
                    }
                    else
                    {
                        throw new Exception("User email is missing");
                    }
                    // ADMIN EMAIL - CC
                    //if (!string.IsNullOrWhiteSpace(smtpDetails.ToAddress))
                    //{
                    //    mail.CC.Add(smtpDetails.ToAddress);
                    //}

                    mail.Subject = Subject;
                    mail.IsBodyHtml = true;
                    mail.Body = sbDesign;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.Priority = MailPriority.High;

                    // PDF ATTACHMENT
                    if (attachmentBytes != null &&
                        attachmentBytes.Length > 0)
                    {
                        MemoryStream pdfStream = new MemoryStream(attachmentBytes);
                        mail.Attachments.Add(new Attachment(pdfStream, "BloodDonationCertificate.pdf", "application/pdf")
                        );
                    }
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    using (SmtpClient client = new SmtpClient(smtpDetails.host, 587))
                    {
                        client.EnableSsl = true;
                        client.UseDefaultCredentials = false;
                        client.Credentials = new NetworkCredential(smtpDetails.fromaddress, smtpDetails.frompassword);
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.Send(mail);
                    }
                    return "SUCCESS";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region Mail Template Design --upendra
        public dynamic mailTEMPLATE()
        {
            #region Part 1
            maildesignPart1.Append("<html><head><style type = \"text/css\">");
            maildesignPart1.Append("img { max-width: 600px;outline: none;text-decoration: none;-ms-interpolation-mode: bicubic;}");
            maildesignPart1.Append("a {text-decoration: none;border: 0;outline: none;color: #bbbbbb;}");
            maildesignPart1.Append("a img {border: none;}");
            maildesignPart1.Append(" td, h1, h2, h3  {font-family: Helvetica, Arial, sans-serif;font-weight: 400;}");
            maildesignPart1.Append(" td {text-align: center;}");
            maildesignPart1.Append("body {-webkit-font-smoothing:antialiased;-webkit-text-size-adjust:none;width: 100 %;height: 100 %;color: #37302d;background: #ffffff;font-size: 16px;}");
            maildesignPart1.Append("table {border-collapse: collapse !important;}");
            maildesignPart1.Append(".headline {color: #ffffff; font-size: 36px;}");
            maildesignPart1.Append(" .force-full-width {width: 100 % !important;}");
            maildesignPart1.Append(" </style><style media = \"only screen and (max-width: 480px)\" type = \"text/css\" >@media only screen and(max-width: 480px) {table[class=\"w320\"] {width: 320px !important;}}</style></head>");
            //******End of head tag******//

            //******Start of body tag******//
            maildesignPart1.Append("<body bgcolor=\"#ffffff\" class=\"body\" style=\"padding:0; margin:0; display:block; OVERFLOW-X: HIDDEN; background:#ffffff; -webkit-text-size-adjust:none\">");
            maildesignPart1.Append("<table align=\"center\" cellpadding=\"0\" cellspacing=\"0\" height=\"100% \" width=\"100%\">");
            maildesignPart1.Append("<tbody><tr><td align=\"center\" bgcolor=\"#ffffff\" valign=\"top\" width=\"100%\">");
            maildesignPart1.Append("<center><table cellpadding=\"0\" cellspacing=\"0\" class=\"w320\" style=\"margin: 0 auto; \" width=\"600\">");
            maildesignPart1.Append("<tbody><tr><td align = \"center\"  valign=\"top\"><table cellpadding = \"0\" cellspacing=\"0\" style=\"margin: 0 auto;\" width=\"100%\"><tbody><tr><td style=\"font-size: 30px; text-align:center;\"></td></tr></tbody></table>");
            maildesignPart1.Append("<table bgcolor=\"#008ACE\" cellpadding=\"0\" cellspacing=\"0\"  style=\"margin: 0 auto;\" width=\"100%\">");
            //******Logo*****//
            maildesignPart1.Append("<tbody ><tr><td ><br><!-- <img alt = \"robot picture\"  height=\"70\" src=\"https://d1pgqke3goo8l6.cloudfront.net/onWRO1YrQiiubAgCRwAx_white_logo.png\" width=\"70\"> --><br></td></tr>");
            maildesignPart1.Append("<tr ><td class=\"headline\"><span style=\"font-weight:bold;\">Silveni Ads</span><span style=\"font-weight:lighter;\" ></span></td></tr>");
            maildesignPart1.Append("<tr><td><center><table cellpadding = \"0\" cellspacing=\"0\"  style=\"margin: 0 auto;\" width=\"75%\"><tbody ><tr ><td  style=\"color:#A0D8F4;\"></td></tr></tbody></table></center></td></tr>");
            maildesignPart1.Append("<tr><td><div ><a style=\"background-color:#73BD4D;border-radius:4px;color:#ffffff;display:inline-block;font-family:Helvetica, Arial, sans-serif;font-size:18px;font-weight:normal;line-height:50px;text-align:center;text-decoration:none;width:350px;-webkit-text-size-adjust:none;\"></a></div><br></td></tr></tbody></table>");
            maildesignPart1.Append("<table bgcolor=\"#f5774e\" cellpadding=\"0\" cellspacing=\"0\"  style=\"margin: 0 auto;\" width=\"100%\"><tbody ><tr ><td class=\"headline\" style=\"border-right: solid; border-left: solid; background-color:#ffffff; color:#008ACE\"></td>");
            #endregion

            #region Part 2
            maildesignPart2.Append("<tr><td ><center cellspacing=\"0\"  style=\"background-color: #ffffff; border-right:solid; border-left:solid; color: #008ACE;\"></center></td></tr>");
            maildesignPart2.Append("<tr><td  style=\"background-color: #ffffff; border-right:solid; border-left:solid; color: #008ACE;\"><div></div><br></td></tr></tbody></table>");
            maildesignPart2.Append("<table bgcolor=\"#414141\" cellpadding=\"0\" cellspacing=\"0\" class=\"force-full-width\" style=\"margin: 0 auto;width:100%;\"><tbody ><tr><td  style=\"background-color:#414141;\"></td></tr>");
            maildesignPart2.Append("<tr><td  style=\"color:#bbbbbb; font-size:12px;\"></td></tr>");
            maildesignPart2.Append("<tr><td  style=\"color:#bbbbbb; font-size:12px;\"><br><br>");
            ////Terms Of service Link
            //maildesignPart2.Append("<a  href=\"\">Terms of Service</a> &nbsp; • &nbsp; ");
            ////Privacy Policy Link
            //maildesignPart2.Append("<a  href=\"\">Privacy Policy</a>&nbsp; • &nbsp;");
            ////Support Link
            //maildesignPart2.Append("<a  href=\"\">Support</a><br><br> ");
            ////Facebook Link
            //maildesignPart2.Append("<img alt=\"facebook\" height=\"32px\" src=\"https://d1pgqke3goo8l6.cloudfront.net/D11l6OhhRVaZGnYCaxtu_Facebook@3x.png\" width=\"32px\">&nbsp;");
            ////Twitter Link
            //maildesignPart2.Append("<img alt=\"facebook\"  height=\"32px\" src=\"https://d1pgqke3goo8l6.cloudfront.net/fRII6ZJ9SEugqa31ignG_Twitter@3x.png\" width=\"32px\">&nbsp;");
            ////Google plus Link
            //maildesignPart2.Append("<img alt=\"facebook\" height=\"32px\" src=\"https://d1pgqke3goo8l6.cloudfront.net/fVAAOjVyR2mKHKgYR1SF_GooglePlus3x.png\" width=\"32px\"><br><br> ");
            maildesignPart2.Append("© 2019 <span style=\"font-weight:bold;\">Avra Synthesis Pvt. Ltd </span><span  style=\"font-weight:lighter;\"></span><br><br></td></tr>");
            maildesignPart2.Append("</tbody></table></td></tr></tbody></table></center></td></tr></tbody></table></body></html>");
            #endregion
            return new { maildesignPart1, maildesignPart2 };
        }
        #endregion


        public dynamic Sendorderdetailstouser(List<Doners> Details1, string baseurl)
        {
            try
            {
                StringBuilder sbContent = new StringBuilder();
                for (int i = 0; i < Details1.Count; i++)
                {
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear {Details1[i].FullName},</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">We urgently need your help! Someone is in critical need of blood matching your blood group. Please review the details below:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Contact Person", Details1[i].ContactPerson),
                        new KeyValuePair<string, string>("Mobile", Details1[i].ContactMobile),
                        new KeyValuePair<string, string>("Hospital", $"{Details1[i].HsptName}, {Details1[i].HospitalAddress}<br/>{Details1[i].StateName} {Details1[i].CityName} {Details1[i].DistrictName} {Details1[i].Pincode}"),
                        new KeyValuePair<string, string>("Blood Group", Details1[i].BLGName),
                        new KeyValuePair<string, string>("Units of Blood", Details1[i].unitsofblood)
                    };
                    sbContent.Append(BuildDataTable(items));
                    sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #b91c1c; font-weight: 600;\">Please call the contact number as soon as possible.</p>");
                    sbContent.Append("<p style=\"margin: 8px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for your altruistic act and willingness to save lives!</p>");
                }

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Urgent Blood Request");
                string Subject = "We urgently need your help! Please consider donating blood to save a life.";
                SendMail1CCC(Details1[0].Email, bodyHtml, Subject);

                return "Success";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                saveExceptions((ex.Message + ex.StackTrace).ToString(), "1", "Webapi");

                throw ex;
            }
        }

        public dynamic SendCertificate(List<Doners> Details1, string baseurl)
        {
            try
            {
                byte[] pdfBytes;

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // ===== A4 LANDSCAPE =====
                    Rectangle pageSize = PageSize.A4.Rotate();
                    Document pdfDoc = new Document(pageSize, 0, 0, 0, 0);
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);

                    pdfDoc.Open();

                    // ===== BACKGROUND IMAGE =====
                    iTextSharp.text.Image bg = iTextSharp.text.Image.GetInstance(
                        "https://letshelp.in/webservices/Image/Certificate.jpg"
                    );
                    bg.ScaleAbsolute(pdfDoc.PageSize.Width, pdfDoc.PageSize.Height);
                    bg.SetAbsolutePosition(0, 0);
                    pdfDoc.Add(bg);

                    // ===== CANVAS =====
                    PdfContentByte canvas = writer.DirectContent;

                    // ===== FONT =====
                    BaseFont appreciationFont = BaseFont.CreateFont(
                        BaseFont.TIMES_ROMAN,
                        BaseFont.CP1252,
                        BaseFont.EMBEDDED
                    );

                    // ===== TEXT COLOR =====
                    BaseColor appreciationColor = new BaseColor(80, 80, 80);


                    float pageWidth = pdfDoc.PageSize.Width;

                    // Approx left design (ribbon) width → adjust once and keep
                    float leftDesignWidth = 140; // 🔥 tweak this (130–160)

                    // Calculate usable width center
                    float visualCenterX = leftDesignWidth + ((pageWidth - leftDesignWidth) / 2);

                    //float nameY = 270;
                    //string name = Details1[0].FullName;
                    float nameY = 270;
                    string name = $"{Details1[0].FullName} {Details1[0].MiddleName} {Details1[0].SurName}";

                    canvas.BeginText();
                    canvas.SetColorFill(appreciationColor);
                    canvas.SetFontAndSize(appreciationFont, 28);

                    // ✅ Center relative to white area (NOT full page)
                    canvas.ShowTextAligned(
                        Element.ALIGN_CENTER,
                        name,
                        visualCenterX,
                        nameY,
                        0
                    );

                    canvas.EndText();

                    // ============================
                    // DATE — CENTERED
                    // ============================
                    canvas.BeginText();
                    canvas.SetColorFill(appreciationColor);
                    canvas.SetFontAndSize(appreciationFont, 16);

                    canvas.ShowTextAligned(
                        Element.ALIGN_CENTER,
                        DateTime.Parse(Details1[0].Dateofservice).ToString("dd/MM/yyyy"),
                        310,
                        70,
                        0
                    );
                    canvas.EndText();

                    pdfDoc.Close();
                    writer.Close();

                    pdfBytes = memoryStream.ToArray();
                }

                // ================= EMAIL BODY =================
                StringBuilder sbDesign = new StringBuilder();
                sbDesign.Append("<!DOCTYPE html>");
                sbDesign.Append("<html lang=\"en\">");
                sbDesign.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                sbDesign.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbDesign.Append("<div style=\"padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");

                for (int i = 0; i < Details1.Count; i++)
                {
                    sbDesign.Append($"<p style=\"margin: 0 0 16px 0;\">Dear {HttpUtility.HtmlEncode(Details1[i].FullName ?? string.Empty)},</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">No words can truly express our gratitude for your selfless act of donating blood. Your kindness goes beyond appreciation, it has the power to save lives.</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 16px 0;\">We’re happy to let you know that your donation photo has been approved and the <strong>image</strong> has been <strong>added to your gallery</strong>.<br/>Your <strong>certificate</strong> is attached,</p>");
                    sbDesign.Append("<p style=\"margin: 0 0 24px 0;\">We encourage you to proudly share your image and certificate across your social media handles and on LinkedIn (you can also add the certificate to your LinkedIn profile). This isn’t about showcasing, it’s about inspiring others to take that same lifesaving step and spread hope.</p>");
                }

                var socialLinks = new[]
                {
                    new { Name = "Facebook", Url = "https://www.facebook.com/people/Lets-Help-Fdn/61591979917716/", IconUrl = "https://img.icons8.com/color/48/facebook-new.png" },
                    new { Name = "Instagram", Url = "https://www.instagram.com/letshelp_fdn?mdxt=N2F0NjFpNmdyaXZ4", IconUrl = "https://img.icons8.com/color/48/instagram-new.png" },
                    new { Name = "Threads", Url = "https://www.threads.com/@letshelp_fdn", IconUrl = "https://img.icons8.com/ios-filled/50/threads.png" },
                    new { Name = "X (Twitter)", Url = "https://x.com/letshelp_Fdn", IconUrl = "https://img.icons8.com/color/48/twitterx.png" },
                    new { Name = "LinkedIn", Url = "https://www.linkedin.com/company/letshelpfoundation/", IconUrl = "https://img.icons8.com/color/48/linkedin.png" }
                };

                sbDesign.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"border-collapse: collapse; margin-top: 8px;\">");
                sbDesign.Append("<tr>");
                sbDesign.Append("<td style=\"padding: 0 16px 0 0; vertical-align: middle;\">");
                sbDesign.Append("<img src=\"https://letshelp.in/webservices/Image/logo.png\" alt=\"Let's Help\" width=\"110\" height=\"76\" style=\"width: 110px; height: 76px; display: block; border: 0;\" />");
                sbDesign.Append("</td>");
                sbDesign.Append("<td style=\"border-left: 2px solid #d32f2f; padding: 2px 0 2px 16px; vertical-align: middle; font-family: Arial, Helvetica, sans-serif;\">");
                sbDesign.Append("<div style=\"margin: 0 0 2px 0; font-size: 13px; color: #6b7280; line-height: 1.4;\">Warm regards,</div>");
                sbDesign.Append("<div style=\"margin: 0 0 3px 0; font-size: 17px; font-weight: 700; color: #d32f2f; line-height: 1.3;\">Admin Team</div>");
                sbDesign.Append("<div style=\"margin: 0 0 8px 0; font-size: 14px; font-weight: 700; color: #1f2937; line-height: 1.3;\">Let's Help Foundation</div>");
                sbDesign.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"border-collapse: collapse;\"><tr>");
                for (int s = 0; s < socialLinks.Length; s++)
                {
                    string padRight = (s < socialLinks.Length - 1) ? "6px" : "0";
                    sbDesign.Append($"<td style=\"padding-right: {padRight}; vertical-align: middle;\">");
                    sbDesign.Append($"<a href=\"{socialLinks[s].Url}\" target=\"_blank\" rel=\"noopener noreferrer\" title=\"{socialLinks[s].Name}\" aria-label=\"{socialLinks[s].Name}\" style=\"display: inline-block; text-decoration: none; border: 0;\">");
                    sbDesign.Append($"<img src=\"{socialLinks[s].IconUrl}\" alt=\"{socialLinks[s].Name}\" width=\"20\" height=\"20\" style=\"width: 20px; height: 20px; display: block; border: 0;\" />");
                    sbDesign.Append("</a>");
                    sbDesign.Append("</td>");
                }
                sbDesign.Append("</tr></table>");
                sbDesign.Append("</td>");
                sbDesign.Append("</tr>");
                sbDesign.Append("</table>");
                sbDesign.Append("</div>");
                sbDesign.Append("</body>");
                sbDesign.Append("</html>");

                string subject =
                    $"Thank You! Blood Donation Certificate: " +
                    $"{DateTime.Parse(Details1[0].Dateofservice):dd-MM-yyyy}";

                SendMail1CC(
                    Details1[0].Email,
                    sbDesign.ToString(),
                    subject,
                    pdfBytes
                );

                return "Success";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                saveExceptions(ex.Message + ex.StackTrace, "1", "Webapi");
                throw;
            }
        }






        public dynamic send_observation(List<Doners> Details1, string baseurl)
        {
            try
            {
                StringBuilder sbContent = new StringBuilder();
                for (int i = 0; i < Details1.Count; i++)
                {
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear {Details1[i].FullName},</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">Thank you for your participation and support. Please review the observation and remarks regarding your record below:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Observation", Details1[i].Observation),
                        new KeyValuePair<string, string>("Comments", Details1[i].Comments)
                    };
                    sbContent.Append(BuildDataTable(items));
                    sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #374151;\">Please update your information on our website accordingly.</p>");
                    sbContent.Append("<p style=\"margin: 8px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for your noble support!</p>");
                }

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Information Update");
                string Subject = "Please update your information";
                SendMail1CCC(Details1[0].Email, bodyHtml, Subject);

                return "Success";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                saveExceptions((ex.Message + ex.StackTrace).ToString(), "1", "Webapi");

                throw ex;
            }
        }


        public dynamic Sendorderdetailstouser1(List<Doners> Details1, string baseurl)
        {
            try
            {
                StringBuilder sbContent = new StringBuilder();
                for (int i = 0; i < Details1.Count; i++)
                {
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear {Details1[i].FullName},</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">If you're available, please reach out as someone is in urgent need of blood. Let's lend a helping hand.</p>");
                    sbContent.Append("<p style=\"margin: 8px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for your altruistic act and generous support!</p>");
                }

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Urgent Need");
                string Subject = "We urgently need blood! Please consider donating blood to save a life. | Let's help";
                SendMail1CCC(Details1[0].Email, bodyHtml, Subject);

                return "Success";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                saveExceptions((ex.Message + ex.StackTrace).ToString(), "1", "Webapi");

                throw ex;
            }
        }

        #region RequestPresentationDetails --manohar
        public dynamic RequestPresentationDetails(string EMail)
        {
            try
            {
                List<pincodedetails> presentation = new JavaScriptSerializer().Deserialize<List<pincodedetails>>(EMail);
                string str = presentation[0].Contact_name;
                //   string baseurl = "https://localhost:44387/";
                string baseurl = "https://letshelp.in/webservices/";
                char[] a = str.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                string CustomerName = new string(a);
                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">A request for a presentation has been submitted with the following details:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Name", CustomerName),
                        new KeyValuePair<string, string>("Email", presentation[0].Email),
                        new KeyValuePair<string, string>("Contact", presentation[0].Contact_number),
                        new KeyValuePair<string, string>("Audience", presentation[0].Audiance),
                        new KeyValuePair<string, string>("Venue", presentation[0].Venue_name),
                        new KeyValuePair<string, string>("Mode", presentation[0].Mode),
                        new KeyValuePair<string, string>("Address", presentation[0].Address)
                    };
                    sbContent.Append(BuildDataTable(items));

                    string replyUrl = baseurl + "api/BG/CustomerReplyingMail?EMaildetails=" + presentation[0].Email;
                    sbContent.Append("<p style=\"margin: 20px 0 8px 0; line-height: 1.6; color: #374151;\">If you're interested, please send an email to the admin by clicking the button below:</p>");
                    sbContent.Append(BuildActionButton(replyUrl, "Click here to Send"));

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Presentation Request");
                    var subject = "Request Presentation From Customer";
                    var Mail = SendMail2(presentation[0].Email, bodyHtml, subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                //exp.ExceptionHandler(ex);
                throw ex;
            }
        }
        #endregion

        #region CustomerReplyingMail --manohar
        public dynamic CustomerReplyingMail(string EmailId, string Reply)
        {
            try
            {
                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">A customer has responded with interest regarding the presentation:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Email", EmailId),
                        new KeyValuePair<string, string>("Message", "Yes I Am Interested For Presentation")
                    };
                    sbContent.Append(BuildDataTable(items));

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Presentation Interest");
                    var subject = "Customer Intersted For Presentation ";
                    var Mail = SendMail23(EmailId, bodyHtml, subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                //exp.ExceptionHandler(ex);
                throw ex;
            }
        }
        #endregion

        #region customerRegconformmail --manohar
        public dynamic customerRegconformmail(string EMail)
        {
            try
            {
                // string baseurl = "https://localhost:44387/";
                string baseurl = "https://letshelp.in/webservices/";
                string baseurl1 = $"{baseurl}api/BG/Update_ActivateAccount?Email={EMail}";

                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                sbContent.Append("<p style=\"margin: 0 0 12px 0; font-size: 16px; font-weight: 700; color: #d7127b;\">Welcome to the Blood Donors Army!</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">You will only be able to keep your newly created account if you activate it. This ensures that the email address used belongs to you. If you don't activate your account, you'll be able to use it for two days before it is automatically deleted.</p>");

                sbContent.Append(BuildActionButton(baseurl1, "Activate account"));

                sbContent.Append("<div style=\"margin: 20px 0 0 0; padding: 14px; background-color: #f9fafb; border-radius: 6px; border: 1px solid #e5e7eb; font-size: 13px; color: #6b7280; line-height: 1.5;\">");
                sbContent.Append("<p style=\"margin: 0 0 6px 0; font-weight: 600; color: #374151;\">Did not request this?</p>");
                sbContent.Append("<p style=\"margin: 0;\">If you did not create an account on Let's Help, someone else may have entered your email address by mistake. You can safely ignore this message. However, since we've already gotten to know each other, we challenge you to become a blood donor! Thank you! See you at the donation!</p>");
                sbContent.Append("</div>");

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Account Activation");
                var subject = "Activation For A Blood Donation";
                var Mail = SendMail2(EMail, bodyHtml, subject);

                sbDesign.Clear();

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                //exp.ExceptionHandler(ex);
                throw ex;
            }
        }
        #endregion

        #region fromCustomertoapprove --manohar
        public dynamic fromCustomertoapprove(string EmailId, string Reply)
        {
            try
            {
                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">A customer has responded with interest regarding the presentation:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Email", EmailId),
                        new KeyValuePair<string, string>("Message", "Yes I Am Interested For Presentation")
                    };
                    sbContent.Append(BuildDataTable(items));

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Presentation Approval");
                    var subject = "Customer Intersted For Presentation ";
                    var Mail = SendMail23(EmailId, bodyHtml, subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                //exp.ExceptionHandler(ex);
                throw ex;
            }
        }
        #endregion

        #region Volunteer_mail_admin -- Asif
        public dynamic Volunteer_mail_admin(string admin)
        {
            try
            {
                List<pincodedetails> adminreply =
                    new JavaScriptSerializer().Deserialize<List<pincodedetails>>(admin);

                string str = adminreply[0].FullName;
                char[] a = str.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                string CustomerName = new string(a);

                StringBuilder sbContent = new StringBuilder();
                sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear {CustomerName},</p>");
                sbContent.Append($"<div style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">{adminreply[0].Message}</div>");

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Leader Alert");
                var subject = "Leaders Alert Message From Admin";
                var Mail = SendMail(adminreply[0].Email, bodyHtml, subject);

                sbDesign.Clear();

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion


        #region  EnquiryMailTo_Bloodrequest -- Rk
        public dynamic EnquiryMailTo_Bloodrequest(string Email)
        {
            try
            {
                List<Doners> Ticket = new JavaScriptSerializer().Deserialize<List<Doners>>(Email);
                string str = Ticket[0].FullName;
                char[] a = str.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                string CustomerName = new string(a);
                {
                    string timeText = Ticket[0].RequestTime != null
                        ? Convert.ToDateTime(Ticket[0].RequestTime).ToString("hh:mm tt")
                        : "--";

                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear Let's Help Foundation,</p>");
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">A blood request has been raised on <b>{Convert.ToDateTime(Ticket[0].BloodRequestDate).ToString("dd-MM-yyyy")}</b> at <b>{timeText}</b>. Kindly review and approve it at the earliest.</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Patient Name", Ticket[0].FullName),
                        new KeyValuePair<string, string>("Attender Name", Ticket[0].ContactPerson),
                        new KeyValuePair<string, string>("Attender Mobile", Ticket[0].ContactMobile),
                        new KeyValuePair<string, string>("Email", Ticket[0].Email),
                        new KeyValuePair<string, string>("Age", Ticket[0].Age),
                        new KeyValuePair<string, string>("Gender", Ticket[0].Gender),
                        new KeyValuePair<string, string>("Blood Group", Ticket[0].BLGName),
                        //new KeyValuePair<string, string>("Units of Blood", Ticket[0].UnitsofBloodId),
                        //new KeyValuePair<string, string>("Purpose", Ticket[0].Purpose),
                        new KeyValuePair<string, string>("Hospital Name", Ticket[0].HospitalName),
                        new KeyValuePair<string, string>("Hospital Address", Ticket[0].HospitalAddress),
                        new KeyValuePair<string, string>("State Name", Ticket[0].StateName),
                        new KeyValuePair<string, string>("District Name", Ticket[0].DistrictName),
                        new KeyValuePair<string, string>("City Name", Ticket[0].CityName),
                        new KeyValuePair<string, string>("Pincode", Ticket[0].Pincode),
                        new KeyValuePair<string, string>("Blood Request Date", Convert.ToDateTime(Ticket[0].BloodRequestDate).ToString("dd-MM-yyyy")),
                        new KeyValuePair<string, string>("Blood Request Time", Convert.ToDateTime(Ticket[0].RequestTime).ToString("hh:mm tt"))
                    };
                    sbContent.Append(BuildDataTable(items));
                    sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for your noble commitment and timely support!</p>");

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Blood Post Approval");
                    string Subject = $"Request for Blood Post Approval | {Ticket[0].FullName} | {Ticket[0].ContactMobile} | {DateTime.Now:dd-MMM-yyyy hh:mm tt}";

                    SendMail1CCC(Ticket[0].Email, bodyHtml, Subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                //exp.ExceptionHandler(ex);
                throw ex;
            }
        }

        #endregion 



        #region  EnquiryMailTo_BloodCustomer -- RambabuP-2024-08-08
        public dynamic EnquiryMailTo_BloodCustomers(string Email)
        {
            try
            {
                List<Doners> Ticket = new JavaScriptSerializer().Deserialize<List<Doners>>(Email);
                string str = Ticket[0].FullName ?? string.Empty;
                string CustomerName = str;
                if (!string.IsNullOrWhiteSpace(str))
                {
                    char[] a = str.Trim().ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    CustomerName = new string(a);
                }

                string donationDate = !string.IsNullOrWhiteSpace(Ticket[0].Dateofservice)
                    ? Ticket[0].Dateofservice.Trim()
                    : string.Empty;
                string hospitalName = !string.IsNullOrWhiteSpace(Ticket[0].HospitalName)
                    ? Ticket[0].HospitalName.Trim()
                    : (!string.IsNullOrWhiteSpace(Ticket[0].HsptName) ? Ticket[0].HsptName.Trim() : string.Empty);

                string location = !string.IsNullOrWhiteSpace(Ticket[0].HospitalAddress)
                    ? Ticket[0].HospitalAddress.Trim()
                    : string.Join(", ", new[] { Ticket[0].CityName, Ticket[0].DistrictName, Ticket[0].StateName }
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x.Trim()));

                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<!DOCTYPE html>");
                    sbContent.Append("<html lang=\"en\">");
                    sbContent.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                    sbContent.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                    sbContent.Append("<div style=\"max-width: 650px; padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Dear Admin,</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">A donor has submitted a blood donation record through the Let's Help app. The submission is awaiting verification and approval.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Please review the uploaded photograph and verify the donation details in the Admin Panel.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Donation Details</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">");
                    sbContent.Append($"Donor Name: {HttpUtility.HtmlEncode(CustomerName)}<br/>");
                    sbContent.Append($"Donation Date: {HttpUtility.HtmlEncode(donationDate)}<br/>");
                    sbContent.Append($"Hospital / Blood Bank: {HttpUtility.HtmlEncode(hospitalName)}<br/>");
                    sbContent.Append($"Location: {HttpUtility.HtmlEncode(location)}");
                    sbContent.Append("</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Warm regards,</p>");
                    sbContent.Append("<p style=\"margin: 0;\">Admin Team<br/>Let's Help Foundation</p>");
                    sbContent.Append("</div>");
                    sbContent.Append("</body>");
                    sbContent.Append("</html>");

                    string bodyHtml = sbContent.ToString();
                    string subject = $"Registration Donation Approval | {CustomerName} | {DateTime.Now:dd-MMM-yyyy}";

                    var Mail = SendMail2(Ticket[0].Email, bodyHtml, subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion


        #region  EnquiryMailTo_Admin -- Naushad-2024-08-08
        public dynamic EnquiryMailTo_Admin(string Email)
        {
            try
            {
                List<EnquiryInfo> Ticket = new JavaScriptSerializer().Deserialize<List<EnquiryInfo>>(Email);
                string str = Ticket[0].FullName;
                char[] a = str.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                string CustomerName = new string(a);
                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Hello,</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">A request to become a partner has been submitted by the following user:</p>");

                    var items = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Name", CustomerName),
                        new KeyValuePair<string, string>("Mobile", Ticket[0].Mobile),
                        new KeyValuePair<string, string>("Comments", Ticket[0].Comments)
                    };
                    sbContent.Append(BuildDataTable(items));
                    sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for your continuous dedication to our cause.</p>");

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Partner Request");
                    string subject = $"Become a Partner | {CustomerName} | {Ticket[0].Mobile} | {DateTime.Now:dd-MMM-yyyy hh:mm tt}";

                    var Mail = SendMail2(Ticket[0].Email, bodyHtml, subject);

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public dynamic MailTo_Admin(string Email)
        {
            try
            {
                List<Doners> Ticket = new JavaScriptSerializer().Deserialize<List<Doners>>(Email);
                string str = Ticket[0].FullName ?? string.Empty;
                string CustomerName = str;
                if (!string.IsNullOrWhiteSpace(str))
                {
                    char[] a = str.Trim().ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    CustomerName = new string(a);
                }

                string donorFirstName = !string.IsNullOrWhiteSpace(CustomerName)
                    ? CustomerName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0]
                    : string.Empty;
                string requesterName = !string.IsNullOrWhiteSpace(Ticket[0].CreatedByFullname)
                    ? Ticket[0].CreatedByFullname.Trim()
                    : string.Empty;
                string donorMobile = Ticket[0].Phonenumber ?? string.Empty;
                string donorEmail = Ticket[0].Email ?? string.Empty;

                string logoPath = GetAssetFilePath("logo.png");
                bool hasLocalLogo = !string.IsNullOrEmpty(logoPath) && File.Exists(logoPath);
                string logoSrc = hasLocalLogo ? "cid:letshelplogo" : "https://letshelp.in/webservices/Image/logo.png";

                string greeting = string.IsNullOrWhiteSpace(requesterName)
                    ? "Hello,"
                    : $"Hello {HttpUtility.HtmlEncode(requesterName)},";

                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append("<!DOCTYPE html>");
                    sbContent.Append("<html lang=\"en\">");
                    sbContent.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                    sbContent.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                    sbContent.Append("<div style=\"max-width: 650px; padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{greeting}</p>");
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">Good news! <strong>{HttpUtility.HtmlEncode(donorFirstName)}</strong> has accepted your blood request through the Let's Help platform.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Here are the donor's contact details:</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">");
                    sbContent.Append($"<strong>Donor Name:</strong> {HttpUtility.HtmlEncode(CustomerName)}<br/>");
                    sbContent.Append($"<strong>Mobile Number:</strong> {HttpUtility.HtmlEncode(donorMobile)}<br/>");
                    sbContent.Append($"<strong>Email:</strong> {HttpUtility.HtmlEncode(donorEmail)}");
                    sbContent.Append("</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">You can now contact the donor directly to coordinate the blood donation and discuss the necessary arrangements.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">We encourage you to get in touch with the donor as soon as possible.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Thank you for being part of the Let's Help community. Every connection brings hope to someone in need.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 24px 0;\"><strong>Together, let's build a future where no one has to wait for blood.</strong></p>");
                    sbContent.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"border-collapse: collapse; margin-top: 8px;\">");
                    sbContent.Append("<tr>");
                    sbContent.Append("<td style=\"padding: 0 16px 0 0; vertical-align: middle;\">");
                    sbContent.Append($"<img src=\"{logoSrc}\" alt=\"Let's Help\" width=\"110\" height=\"76\" style=\"width: 110px; height: 76px; display: block; border: 0;\" />");
                    sbContent.Append("</td>");
                    sbContent.Append("<td style=\"border-left: 2px solid #d32f2f; padding: 2px 0 2px 16px; vertical-align: middle; font-family: Arial, Helvetica, sans-serif;\">");
                    sbContent.Append("<div style=\"margin: 0 0 2px 0; font-size: 13px; color: #6b7280; line-height: 1.4;\">Warm regards,</div>");
                    sbContent.Append("<div style=\"margin: 0 0 3px 0; font-size: 17px; font-weight: 700; color: #1f2937; line-height: 1.3;\">Admin Team</div>");
                    sbContent.Append("<div style=\"margin: 0; font-size: 14px; font-weight: 700; color: #d32f2f; line-height: 1.3;\">Let's Help Foundation</div>");
                    sbContent.Append("</td>");
                    sbContent.Append("</tr>");
                    sbContent.Append("</table>");
                    sbContent.Append("</div>");
                    sbContent.Append("</body>");
                    sbContent.Append("</html>");

                    string bodyHtml = sbContent.ToString();
                    string subject = string.IsNullOrWhiteSpace(donorFirstName)
                        ? $"Good News! A Donor Has Accepted Your Blood Request | {DateTime.Now:dd-MMM-yyyy}"
                        : $"Good News! {donorFirstName} Has Accepted Your Blood Request | {DateTime.Now:dd-MMM-yyyy}";

                    if (hasLocalLogo)
                    {
                        List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                        byte[] logoBytes = File.ReadAllBytes(logoPath);

                        using (MemoryStream msLogo = new MemoryStream(logoBytes))
                        using (MailMessage mail = new MailMessage())
                        {
                            mail.From = new MailAddress(
                                listsmtpdetails[0].fromaddress,
                                "Let's Help",
                                Encoding.UTF8
                            );
                            mail.To.Add(Ticket[0].CreatedByEmail);
                            if (!string.IsNullOrEmpty(Ticket[0].Email) && Ticket[0].Email != "undefined")
                            {
                                mail.CC.Add(Ticket[0].Email);
                            }

                            mail.Subject = subject;
                            mail.IsBodyHtml = true;
                            mail.BodyEncoding = Encoding.UTF8;
                            mail.Priority = MailPriority.High;

                            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(bodyHtml, Encoding.UTF8, MediaTypeNames.Text.Html);
                            LinkedResource logoResource = new LinkedResource(msLogo, "image/png");
                            logoResource.ContentId = "letshelplogo";
                            logoResource.TransferEncoding = TransferEncoding.Base64;
                            htmlView.LinkedResources.Add(logoResource);
                            mail.AlternateViews.Add(htmlView);

                            SmtpClient smtp = new SmtpClient(listsmtpdetails[0].host);
                            smtp.Port = listsmtpdetails[0].port;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(
                                listsmtpdetails[0].fromaddress,
                                listsmtpdetails[0].frompassword
                            );
                            smtp.EnableSsl = true;
                            smtp.Send(mail);
                        }
                    }
                    else
                    {
                        var Mail = SendMailAccepted(Ticket[0].Email, Ticket[0].CreatedByEmail, bodyHtml, subject);
                    }

                    sbDesign.Clear();
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        public dynamic Sendmails_Remindertasks1(string taskJson)
        {
            try
            {
                // Deserialize the JSON into a list of PendingTasks
                List<Replying> tasksList = JsonConvert.DeserializeObject<List<Replying>>(taskJson);

                if (tasksList != null && tasksList.Count > 0)
                {
                    StringBuilder sbContent = new StringBuilder();
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear {tasksList[0].FullName},</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">We noticed that your availability status has been set to unavailable for over a month. If you are ready to help save lives again, please turn ON your availability status in your profile.</p>");
                    sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for your noble commitment and continued support!</p>");

                    string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Status Reminder");
                    var toEmail = tasksList.First().Email;
                    string Subject = "You are not available. | Let's help";
                    var mailResult = SendMail1CCC12(toEmail, bodyHtml, Subject);

                    sbDesign.Clear();

                    return "SUCCESS";
                }

                return "NO TASKS TO SEND";
            }
            catch (Exception ex)
            {
                // Handle the exception or log it
                exp.ExceptionHandler(ex);
                throw;
            }
        }

        #region EnquiryMailTo_BloodCustomer -- Upendra
        public dynamic BloodRequestMailtoDonor(string Email)
        {
            try
            {
                List<RequestInfo> Ticket = new JavaScriptSerializer().Deserialize<List<RequestInfo>>(Email);

                string jsonFirstName = null;
                string jsonHospitalLocation = null;
                try
                {
                    Newtonsoft.Json.Linq.JArray arr = Newtonsoft.Json.Linq.JArray.Parse(Email);
                    if (arr.Count > 0 && arr[0] is Newtonsoft.Json.Linq.JObject obj)
                    {
                        jsonFirstName = obj.GetValue("FirstName", StringComparison.OrdinalIgnoreCase)?.ToString();
                        jsonHospitalLocation = obj.GetValue("HospitalName", StringComparison.OrdinalIgnoreCase)?.ToString();
                        if (string.IsNullOrWhiteSpace(jsonHospitalLocation))
                        {
                            jsonHospitalLocation = obj.GetValue("HsptName", StringComparison.OrdinalIgnoreCase)?.ToString();
                        }
                        if (string.IsNullOrWhiteSpace(jsonHospitalLocation))
                        {
                            jsonHospitalLocation = obj.GetValue("HospitalAddress", StringComparison.OrdinalIgnoreCase)?.ToString();
                        }
                        if (string.IsNullOrWhiteSpace(jsonHospitalLocation))
                        {
                            jsonHospitalLocation = obj.GetValue("Location", StringComparison.OrdinalIgnoreCase)?.ToString();
                        }
                    }
                }
                catch { }

                string donorName = Ticket[0].DonorName != null ? Ticket[0].DonorName.Trim() : string.Empty;
                string firstName = !string.IsNullOrWhiteSpace(jsonFirstName)
                    ? jsonFirstName.Trim()
                    : (!string.IsNullOrWhiteSpace(donorName)
                        ? donorName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0]
                        : "Donor");

                string bloodGroup = Ticket[0].BLGName != null ? Ticket[0].BLGName.Trim() : string.Empty;
                string requesterName = Ticket[0].UserName != null ? Ticket[0].UserName.Trim() : string.Empty;
                string requesterMobile = Ticket[0].Mobile != null ? Ticket[0].Mobile.Trim() : string.Empty;
                string city = Ticket[0].CityName != null ? Ticket[0].CityName.Trim() : string.Empty;
                string hospitalLocation = !string.IsNullOrWhiteSpace(jsonHospitalLocation)
                    ? jsonHospitalLocation.Trim()
                    : city;

                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<!DOCTYPE html>");
                sbContent.Append("<html lang=\"en\">");
                sbContent.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                sbContent.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbContent.Append("<div style=\"max-width: 650px; padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">Dear {HttpUtility.HtmlEncode(firstName)},</p>");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">Someone in your area urgently needs {HttpUtility.HtmlEncode(bloodGroup)} blood. Your willingness to donate could make a life-saving difference.<br/>If you are available to donate, open the Let's Help app and respond to this request.</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Even if you are unable to donate, sharing this request with others who may be able to help could make a difference.</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Blood Request Details</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">");
                sbContent.Append($"Blood Group: {HttpUtility.HtmlEncode(bloodGroup)}<br/>");
                sbContent.Append($"Requested By: {HttpUtility.HtmlEncode(requesterName)}<br/>");
                sbContent.Append($"Contact Number: {HttpUtility.HtmlEncode(requesterMobile)}<br/>");
                sbContent.Append($"City: {HttpUtility.HtmlEncode(city)}<br/>");
                sbContent.Append($"Hospital / Location: {HttpUtility.HtmlEncode(hospitalLocation)}");
                sbContent.Append("</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Thank you for being part of the Let's Help community.</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Together, let's build a future where no one has to wait for blood.</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Warm regards,</p>");
                sbContent.Append("<p style=\"margin: 0;\">Admin Team<br/>Let's Help Foundation</p>");
                sbContent.Append("</div>");
                sbContent.Append("</body>");
                sbContent.Append("</html>");

                string bodyHtml = sbContent.ToString();
                string subject = $"Urgent Blood Request: {bloodGroup} Needed in {city}";
                var Mail = SendMail3(Ticket[0].ToMail, Ticket[0].FromMail, bodyHtml, subject);

                sbDesign.Clear();

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SendRejectionMail --Venkat
        public dynamic SendRejectionMail(List<Doners> Details1)
        {
            try
            {
                StringBuilder sbContent = new StringBuilder();

                for (int i = 0; i < Details1.Count; i++)
                {
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear {Details1[i].FullName},</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">We truly appreciate your willingness to donate blood and support this noble cause.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">However, after reviewing your submission, we regret to inform you that your request could not be approved at this time.</p>");
                    sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">Please don't be discouraged—your kindness and intent to help are deeply valued. We encourage you to participate in future donation drives and continue inspiring others with your spirit of giving.</p>");
                    sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #374151;\">Thank you once again for stepping forward to make a difference. We hope to see your participation in upcoming donation drives.</p>");
                }

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Donation Submission Update");
                string Subject = "Your Blood Donation Submission was Rejected";

                // Send mail without attachment
                SendMail1CC(Details1[0].Email, bodyHtml, Subject, null);

                return "Success";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                saveExceptions((ex.Message + ex.StackTrace).ToString(), "1", "Webapi");
                throw ex;
            }
        }
        #endregion

        #region SendForgotPasswordOTP ---Asif
        public string SendForgotPasswordOTP(string Email, string OTP, string Name)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                var smtpDetails = listsmtpdetails[0];

                string displayName = !string.IsNullOrWhiteSpace(Name) ? Name.Trim() : "User";
                string encodedName = HttpUtility.HtmlEncode(displayName);
                string encodedOtp = HttpUtility.HtmlEncode(OTP ?? string.Empty);

                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<!DOCTYPE html>");
                sbContent.Append("<html lang=\"en\">");
                sbContent.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                sbContent.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbContent.Append("<div style=\"max-width: 650px; padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 700; color: #111827;\">Dear {encodedName},</p>");
                sbContent.Append("<p style=\"margin: 0 0 18px 0; line-height: 1.5; color: #222222;\">You have requested to change the email address associated with your Let's Help account.<br/>Please use the One-Time Password (OTP) below to verify your new email address and proceed:</p>");
                sbContent.Append("<div style=\"margin: 18px 0 20px 0; padding: 20px 16px; background-color: #ffffff; border: 1.5px dashed #d32f2f; border-radius: 8px; text-align: center;\">");
                sbContent.Append("<div style=\"font-size: 13px; font-weight: 700; color: #111827; text-transform: uppercase; letter-spacing: 0.8px; margin-bottom: 10px;\">ONE-TIME PASSWORD (OTP)</div>");
                sbContent.Append($"<div style=\"font-size: 36px; font-weight: 800; color: #d32f2f; letter-spacing: 8px; line-height: 1.2; margin-bottom: 8px;\">{encodedOtp}</div>");
                sbContent.Append("<div style=\"font-size: 13px; color: #6b7280;\">Valid for 10 minutes</div>");
                sbContent.Append("</div>");
                sbContent.Append("<p style=\"margin: 0; line-height: 1.5; color: #222222;\">This OTP is valid for 10 minutes. If you did not initiate this request, please disregard this email or contact support immediately.</p>");
                sbContent.Append("</div>");
                sbContent.Append("</body>");
                sbContent.Append("</html>");

                MailMessage mail = new MailMessage();

                mail.From = new MailAddress(
                    smtpDetails.fromaddress,
                    "Let's Help",
                    Encoding.UTF8
                );

                mail.To.Add(Email);

                mail.Subject = $"Verify Your New Email Address – Let's Help Foundation | {DateTime.Now:dd-MMM-yyyy}";
                mail.IsBodyHtml = true;
                mail.BodyEncoding = Encoding.UTF8;
                mail.Body = sbContent.ToString();

                SmtpClient smtp = new SmtpClient(smtpDetails.host, smtpDetails.port);
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                    smtpDetails.fromaddress,
                    smtpDetails.frompassword
                );
                smtp.EnableSsl = smtpDetails.enableSsl ?? false;

                smtp.Send(mail);

                return "OTP_SENT";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion

        #region SendEmailChangeOTP ---Asif
        public string SendEmailChangeOTP(string Email, string OTP, string Name)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                var smtpDetails = listsmtpdetails[0];

                MailMessage mail = new MailMessage();

                mail.From = new MailAddress(
                    smtpDetails.fromaddress,
                    "Let's Help",
                    Encoding.UTF8
                );

                mail.To.Add(Email);
                mail.Subject = $"Email Change Verification OTP: {OTP}";
                mail.IsBodyHtml = true;

                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear " + Name + ",</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">You have requested to change your email address. Please use the One-Time Password (OTP) below to verify your new email address:</p>");
                sbContent.Append(BuildOtpBox(OTP));
                sbContent.Append("<p style=\"margin: 16px 0 0 0; font-size: 13px; color: #6b7280; line-height: 1.5;\">This OTP is valid for 10 minutes. If you did not initiate this change request, please disregard this email.</p>");

                mail.Body = WrapEmailTemplate(sbContent.ToString(), "Email Verification");

                SmtpClient smtp = new SmtpClient(smtpDetails.host, smtpDetails.port);
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                    smtpDetails.fromaddress,
                    smtpDetails.frompassword
                );
                smtp.EnableSsl = smtpDetails.enableSsl ?? false;

                smtp.Send(mail);

                return "OTP_SENT";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion


        #region SendDonorSearchApprovalMail

        public dynamic SendDonorSearchApprovalMail(string Email, string AdminComments, string fullname)
        {
            try
            {
                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<p style=\"margin: 0 0 16px 0; font-size: 15px; font-weight: 600; color: #111827;\">Dear " + fullname + ",</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">We are pleased to inform you that your donor search restriction removal request has been <b>approved</b> by the Let's Help administration team.</p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0; line-height: 1.6; color: #374151;\">Your request has been reviewed, and the approval has been processed successfully.</p>");

                if (!string.IsNullOrWhiteSpace(AdminComments))
                {
                    string encodedComments = System.Web.HttpUtility.HtmlEncode(AdminComments)
                        .Replace("\r\n", "<br/>")
                        .Replace("\n", "<br/>");

                    sbContent.Append("<div style=\"margin: 18px 0; padding: 14px 18px; background-color: #f9fafb; border-left: 4px solid #d7127b; border-radius: 4px;\">");
                    sbContent.Append("<span style=\"display: block; font-weight: 600; color: #111827; margin-bottom: 6px;\">Admin Comments:</span>");
                    sbContent.Append($"<span style=\"color: #4b5563; line-height: 1.6;\">{encodedComments}</span>");
                    sbContent.Append("</div>");
                }

                sbContent.Append("<p style=\"margin: 16px 0 0 0; line-height: 1.6; color: #374151;\">Thank you for being part of our blood donation community and supporting our mission to help people in need. If you have any questions, please feel free to contact our support team.</p>");

                string bodyHtml = WrapEmailTemplate(sbContent.ToString(), "Request Approved");
                string Subject = "Your Donor Search Restriction Request Has Been Approved";

                // Send approval email without attachment
                SendMail1CC(
                    Email,
                    bodyHtml,
                    Subject,
                    null
                );

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);

                saveExceptions(
                    (ex.Message + ex.StackTrace).ToString(),
                    "1",
                    "Webapi"
                );

                throw;
            }
        }

        #endregion

        #region SendApprovalMail1CC

        public string SendApprovalMail1CC(string Email, string sbDesign, string Subject)
        {
            try
            {
                List<SmtpDetails> listsmtpdetails = GetMailsmtpdetails();
                var smtpDetails = listsmtpdetails[0];
                MailMessage mail = new MailMessage();
                // FROM
                mail.From = new MailAddress(smtpDetails.fromaddress, "Let's Help", Encoding.UTF8);

                // User email
                if (!string.IsNullOrWhiteSpace(Email) && Email != "undefined")
                {
                    mail.To.Add(Email);
                }
                else
                {
                    throw new Exception("User email is missing");
                }

                // Admin email in CC
                if (!string.IsNullOrWhiteSpace(smtpDetails.ToAddress))
                {
                    mail.CC.Add(smtpDetails.ToAddress);
                }

                // Email details
                mail.Subject = Subject;
                mail.IsBodyHtml = true;
                mail.Body = sbDesign;
                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.High;

                // SMTP configuration
                using (SmtpClient smtp = new SmtpClient(smtpDetails.host))
                {
                    smtp.Port = smtpDetails.port;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(
                        smtpDetails.fromaddress,
                        smtpDetails.frompassword
                    );
                    smtp.EnableSsl = true;

                    smtp.Send(mail);
                }

                mail.Dispose();

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                throw;
            }
        }

        #endregion


        #region EnquiryMailTo_BloodCustomer -- Upendra
        public dynamic EnquiryMailTo_BloodCustomerr(string email, string fullname, string phonenumber, string type, string comments, string userProtalID, string attachmentPath = null)
        {
            try
            {
                string displayName = !string.IsNullOrWhiteSpace(fullname) ? fullname.Trim() : "User";
                string portalId = !string.IsNullOrWhiteSpace(userProtalID) ? userProtalID.Trim() : string.Empty;
                string memberIdSuffix = !string.IsNullOrWhiteSpace(portalId) ? $" - ({portalId})" : string.Empty;
                string cleanType = !string.IsNullOrWhiteSpace(type) ? type.Trim() : string.Empty;
                string normalizedType = cleanType.ToLowerInvariant();

                string encodedName = HttpUtility.HtmlEncode(displayName);
                string encodedEmail = HttpUtility.HtmlEncode(!string.IsNullOrWhiteSpace(email) ? email.Trim() : string.Empty);
                string encodedPhone = HttpUtility.HtmlEncode(!string.IsNullOrWhiteSpace(phonenumber) ? phonenumber.Trim() : string.Empty);
                string encodedMessage = !string.IsNullOrWhiteSpace(comments)
                    ? HttpUtility.HtmlEncode(comments.Trim()).Replace("\r\n", "<br/>").Replace("\n", "<br/>")
                    : "-";

                string supportGreeting = "Hi Support Team,";
                string subjectPrefix;
                string introLine;
                string detailsHeading;
                string supportActionLine;
                string userAckLine;
                string userClosingLine;
                string userExtraLine = null;

                if (normalizedType == "complain" || normalizedType == "complaint")
                {
                    subjectPrefix = "Complaint";
                    introLine = $"We have received a complaint from {encodedName} regarding the following:";
                    detailsHeading = "Complaint Details:";
                    supportActionLine = "Support Team, please review this complaint and take the necessary action. Keep the user informed of the progress and resolution.";
                    userAckLine = "Thank you for bringing this matter to our attention. We understand your concern and have forwarded your complaint to our Support Team for review. They will look into the matter and work towards resolving it as promptly as possible.";
                    userClosingLine = "We appreciate you taking the time to share your concern with us.";
                }
                else if (normalizedType == "app issues" || normalizedType == "app issue")
                {
                    subjectPrefix = "App Issue";
                    introLine = $"We have received an app-related issue report from {encodedName}.";
                    detailsHeading = "Issue Details:";
                    supportActionLine = "Support Team, kindly investigate the reported issue, identify the cause and take the necessary steps to resolve it. Keep the user informed of any updates.";
                    userAckLine = "Thank you for reporting this issue. We have shared the details with our Support Team, who will investigate the matter and work towards resolving it as promptly as possible.";
                    userClosingLine = "We appreciate your patience and for helping us improve the Let's Help app.";
                }
                else if (normalizedType == "feedback")
                {
                    supportGreeting = "Support Team,";
                    subjectPrefix = "Feedback";
                    introLine = $"We have received feedback from {encodedName} regarding Let's Help.";
                    detailsHeading = "Feedback Shared:";
                    supportActionLine = "Support Team, please review the feedback and share it with the relevant team for consideration and any necessary action.";
                    userAckLine = "Thank you for taking the time to share your feedback with us. We truly value your suggestions and appreciate your effort in helping us improve the Let's Help platform.";
                    userClosingLine = "We have shared your feedback with our team for review and consideration.";
                    userExtraLine = "Your feedback matters to us!";
                }
                else
                {
                    subjectPrefix = (string.IsNullOrEmpty(normalizedType) || normalizedType == "other" || normalizedType == "general enquiry")
                        ? "General Enquiry"
                        : cleanType;
                    introLine = $"We have received an enquiry from {encodedName} through the Let's Help Contact Us page.";
                    detailsHeading = "Message Details:";
                    supportActionLine = "Support Team, kindly review the message and take the necessary action. If a response or further clarification is required, coordinate directly with the user.";
                    userAckLine = "Thank you for reaching out to Let's Help Foundation. We have forwarded your message to our Support Team for review. They will look into your enquiry and get back to you if any further information or clarification is required.";
                    userClosingLine = "We appreciate your interest in connecting with us.";
                }

                string subject = $"{subjectPrefix} – {displayName}{memberIdSuffix} | {DateTime.Now:dd-MMM-yyyy}";

                StringBuilder sbContent = new StringBuilder();
                sbContent.Append("<!DOCTYPE html>");
                sbContent.Append("<html lang=\"en\">");
                sbContent.Append("<head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
                sbContent.Append("<body style=\"margin: 0; padding: 0; background-color: #ffffff; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbContent.Append("<div style=\"padding: 8px 0; font-family: Arial, Helvetica, sans-serif; font-size: 14px; line-height: 1.5; color: #222222;\">");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{supportGreeting}</p>");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{introLine}</p>");
                sbContent.Append($"<p style=\"margin: 0 0 12px 0;\"><strong>{detailsHeading}</strong></p>");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{encodedMessage}</p>");
                sbContent.Append("<p style=\"margin: 0 0 12px 0;\"><strong>User Contact Details:</strong></p>");
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">");
                sbContent.Append($"Name: {encodedName}<br/>");
                sbContent.Append($"Email: {encodedEmail}<br/>");
                sbContent.Append($"Mobile: {encodedPhone}");
                sbContent.Append("</p>");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{supportActionLine}</p>");
                sbContent.Append("<hr style=\"border: 0; border-top: 1px solid #9ca3af; margin: 18px 0;\" />");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\"><strong>Dear {encodedName},</strong></p>");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{userAckLine}</p>");
                sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{userClosingLine}</p>");
                if (!string.IsNullOrEmpty(userExtraLine))
                {
                    sbContent.Append($"<p style=\"margin: 0 0 16px 0;\">{userExtraLine}</p>");
                }
                sbContent.Append("<p style=\"margin: 0 0 16px 0;\">Warm regards,</p>");
                sbContent.Append("<p style=\"margin: 0;\"><strong>Admin Team</strong><br/>Let's Help Foundation</p>");
                sbContent.Append("</div>");
                sbContent.Append("</body>");
                sbContent.Append("</html>");

                var result = SendMail4(null, email, sbContent.ToString(), subject, attachmentPath);

                return result;
            }
            catch (Exception ex)
            {
                exp.ExceptionHandler(ex);
                saveExceptions((ex.Message + ex.StackTrace).ToString(), "1", "Webapi");
                throw;
            }
        }

        public dynamic EnquiryMailTo_BloodCustomerr()
        {
            var email = System.Web.HttpContext.Current.Request.Form["EmailID"];
            var fullname = System.Web.HttpContext.Current.Request.Form["Fullname"];
            var phonenumber = System.Web.HttpContext.Current.Request.Form["Phonenumber"];
            var type = System.Web.HttpContext.Current.Request.Form["Type"];
            var comments = System.Web.HttpContext.Current.Request.Form["Comments"];
            var userProtalID = System.Web.HttpContext.Current.Request.Form["UserProtalID"];
            var attachmentPath = System.Web.HttpContext.Current.Request.Form["AttachmentPath"];

            return EnquiryMailTo_BloodCustomerr(email, fullname, phonenumber, type, comments, userProtalID, attachmentPath);
        }
        #endregion


        #region Email Template Helpers -- Standardized Design
        private string GetEmailFooter()
        {
            return @"
                <div style=""margin-top: 32px; padding-top: 20px; border-top: 1px solid #e5e7eb; font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; font-size: 14px; line-height: 1.6; color: #4b5563;"">
                    <p style=""margin: 0 0 4px 0; color: #6b7280;"">Best Regards,</p>
                    <p style=""margin: 0 0 2px 0; font-weight: 700; color: #111827; font-size: 15px;"">Let's Help Foundation</p>
                    <p style=""margin: 0 0 10px 0; font-size: 12px; font-style: italic; color: #888888;"">Together, for a noble cause.</p>
                    <p style=""margin: 0 0 4px 0;""><a href=""https://letshelp.in"" style=""color: #d7127b; text-decoration: none; font-weight: 500;"">https://letshelp.in</a></p>
                    <p style=""margin: 0; color: #4b5563; font-weight: 500;"">+91 8974569845</p>
                </div>";
        }

        private string WrapEmailTemplate(string contentHtml, string headerBadge = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>");
            sb.Append("<html lang=\"en\">");
            sb.Append("<head>");
            sb.Append("<meta charset=\"UTF-8\">");
            sb.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
            sb.Append("<title>Let's Help</title>");
            sb.Append("</head>");
            sb.Append("<body style=\"margin: 0; padding: 0; background-color: #f4f6f8; font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; -webkit-font-smoothing: antialiased;\">");
            sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"background-color: #f4f6f8; padding: 24px 12px;\">");
            sb.Append("<tr>");
            sb.Append("<td align=\"center\">");
            sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"max-width: 600px; background-color: #ffffff; border-radius: 8px; border: 1px solid #e5e7eb; overflow: hidden; box-shadow: 0 2px 6px rgba(0,0,0,0.04);\">");
            sb.Append("<tr>");
            sb.Append("<td style=\"background: linear-gradient(135deg, #d7127b 0%, #a00d5c 100%); background-color: #d7127b; padding: 18px 28px; text-align: left;\">");
            sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">");
            sb.Append("<tr>");
            sb.Append("<td style=\"color: #ffffff; font-size: 20px; font-weight: 700; letter-spacing: 0.5px;\">Let's Help</td>");
            if (!string.IsNullOrWhiteSpace(headerBadge))
            {
                sb.Append($"<td align=\"right\" style=\"color: #fce7f3; font-size: 13px; font-weight: 500;\">{headerBadge}</td>");
            }
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style=\"padding: 28px 28px 24px 28px; font-size: 14px; line-height: 1.6; color: #374151;\">");
            sb.Append(contentHtml);
            sb.Append(GetEmailFooter());
            sb.Append("</td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");
            return sb.ToString();
        }

        private string BuildDataTable(List<KeyValuePair<string, string>> items)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"margin: 18px 0; border: 1px solid #e5e7eb; border-radius: 6px; overflow: hidden; font-size: 14px; border-collapse: separate;\">");
            for (int i = 0; i < items.Count; i++)
            {
                string bg = (i % 2 == 0) ? "#f9fafb" : "#ffffff";
                string borderBottom = (i == items.Count - 1) ? "none" : "1px solid #e5e7eb";
                sb.Append($"<tr style=\"background-color: {bg};\">");
                sb.Append($"<td style=\"padding: 10px 14px; width: 35%; font-weight: 600; color: #4b5563; border-bottom: {borderBottom}; vertical-align: top;\">{items[i].Key}</td>");
                sb.Append($"<td style=\"padding: 10px 14px; color: #111827; border-bottom: {borderBottom}; vertical-align: top;\">{items[i].Value}</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table>");
            return sb.ToString();
        }

        private string BuildOtpBox(string otp)
        {
            return $@"
                <div style=""margin: 20px 0; padding: 18px; background-color: #fdf2f8; border: 1px dashed #f472b6; border-radius: 8px; text-align: center;"">
                    <span style=""display: block; font-size: 12px; font-weight: 600; color: #be185d; text-transform: uppercase; letter-spacing: 1px; margin-bottom: 6px;"">One-Time Password (OTP)</span>
                    <span style=""display: inline-block; font-size: 32px; font-weight: 800; color: #d7127b; letter-spacing: 6px; font-family: 'Courier New', Courier, monospace;"">{otp}</span>
                    <span style=""display: block; font-size: 12px; color: #9ca3af; margin-top: 8px;"">Valid for 10 minutes</span>
                </div>";
        }

        private string BuildActionButton(string url, string text)
        {
            return $@"
                <div style=""text-align: center; margin: 24px 0;"">
                    <a href=""{url}"" style=""display: inline-block; padding: 12px 28px; font-size: 14px; font-weight: 600; color: #ffffff; background-color: #d7127b; border-radius: 6px; text-decoration: none; box-shadow: 0 2px 4px rgba(215, 18, 123, 0.25);"">{text}</a>
                </div>";
        }
        #endregion
    }
}








