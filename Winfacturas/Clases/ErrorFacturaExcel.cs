using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public class ErrorFacturaExcel
    {
        public DateTime FechaRegistro { get; set; }
        public string Error { get; set; }

        public string DocDate { get; set; }
        public string DocDueDate { get; set; }
        public string TaxDate { get; set; }
        public string CardCode { get; set; }
        public string NumAtCard { get; set; }
        public int Series { get; set; }
        public string Comments { get; set; }
        public string JournalMemo { get; set; }
        public string U_Exx_IP_Pago { get; set; }
        public string U_tipo_comprob { get; set; }
        public string U_NUM_AUTOR { get; set; }
        public string FederalTaxID { get; set; }
        public string U_EXX_SISTEMA { get; set; }
        public string U_EXX_PV { get; set; }
        public decimal DocTotal { get; set; }
        public string U_SER_EST { get; set; }
        public string U_SER_PE { get; set; }
        public string U_DOC_DECLARABLE { get; set; }
        public string FolioPrefixString { get; set; }
        public string FolioNumber { get; set; }
    }
}
