namespace emlakci_sistemi
{
    public partial class TarixceForm : Form
    {
        public TarixceForm()
        {
            InitializeComponent();
            dgvSatislar.DataSource = null;
            dgvSatislar.DataSource = Baza.satislar;
            if (dgvSatislar.Columns["Id"] != null) dgvSatislar.Columns["Id"].Visible = false;
            if (dgvSatislar.Columns["EvId"] != null) dgvSatislar.Columns["EvId"].Visible = false;
            dgvSatislar.Columns["EvUnvani"].HeaderText = "Evin ünvanı";
            dgvSatislar.Columns["AliciAdi"].HeaderText = "Alıcının adı";
            dgvSatislar.Columns["AliciTelefon"].HeaderText = "Alıcının telefonu";
            dgvSatislar.Columns["Qiymet"].HeaderText = "Qiymət (AZN)";
            dgvSatislar.Columns["Komissiya"].HeaderText = "Komissiya (AZN)";
            dgvSatislar.Columns["Tarix"].HeaderText = "Tarix";
            dgvSatislar.Columns["Tarix"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            decimal cem = 0;
            foreach (Satis satis in Baza.satislar) cem += satis.Komissiya;
            lblKomissiya.Text = "Ümumi komissiya: " + cem.ToString("N2") + " AZN";
        }
    }
}
