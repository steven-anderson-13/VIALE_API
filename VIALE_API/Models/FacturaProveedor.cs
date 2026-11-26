namespace VIALE_API.Models
{
    public class FacturaProveedor
    {
        public int DocEntry { get; set; }

        public int DocNum { get; set; }

        public string CardCode { get; set; }

        public string CardName { get; set; }

        public string LicTradNum { get; set; }

        public string NumAtCard { get; set; }

        public DateTime TaxDate { get; set; }

        public decimal DocTotal { get; set; }

        public string DocCur { get; set; }

        public string Canceled { get; set; }
    }
}
