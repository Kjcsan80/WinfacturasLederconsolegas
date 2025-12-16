using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Modelo
{

    public class Login_
    {
        private string _user = "";
        private string _password = "";
        private string _url = "";
        private string _bases = "";
        private string _sesiones = "";
        public string user { get => _user; set => _user = value; }
        public string password { get => _password; set => _password = value; }
        public string url { get => _url; set => _url = value; }
        public string bases { get => _bases; set => _bases = value; }
        public string sesiones { get => _sesiones; set => _sesiones = value; }



    }


}
