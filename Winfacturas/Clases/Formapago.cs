using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{

    public class FormaPago
    {
        public long Id { get; set; }
        public string IdFactura { get; set; }
        public string Serie { get; set; }
        public int IdFormaPago { get; set; }
        public string FormaPagoNombre { get; set; }
        public int CodFormaPago { get; set; }
        public decimal RedValorTotal { get; set; }
        public decimal ValorFormaPago { get; set; }
        public decimal ValorRecibido { get; set; }
        public int Empresa { get; set; }
    }


}
