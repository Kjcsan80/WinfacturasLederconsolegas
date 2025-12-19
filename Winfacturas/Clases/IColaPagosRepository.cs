using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public interface IColaPagosRepository
    {
        Task InsertarFacturaPendientePagoAsync(
    string numAtCard,
    int empresa,
    string cardCode,
    decimal docTotal,
    DateTime docDate,
    string paymentType,
    int docEntrySap,
    string ccv,
    string consecutivo
);


        Task<List<FacturaPendientePago>> ObtenerPendientesAsync(int empresa, int max = 10);

        Task MarcarPagoProcesadoAsync(int id);

        Task MarcarErrorAsync(int id, string error);
    }


}
