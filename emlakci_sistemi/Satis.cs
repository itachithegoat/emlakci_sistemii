namespace emlakci_sistemi
{
    public class Satis
    {
        public int Id { get; set; }
        public int EvId { get; set; }
        public string EvUnvani { get; set; } = "";
        public string AliciAdi { get; set; } = "";
        public string AliciTelefon { get; set; } = "";
        public decimal Qiymet { get; set; }
        public decimal Komissiya { get; set; }
        public DateTime Tarix { get; set; }
    }
}
