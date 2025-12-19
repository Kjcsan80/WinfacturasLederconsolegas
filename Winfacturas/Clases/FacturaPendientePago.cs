using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public class FacturaPendientePago
    {
        public int Id { get; set; }
        public string NumAtCard { get; set; }
        public int DocEntrySap { get; set; }
        public string CardCode { get; set; }
        public decimal DocTotal { get; set; }
        public DateTime DocDate { get; set; }
        public string PaymentType { get; set; }
        public int Empresa { get; set; }
        public int Intentos { get; set; }

        public string CCV { get; set; }

    }

}
