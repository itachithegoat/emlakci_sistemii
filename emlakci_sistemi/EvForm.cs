namespace emlakci_sistemi
{
    public partial class EvForm : Form
    {
        private readonly Ev? redakteEdilenEv;
        public Ev NeticeEv { get; private set; } = new Ev();

        public EvForm(Ev? ev = null)
        {
            InitializeComponent();
            redakteEdilenEv = ev;
            if (ev != null)
            {
                txtUnvan.Text = ev.Unvan;
                txtRayon.Text = ev.Rayon;
                txtOtaq.Text = ev.OtaqSayi.ToString();
                txtSahe.Text = ev.Sahe.ToString();
                txtQiymet.Text = ev.Qiymet.ToString();
                txtSahib.Text = ev.SahibAdi;
                txtTelefon.Text = ev.Telefon;
            }
        }

        private void btnYaddaSaxla_Click(object? sender, EventArgs e)
        {
            if (txtUnvan.Text.Trim() == "" || txtRayon.Text.Trim() == "" || txtOtaq.Text.Trim() == "" || txtSahe.Text.Trim() == "" || txtQiymet.Text.Trim() == "" || txtSahib.Text.Trim() == "" || txtTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Bütün xanaları doldurun.", "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtOtaq.Text, out int otaq) || otaq <= 0 || !decimal.TryParse(txtSahe.Text, out decimal sahe) || sahe <= 0 || !decimal.TryParse(txtQiymet.Text, out decimal qiymet) || qiymet <= 0)
            {
                MessageBox.Show("Otaq, sahə və qiymət müsbət rəqəm olmalıdır.", "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (redakteEdilenEv == null)
            {
                NeticeEv = new Ev();
            }
            else
            {
                NeticeEv = redakteEdilenEv;
            }

            NeticeEv.Unvan = txtUnvan.Text.Trim();
            NeticeEv.Rayon = txtRayon.Text.Trim();
            NeticeEv.OtaqSayi = otaq;
            NeticeEv.Sahe = sahe;
            NeticeEv.Qiymet = qiymet;
            NeticeEv.SahibAdi = txtSahib.Text.Trim();
            NeticeEv.Telefon = txtTelefon.Text.Trim();
            NeticeEv.Status = "Satışda";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
