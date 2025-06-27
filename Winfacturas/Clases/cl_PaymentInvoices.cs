using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
   public class cl_PaymentInvoices
    {
        private int _DocEntry = 0;
        private int _DocNum = 0;
        private decimal _SumApplied = 0;
        private decimal _AppliedSys = 0;
        private int _InstallmentId = 1;

        public int DocEntry { get => _DocEntry; set => _DocEntry = value; }
        public int DocNum { get => _DocNum; set => _DocNum = value; }
        public decimal SumApplied { get => _SumApplied; set => _SumApplied = value; }
        public decimal AppliedSys { get => _AppliedSys; set => _AppliedSys = value; }
        public int InstallmentId { get => _InstallmentId; set => _InstallmentId = value; }
    }
}
