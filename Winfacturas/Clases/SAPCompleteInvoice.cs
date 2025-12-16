using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas
{

    public class SAPCompleteInvoice
    {
        public string DocType { get; set; } = "dDocument_Service";
        public string HandWritten { get; set; } = "tNO";
        public string Printed { get; set; } = "psNo";
        public string DocDate { get; set; }
        public string DocDueDate { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string Address { get; set; }
        public string NumAtCard { get; set; }
        public string DocTotal { get; set; }
        public string DocCurrency { get; set; } = "USD";
        public decimal DocRate { get; set; } = 1.0m;
        public string Reference1 { get; set; }
        public string Comments { get; set; }
        public string JournalMemo { get; set; }
        public int PaymentGroupCode { get; set; }
        public string DocTime { get; set; }
        public int SalesPersonCode { get; set; }
        public string Confirmed { get; set; } = "tYES";
        public string SummeryType { get; set; } = "dNoSummary";
        public int ContactPersonCode { get; set; }
        public string ShowSCN { get; set; } = "tNO";
        public int Series { get; set; }
        public string TaxDate { get; set; }
        public string PartialSupply { get; set; } = "tYES";
        public string DocObjectCode { get; set; } = "oInvoices";
        public string FederalTaxID { get; set; }
        public string DiscountPercent { get; set; }
        public string CreationDate { get; set; }
        public string UpdateDate { get; set; }
        public int FinancialPeriod { get; set; }
        public int UserSign { get; set; }
        public decimal VatSum { get; set; }
        public decimal VatSumSys { get; set; }
        public string NetProcedure { get; set; } = "tNO";
        public decimal DocTotalSys { get; set; }
        public string RevisionPo { get; set; } = "tNO";
        public string BlockDunning { get; set; } = "tNO";
        public string Submitted { get; set; } = "tNO";
        public string PickStatus { get; set; } = "tNO";
        public string Pick { get; set; } = "tNO";
        public string PaymentBlock { get; set; } = "tNO";
        public string MaximumCashDiscount { get; set; } = "tNO";
        public string Reserve { get; set; } = "tNO";
        public string WareHouseUpdateType { get; set; } = "dwh_Stock";
        public string Rounding { get; set; } = "tNO";
        public string DeferredTax { get; set; } = "tNO";
        public string BillOfExchangeReserved { get; set; } = "tNO";
        public int NumberOfInstallments { get; set; } = 1;
        public string ApplyTaxOnFirstInstallment { get; set; } = "tNO";
        public string TaxOnInstallments { get; set; } = "toiProportionally";
        public string FolioPrefixString { get; set; }
        public int FolioNumber { get; set; }
        public string DocumentSubType { get; set; } = "bod_None";
        public string DocumentStatus { get; set; } = "bost_Open";
        public string PayToCode { get; set; }
        public string UseShpdGoodsAct { get; set; } = "tNO";
        public string IsPayToBank { get; set; } = "tNO";
        public int LanguageCode { get; set; } = 25;
        public decimal TotalDiscount { get; set; }
        public string DownPaymentType { get; set; } = "dptInvoice";
        public decimal VatPercent { get; set; }
        public string ControlAccount { get; set; }
        public string EDocGenerationType { get; set; } = "edocNotRelevant";
        public string EDocStatus { get; set; } = "edoc_Ok";
        public string DownPaymentStatus { get; set; } = "so_Open";
        public string OpenForLandedCosts { get; set; } = "tYES";
        public string AuthorizationStatus { get; set; } = "dasWithout";
        public decimal TotalDiscountSC { get; set; }
        public string RelevantToGTS { get; set; } = "tNO";
        public string AssetValueDate { get; set; }
        public string InvoicePayment { get; set; } = "tNO";
        public string DocumentDelivery { get; set; } = "ddtNoneSeleted";
        public string UpdateTime { get; set; }
        public string EDocType { get; set; } = "edocFE";
        public string FCEAsPaymentMeans { get; set; } = "tNO";
        public string IndFinal { get; set; } = "tNO";
        public int DataVersion { get; set; } = 1;
        public string InventoryStatus { get; set; } = "bost_Close";
        public string U_NUM_AUTOR { get; set; }
        public string U_Exx_IP_Pago { get; set; } = "01";
        public string U_Exx_IP_Pais { get; set; } = "593";
        public string U_Exx_IP_DobleTrib { get; set; } = "N";
        public string U_Exx_IP_SujetRet_NL { get; set; } = "N";
        public string U_DOC_DECLARABLE { get; set; } = "N";
        public List<SAPInvoiceLine> DocumentLines { get; set; } = new List<SAPInvoiceLine>();
        public List<SAPDocumentInstallment> DocumentInstallments { get; set; } = new List<SAPDocumentInstallment>();
        public SAPTaxExtension TaxExtension { get; set; }
        public SAPAddressExtension AddressExtension { get; set; }
    }

    public class SAPInvoiceLine
    {
        public int LineNum { get; set; } = 0;

        public string ItemCode { get; set; }
        public string Quantity { get; set; }
        public string ItemDescription { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAfterVAT { get; set; }
        public string Currency { get; set; } = "USD";
        public decimal Rate { get; set; } = 0.0m;
        public int SalesPersonCode { get; set; }
        public string TreeType { get; set; } = "iNotATree";
        public string AccountCode { get; set; }
        public string UseBaseUnits { get; set; } = "tNO";
        public string VatGroup { get; set; }
        public string TaxType { get; set; } = "tt_Yes";
        public string TaxLiable { get; set; } = "tYES";
        public string CorrectionInvoiceItem { get; set; } = "ciis_ShouldBe";
        public decimal NetTaxAmount { get; set; }
        public decimal NetTaxAmountSC { get; set; }
        public decimal LineTotal { get; set; }
        public decimal TaxPercentagePerRow { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal RowTotalSC { get; set; }
        public decimal UnitPrice { get; set; }
        public string LineStatus { get; set; } = "bost_Open";
        public string LineType { get; set; } = "dlt_Regular";
        public string ItemType { get; set; } = "dit_Item";
        public decimal OpenAmount { get; set; }
        public decimal OpenAmountSC { get; set; }
        public string ActualDeliveryDate { get; set; }
        public decimal GrossPrice { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal GrossTotalSC { get; set; }
        public string TaxCode { get; set; }
        public string U_EXX_Placa { get; set; }
        public int U_EXX_STC { get; set; }
        public string WarehouseCode { get; set; }
        public List<SAPLineTaxJurisdiction> LineTaxJurisdictions { get; set; } = new List<SAPLineTaxJurisdiction>();
    }

    public class SAPLineTaxJurisdiction
    {
        public string JurisdictionCode { get; set; }
        public int JurisdictionType { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TaxAmountSC { get; set; }
        public decimal TaxRate { get; set; }
        public int DocEntry { get; set; }
        public int LineNumber { get; set; }
        public int RowSequence { get; set; }
        public decimal BaseSum { get; set; }
        public string TaxInPrice { get; set; } = "tNO";
        public string Exempt { get; set; } = "tNO";
    }

    public class SAPDocumentInstallment
    {
        public string DueDate { get; set; }
        public decimal Percentage { get; set; } = 100.0m;
        public decimal Total { get; set; }
        public decimal TotalFC { get; set; } = 0.0m;
        public int InstallmentId { get; set; } = 1;
        public string PaymentOrdered { get; set; } = "tNO";
        public decimal PaidToDate { get; set; } = 0.0m;
        public decimal PaidToDateFC { get; set; } = 0.0m;
    }

    public class SAPTaxExtension
    {
        public string StreetB { get; set; }
        public string BlockB { get; set; }
        public string CountryB { get; set; }
        public string ImportOrExportType { get; set; } = "et_IpmortsOrExports";
        public int DocEntry { get; set; }
        public decimal BoEValue { get; set; } = 0.0m;
    }

    public class SAPAddressExtension
    {
        public string BillToStreet { get; set; }
        public string BillToBlock { get; set; }
        public string BillToCountry { get; set; }
        public int DocEntry { get; set; }
    }


}
