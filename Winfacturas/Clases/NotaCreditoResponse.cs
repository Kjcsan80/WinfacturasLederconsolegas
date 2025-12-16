using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Winfacturas.Clases
{
    public class NotaCreditoResponse
    {
        [JsonProperty("ErrorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("AdditionalInformation")]
        public string AdditionalInformation { get; set; }

        [JsonProperty("Response")]
        public bool Response { get; set; }

        [JsonProperty("Data")]
        public List<NotaCreditoDto> Data { get; set; } = new List<NotaCreditoDto>();
    }

    public class NotaCreditoDto
    {
        private DateTime? _fecha;
        private DateTime? _fechaautorizacion;
        private DateTime? _fechavencimientoresolucion;

        [JsonProperty("idCompania")]
        public int IdCompania { get; set; }

        [JsonProperty("idNotaCredito")]
        public int IdNotaCredito { get; set; }

        [JsonProperty("idResolucion")]
        public int? IdResolucion { get; set; }

        [JsonProperty("prefijofacturacion")]
        public string Prefijofacturacion { get; set; }

        [JsonProperty("idTipoDocumento")]
        public int IdTipoDocumento { get; set; }

        [JsonProperty("tipodocumento")]
        public string Tipodocumento { get; set; }

        [JsonProperty("idCentroVenta")]
        public int IdCentroVenta { get; set; }

        [JsonProperty("centroventa")]
        public string Centroventa { get; set; }

        [JsonProperty("direccioncentroventa")]
        public string Direccioncentroventa { get; set; }

        [JsonProperty("idCliente")]
        public int IdCliente { get; set; }

        [JsonProperty("descripcion")]
        public string Descripcion { get; set; }

        [JsonProperty("numeroNotaCredito")]
        public string NumeroNotaCredito { get; set; }

        [JsonProperty("prefijoNotaCredito")]
        public string PrefijoNotaCredito { get; set; }

        [JsonProperty("fecha")]
        public DateTime? Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }

        [JsonIgnore]
        public string FechaString => Fecha?.ToString("yyyyMMdd");

        [JsonProperty("automatica")]
        public bool Automatica { get; set; }

        [JsonIgnore]
        public int AutomaticaInt => Automatica ? 1 : 0;

        [JsonProperty("impresa")]
        public bool Impresa { get; set; }

        [JsonIgnore]
        public int ImpresaInt => Impresa ? 1 : 0;

        [JsonProperty("aplicada")]
        public bool Aplicada { get; set; }

        [JsonIgnore]
        public int AplicadaInt => Aplicada ? 1 : 0;

        [JsonProperty("valorsubtotal")]
        public decimal Valorsubtotal { get; set; }

        [JsonProperty("valoriva")]
        public decimal Valoriva { get; set; }

        [JsonProperty("valortotal")]
        public decimal Valortotal { get; set; }

        [JsonProperty("valortotalapagar")]
        public decimal Valortotalapagar { get; set; }

        [JsonProperty("nombrelista")]
        public string Nombrelista { get; set; }

        [JsonProperty("descripcionlista")]
        public string Descripcionlista { get; set; }

        [JsonProperty("identificacion")]
        public string Identificacion { get; set; }

        [JsonProperty("digitoVerificacion")]
        public string DigitoVerificacion { get; set; }

        [JsonProperty("codigoAlterno")]
        public string CodigoAlterno { get; set; }

        [JsonProperty("cliente")]
        public string Cliente { get; set; }

        [JsonProperty("primerNombre")]
        public string PrimerNombre { get; set; }

        [JsonProperty("segundoNombre")]
        public string SegundoNombre { get; set; }

        [JsonProperty("primerApellido")]
        public string PrimerApellido { get; set; }

        [JsonProperty("segundoApellido")]
        public string SegundoApellido { get; set; }

        [JsonProperty("estado")]
        public bool Estado { get; set; }

        [JsonIgnore]
        public int EstadoInt => Estado ? 1 : 0;

        [JsonProperty("regimen")]
        public bool Regimen { get; set; }

        [JsonIgnore]
        public int RegimenInt => Regimen ? 1 : 0;

        [JsonProperty("idPuntoVenta")]
        public int IdPuntoVenta { get; set; }

        [JsonProperty("puntoventa")]
        public string Puntoventa { get; set; }

        [JsonProperty("domicilio")]
        public string Domicilio { get; set; }

        [JsonProperty("telefono")]
        public string Telefono { get; set; }

        [JsonProperty("ciudad")]
        public string Ciudad { get; set; }

        [JsonProperty("barrio")]
        public string Barrio { get; set; }

        [JsonProperty("correoelectronico")]
        public string Correoelectronico { get; set; }

        [JsonProperty("cupoasignado")]
        public decimal Cupoasignado { get; set; }

        [JsonProperty("cupodisponible")]
        public decimal Cupodisponible { get; set; }

        [JsonProperty("idempleado")]
        public int Idempleado { get; set; }

        [JsonProperty("empleado")]
        public string Empleado { get; set; }

        [JsonProperty("claveacceso")]
        public string Claveacceso { get; set; }

        [JsonProperty("numeroautorizacion")]
        public string Numeroautorizacion { get; set; }

        [JsonProperty("fechaautorizacion")]
        public DateTime? Fechaautorizacion
        {
            get => _fechaautorizacion;
            set => _fechaautorizacion = value;
        }

        [JsonIgnore]
        public string FechautorizacionString => Fechaautorizacion?.ToString("yyyyMMdd");

        [JsonProperty("usuario")]
        public string Usuario { get; set; }

        [JsonProperty("numeroinicialresolucion")]
        public string Numeroinicialresolucion { get; set; }

        [JsonProperty("numerofinalresolucion")]
        public string Numerofinalresolucion { get; set; }

        [JsonProperty("fechavencimientoresolucion")]
        public DateTime? Fechavencimientoresolucion
        {
            get => _fechavencimientoresolucion;
            set => _fechavencimientoresolucion = value;
        }

        [JsonIgnore]
        public string FechavencimientoresolucionString => Fechavencimientoresolucion?.ToString("yyyyMMdd");

        [JsonProperty("clavetecnica_o_cai")]
        public string Clavetecnica_o_cai { get; set; }

        [JsonProperty("factura_afetada")]
        public List<FacturaAfectada> FacturaAfectada { get; set; } = new List<FacturaAfectada>();

        public static string AddDaysToDate(string dateString, int daysToAdd)
        {
            if (DateTime.TryParse(dateString, out DateTime date))
            {
                return date.AddDays(daysToAdd).ToString("yyyy-MM-dd");
            }
            throw new ArgumentException("Invalid date format");
        }





    }

    public class FacturaAfectada
    {
        private DateTime? _fecha;
        [JsonProperty("idnotacreditodetalle")]
        public int Idnotacreditodetalle { get; set; }

        [JsonProperty("descripcion")]
        public string Descripcion { get; set; }

        [JsonProperty("valorsubtotal")]
        public decimal Valorsubtotal { get; set; }

        [JsonProperty("valoriva")]
        public decimal Valoriva { get; set; }

        [JsonProperty("valorice")]
        public decimal Valorice { get; set; }

        [JsonProperty("valortotal")]
        public decimal Valortotal { get; set; }

        [JsonProperty("tipofactura")]
        public int Tipofactura { get; set; }

        [JsonProperty("numeroFactura")]
        public string NumeroFactura { get; set; }

        [JsonProperty("PrefijoFactura")]
        public string PrefijoFactura { get; set; }

        [JsonProperty("numeroAutorizacion")]
        public string NumeroAutorizacion { get; set; }

        [JsonProperty("numeroOrdenCompra")]
        public string NumeroOrdenCompra { get; set; }

        [JsonProperty("numeroRemision")]
        public string NumeroRemision { get; set; }

        [JsonProperty("idtipodocumento")]
        public int Idtipodocumento { get; set; }

        [JsonProperty("fecha")]
        public DateTime? Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }

        [JsonIgnore]
        public string FechaString => Fecha?.ToString("yyyyMMdd");



        [JsonProperty("clavetecnica")]
        public string Clavetecnica { get; set; }

        [JsonProperty("detalle_articulo")]
        public List<DetalleArticulo> DetalleArticulo { get; set; } = new List<DetalleArticulo>();

        [JsonProperty("forma_pago_fact")]
        public List<FormaPagoFactura> FormaPagoFactura { get; set; } = new List<FormaPagoFactura>();
    }

    public class DetalleArticulo
    {
        [JsonProperty("idnotacreditodetallearticulo")]
        public int Idnotacreditodetallearticulo { get; set; }

        [JsonProperty("idarticulo")]
        public int Idarticulo { get; set; }

        [JsonProperty("articulo")]
        public string Articulo { get; set; }

        [JsonProperty("codigoarticulo")]
        public string Codigoarticulo { get; set; }

        [JsonProperty("cantidad")]
        public decimal Cantidad { get; set; }

        [JsonProperty("valorunitario")]
        public decimal Valorunitario { get; set; }

        [JsonProperty("valorsubtotal")]
        public decimal Valorsubtotal { get; set; }

        [JsonProperty("porcentajeiva")]
        public decimal Porcentajeiva { get; set; }

        [JsonProperty("valoriva")]
        public decimal Valoriva { get; set; }

        [JsonProperty("valorice")]
        public decimal Valorice { get; set; }

        [JsonProperty("valorfijo")]
        public decimal Valorfijo { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }

        [JsonProperty("porcentajedescuento")]
        public decimal Porcentajedescuento { get; set; }

        [JsonProperty("valordescuento")]
        public decimal Valordescuento { get; set; }

        [JsonProperty("unidadmedida")]
        public string Unidadmedida { get; set; }
    }

    public class FormaPagoFactura
    {
        [JsonProperty("idfactura")]
        public int Idfactura { get; set; }

        [JsonProperty("idformapago")]
        public int Idformapago { get; set; }

        [JsonProperty("formapago")]
        public string Formapago { get; set; }

        [JsonProperty("codformapago")]
        public int Codformapago { get; set; }

        [JsonProperty("redvalortotal")]
        public decimal Redvalortotal { get; set; }

        [JsonProperty("valorformapago")]
        public decimal Valorformapago { get; set; }

        [JsonProperty("valorrecibido")]
        public decimal Valorrecibido { get; set; }
    }





}
