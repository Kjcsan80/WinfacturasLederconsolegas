using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft;

namespace Winfacturas
{
    public class cl_login
    {
        private string _user = ConfigurationManager.AppSettings["User"];
        private string _password = ConfigurationManager.AppSettings["Password"];
        private string _url = ConfigurationManager.AppSettings["Servidor"];
        private string _bases = ConfigurationManager.AppSettings["Bases"];
        private string _sesiones = "";

        public string user { get => _user; set => _user = value; }
        public string password { get => _password; set => _password = value; }
        public string url { get => _url; set => _url = value; }
        public string bases { get => _bases; set => _bases = value; }
        public string sesiones { get => _sesiones; set => _sesiones = value; }
        private static void cl_Logout(string urls, string sessionId)
        {
            string logoutUrl = urls + "/b1s/v1/Logout";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(logoutUrl);
                request.Method = "POST";
                request.Accept = "application/json";
                request.Headers.Add("Cookie", $"B1SESSION={sessionId}");

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    if (response.StatusCode == HttpStatusCode.NoContent
                        || response.StatusCode == HttpStatusCode.OK)
                    {
                        Console.WriteLine("Logged out successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Logout failed. Status code: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred during logout: " + ex.Message);
            }
        }



    }
}
