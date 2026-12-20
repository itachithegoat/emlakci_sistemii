namespace emlakci_sistemi
{
    public partial class SatisForm : Form
    {
        private readonly Ev secilmisEv;
        public Satis NeticeSatis { get; private set; } = new Satis();

        public SatisForm(Ev ev)
        {
            InitializeComponent();
            secilmisEv = ev;
            lblEv.Text = ev.Unvan + " — " + ev.Rayon;
            lblQiymet.Text = "Satış qiyməti: " + ev.Qiymet.ToString("N2") + " AZN";
            lblKomissiya.Text = "Komissiya (3%): " + (ev.Qiymet * 0.03m).ToString("N2") + " AZN";
        }

        private void btnTesdiq_Click(object? sender, EventArgs e)
        {
            if (txtAlici.Text.Trim() == "" || txtTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Alıcının adını və telefonunu daxil edin.", "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NeticeSatis = new Satis
            {
                EvId = secilmisEv.Id,
                EvUnvani = secilmisEv.Unvan,
                AliciAdi = txtAlici.Text.Trim(),
                AliciTelefon = txtTelefon.Text.Trim(),
                Qiymet = secilmisEv.Qiymet,
                Komissiya = secilmisEv.Qiymet * 0.03m,
                Tarix = DateTime.Now
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
