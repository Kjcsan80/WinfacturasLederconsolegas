using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public class PaymentConfig
    {
        public string TipoPago { get; set; }      // Efectivo, Transferencia, Cheque, TarjetaCredito
        public string CuentaContable { get; set; } // Cuenta contable en SAP
        public int Series { get; set; }           // Serie de pago
        public int CreditCardId { get; set; }     // Id tarjeta SAP (solo para TarjetaCredito)
    }



}
