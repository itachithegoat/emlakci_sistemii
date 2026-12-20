namespace emlakci_sistemi
{
    public partial class IpotekaForm : Form
    {
        public IpotekaForm()
        {
            InitializeComponent();
        }

        private void btnHesabla_Click(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(txtQiymet.Text, out decimal qiymet) || !decimal.TryParse(txtIlkinOdenis.Text, out decimal ilkin) || !decimal.TryParse(txtFaiz.Text, out decimal faiz) || !int.TryParse(txtIl.Text, out int il) || qiymet <= 0 || ilkin < 0 || ilkin >= qiymet || faiz < 0 || il <= 0)
            {
                MessageBox.Show("Məlumatları düzgün daxil edin. İlkin ödəniş 0 və ya daha çox, evin qiymətindən az olmalıdır.", "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal kredit = qiymet - ilkin;
            int aySayi = il * 12;
            decimal ayliq;
            if (faiz == 0)
            {
                ayliq = kredit / aySayi;
            }
            else
            {
                double ayliqFaiz = (double)(faiz / 100 / 12);
                double artim = Math.Pow(1 + ayliqFaiz, aySayi);
                ayliq = kredit * (decimal)(ayliqFaiz * artim / (artim - 1));
            }

            decimal cem = ayliq * aySayi;
            lblNetice.Text = "Kredit məbləği: " + kredit.ToString("N2") + " AZN\nAylıq ödəniş: " + ayliq.ToString("N2") + " AZN\nÜmumi ödəniş: " + cem.ToString("N2") + " AZN";
        }
    }
}
