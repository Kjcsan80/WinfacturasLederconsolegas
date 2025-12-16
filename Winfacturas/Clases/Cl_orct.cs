using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
   public class Cl_orct
    {


        private DateTime _DocDate;
       
        private string _CardCode = "";
        private string _CheckAccount = "";
        private DateTime _TaxDate;
        private int _Series = 0;
        private int _AtcEntry = 0;
        private string _CashAccount = "";
        private decimal _CashSum = 0;
   

        public string CashAccount { get => _CashAccount; set => _CashAccount = value; }
        public DateTime DocDate { get => _DocDate; set => _DocDate = value; }
        public string CardCode { get => _CardCode; set => _CardCode = value; }
        public string CheckAccount { get => _CheckAccount; set => _CheckAccount = value; }
        public DateTime TaxDate { get => _TaxDate; set => _TaxDate = value; }
        public int Series { get => _Series; set => _Series = value; }
        public decimal CashSum { get => _CashSum; set => _CashSum = value; }
        public int AtcEntry { get => _AtcEntry; set => _AtcEntry = value; }

    }
}
