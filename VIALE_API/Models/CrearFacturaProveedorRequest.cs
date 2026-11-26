namespace VIALE_API.Models
{
    public class CrearFacturaProveedorRequest
    {
        // Datos de referencia del documento origen
        public int DocEntry { get; set; }
        public int DocNum { get; set; }

        // Cabecera
        public DateTime DocDate { get; set; }
        public DateTime DocDueDate { get; set; }
        public DateTime TaxDate { get; set; }
        public string LicTradNum { get; set; } = "";
        public string CardCode { get; set; } = "";        
        public string CardName { get; set; } = "";
        public string DocCur { get; set; } = "";
        public decimal DocTotal { get; set; }

        public string U_BPP_MDTD { get; set; } = "";
        public string U_BPP_MDSD { get; set; } = "";
        public string U_BPP_MDCD { get; set; } = "";

        public string Comments { get; set; } = "";
        public string JournalMemo { get; set; } = "";

        public List<DetalleFacturaProveedorRequest> Detalle { get; set; } = new();
    }

    public class DetalleFacturaProveedorRequest
    {
        public int LineNum { get; set; }

        public string ItemCode { get; set; } = "";
        public string Dscription { get; set; } = "";

        public decimal Quantity { get; set; }
        public string WhsCode { get; set; } = "";
        public string UomCode { get; set; } = "";

        public decimal Price { get; set; }
        public string Currency { get; set; } = "";
        public string TaxCode { get; set; } = "";
        public decimal DiscPrcnt { get; set; }

        public string AcctCode { get; set; } = "";

        public string OcrCode { get; set; } = "";
        public string OcrCode2 { get; set; } = "";
        public string OcrCode3 { get; set; } = "";
        public string OcrCode4 { get; set; } = "";
        public string OcrCode5 { get; set; } = "";
    }
}
