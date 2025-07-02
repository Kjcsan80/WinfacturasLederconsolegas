using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{

    public class CL_PaymentCreditCard
    {
        [JsonProperty("LineNum")]
        public int LineNum { get; set; } = 0;

        [JsonProperty("CreditCard")]
        public int CreditCard { get; set; } // Tipo de tarjeta (ID)

        [JsonProperty("CreditAcct")]
        public string CreditAcct { get; set; } // Cuenta contable

        [JsonProperty("CreditCardNumber")]
        public string CreditCardNumber { get; set; } // Últimos 4 dígitos

        [JsonProperty("CardValidUntil")]
        public DateTime? CardValidUntil { get; set; } // Fecha de expiración

        [JsonProperty("VoucherNum")]
        public string VoucherNum { get; set; } // Número de voucher/autorización

        [JsonProperty("OwnerIdNum")]
        public string OwnerIdNum { get; set; } // Identificación del titular

        [JsonProperty("OwnerPhone")]
        public string OwnerPhone { get; set; } // Teléfono del titular

        [JsonProperty("PaymentMethodCode")]
        public int PaymentMethodCode { get; set; } // Código método de pago

        [JsonProperty("NumOfPayments")]
        public int NumOfPayments { get; set; } = 1; // Número de pagos

        [JsonProperty("FirstPaymentDue")]
        public DateTime? FirstPaymentDue { get; set; } // Fecha primer pago

        [JsonProperty("FirstPaymentSum")]
        public decimal FirstPaymentSum { get; set; } // Monto primer pago

        [JsonProperty("AdditionalPaymentSum")]
        public decimal AdditionalPaymentSum { get; set; } = 0; // Montos adicionales

        [JsonProperty("CreditSum")]
        public decimal CreditSum { get; set; } // Total acreditado

        [JsonProperty("CreditCur")]
        public string CreditCur { get; set; } = "USD"; // Moneda

        [JsonProperty("CreditRate")]
        public decimal CreditRate { get; set; } = 0; // Tasa de interés

        [JsonProperty("ConfirmationNum")]
        public string ConfirmationNum { get; set; } // Número de confirmación

        [JsonProperty("NumOfCreditPayments")]
        public int NumOfCreditPayments { get; set; } = 1; // Número de cuotas

        [JsonProperty("CreditType")]
        public string CreditType { get; set; } = "cr_Regular"; // cr_Regular, cr_Revolving

        [JsonProperty("SplitPayments")]
        public string SplitPayments { get; set; } = "tNO"; // tYES o tNO

        // Campos personalizados (UDF)
        [JsonProperty("U_MONTO_BASE")]
        public decimal UMontoBase { get; set; }

        [JsonProperty("U_REPL_NUM_RETE")]
        public string UReplNumRete { get; set; }

        [JsonProperty("U_NUM_VOUCHER")]
        public string UNumVoucher { get; set; }

        [JsonProperty("U_CXS_NUM_RETE")]
        public string UCxsNumRete { get; set; }

        [JsonProperty("U_CXS_NUM_AUTO_RETE")]
        public string UCxsNumAutoRete { get; set; }

        [JsonProperty("U_CXS_SER_PTO_RET")]
        public string UCxsSerPtoRet { get; set; }

        [JsonProperty("U_CXS_NUM_LOTE")]
        public string UCxsNumLote { get; set; }

        [JsonProperty("U_CXS_NUM_VOUCHER")]
        public string UCxsNumVoucher { get; set; }

        [JsonProperty("U_CXS_AUT_VOUCHER")]
        public string UCxsAutVoucher { get; set; }

        [JsonProperty("U_Exx_SN_Tip_Finan")]
        public string UExxSnTipFinan { get; set; }

        [JsonProperty("U_CXS_TIPO_CREDITO")]
        public string UCxsTipoCredito { get; set; }

        [JsonProperty("U_CXS_MONTO_BASE")]
        public decimal UCxsMontoBase { get; set; }

        [JsonProperty("U_TipoCompSRI")]
        public string UTipoCompSRI { get; set; } // Ej: "18"

        [JsonProperty("U_Exx_Forma_Pago")]
        public string UExxFormaPago { get; set; }

        [JsonProperty("U_CXS_FORMA_PAGO")]
        public string UCxsFormaPago { get; set; }

        // Método para validar los datos requeridos
        public void Validate()
        {
            if (CreditCard <= 0)
                throw new ArgumentException("El tipo de tarjeta es requerido");

            if (string.IsNullOrWhiteSpace(CreditAcct))
                throw new ArgumentException("La cuenta contable es requerida");

            if (CreditSum <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero");
        }
    }


}
