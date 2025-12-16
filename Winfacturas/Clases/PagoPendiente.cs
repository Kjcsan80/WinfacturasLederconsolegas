using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public class PagoPendiente
    {
        public int IdControl;
        public int DocEntryFactura;
        public string CardCode;
        public decimal Monto;
        public DateTime Fecha;
        public string TipoPago;
        public int Empresa;
    }
}
