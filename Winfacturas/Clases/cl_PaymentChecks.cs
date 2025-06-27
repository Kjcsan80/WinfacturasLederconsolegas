using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
   public  class cl_PaymentChecks
    {

        private DateTime _DueDate;
        private string _CheckNumber = "";
        private string _BankCode = "";
        private string _Details = "";
        private decimal _CheckSum = 0;
        private string _Currency = "USD";
        private string _CountryCode = "EC";
        private string _CheckAccount = "";
        private string _U_POSTFECHADO = "S";

        public DateTime DueDate { get => _DueDate; set => _DueDate = value; }
        public string CheckNumber { get => _CheckNumber; set => _CheckNumber = value; }
        public string BankCode { get => _BankCode; set => _BankCode = value; }
        public string Details { get => _Details; set => _Details = value; }
        public decimal CheckSum { get => _CheckSum; set => _CheckSum = value; }
        public string Currency { get => _Currency; set => _Currency = value; }
        public string CountryCode { get => _Currency; set => _Currency = value; }
        public string CheckAccount { get => _CheckAccount; set => _CheckAccount = value; }
        public string U_POSTFECHADO { get => _U_POSTFECHADO; set => _U_POSTFECHADO = value; }

    }
}
