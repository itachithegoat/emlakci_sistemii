namespace emlakci_sistemi
{
    public class Ev
    {
        public int Id { get; set; }
        public string Unvan { get; set; } = "";
        public string Rayon { get; set; } = "";
        public int OtaqSayi { get; set; }
        public decimal Sahe { get; set; }
        public decimal Qiymet { get; set; }
        public string SahibAdi { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Status { get; set; } = "Satışda";
    }
}
