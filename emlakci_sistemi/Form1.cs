namespace emlakci_sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                Baza.Yukle();
                RayonlariYukle();
                CedveliYenile();
            }
            catch (Exception xeta)
            {
                MessageBox.Show("Məlumatları yükləmək mümkün olmadı: " + xeta.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlCards_SizeChanged(object? sender, EventArgs e)
        {
            int kartEni = (pnlCards.ClientSize.Width - 36) / 4;
            foreach (Control kart in pnlCards.Controls) kart.Width = kartEni;
        }

        private void RayonlariYukle()
        {
            cmbRayon.Items.Clear();
            cmbRayon.Items.Add("Hamısı");
            foreach (Ev ev in Baza.evler)
            {
                if (!cmbRayon.Items.Contains(ev.Rayon)) cmbRayon.Items.Add(ev.Rayon);
            }
            cmbRayon.SelectedIndex = 0;
        }

        private void CedveliYenile()
        {
            List<Ev> gorunenEvler = new List<Ev>();
            string unvan = txtAxtar.Text.Trim();
            string rayon = cmbRayon.SelectedItem?.ToString() ?? "Hamısı";
            string otaqSecimi = cmbOtaq.SelectedItem?.ToString() ?? "Bütün otaqlar";
            decimal maxQiymet = decimal.MaxValue;
            if (txtMaxQiymet.Text.Trim() != "" && !decimal.TryParse(txtMaxQiymet.Text, out maxQiymet))
            {
                MessageBox.Show("Maksimum qiyməti düzgün daxil edin.", "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (Ev ev in Baza.evler)
            {
                bool unvanUyqundur = ev.Unvan.IndexOf(unvan, StringComparison.CurrentCultureIgnoreCase) >= 0;
                bool rayonUyqundur = rayon == "Hamısı" || ev.Rayon == rayon;
                bool otaqUyqundur = true;
                if (otaqSecimi == "1 otaq") otaqUyqundur = ev.OtaqSayi == 1;
                else if (otaqSecimi == "2 otaq") otaqUyqundur = ev.OtaqSayi == 2;
                else if (otaqSecimi == "3 otaq") otaqUyqundur = ev.OtaqSayi == 3;
                else if (otaqSecimi == "4 otaq") otaqUyqundur = ev.OtaqSayi == 4;
                else if (otaqSecimi == "5+ otaq") otaqUyqundur = ev.OtaqSayi >= 5;
                bool qiymetUyqundur = ev.Qiymet <= maxQiymet;
                if (unvanUyqundur && rayonUyqundur && otaqUyqundur && qiymetUyqundur) gorunenEvler.Add(ev);
            }

            dgvEvler.DataSource = null;
            dgvEvler.DataSource = gorunenEvler;
            StatistikaniYenile();
        }

        private void StatistikaniYenile()
        {
            int satisa = 0;
            int satilan = 0;
            decimal komissiya = 0;
            foreach (Ev ev in Baza.evler)
            {
                if (ev.Status == "Satışda") satisa++;
                else if (ev.Status == "Satılıb") satilan++;
            }
            foreach (Satis satis in Baza.satislar) komissiya += satis.Komissiya;
            lblCemEv.Text = Baza.evler.Count.ToString();
            lblSatisaEv.Text = satisa.ToString();
            lblSatilanEv.Text = satilan.ToString();
            lblKomissiya.Text = komissiya.ToString("N0") + " AZN";
        }

        private void dgvEvler_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvEvler.Columns["Id"] != null) dgvEvler.Columns["Id"].Visible = false;
            if (dgvEvler.Columns["Unvan"] != null) dgvEvler.Columns["Unvan"].HeaderText = "Ünvan";
            if (dgvEvler.Columns["Rayon"] != null) dgvEvler.Columns["Rayon"].HeaderText = "Rayon";
            if (dgvEvler.Columns["OtaqSayi"] != null) dgvEvler.Columns["OtaqSayi"].HeaderText = "Otaq";
            if (dgvEvler.Columns["Sahe"] != null) dgvEvler.Columns["Sahe"].HeaderText = "Sahə (m²)";
            if (dgvEvler.Columns["Qiymet"] != null) dgvEvler.Columns["Qiymet"].HeaderText = "Qiymət (AZN)";
            if (dgvEvler.Columns["SahibAdi"] != null) dgvEvler.Columns["SahibAdi"].HeaderText = "Sahibin adı";
            if (dgvEvler.Columns["Telefon"] != null) dgvEvler.Columns["Telefon"].HeaderText = "Telefon";
            if (dgvEvler.Columns["Status"] != null) dgvEvler.Columns["Status"].HeaderText = "Vəziyyət";
            if (dgvEvler.Columns["Unvan"] != null) dgvEvler.Columns["Unvan"].FillWeight = 200;
            if (dgvEvler.Columns["OtaqSayi"] != null) dgvEvler.Columns["OtaqSayi"].FillWeight = 55;
            if (dgvEvler.Columns["Sahe"] != null) dgvEvler.Columns["Sahe"].FillWeight = 70;
            if (dgvEvler.Columns["Qiymet"] != null) dgvEvler.Columns["Qiymet"].DefaultCellStyle.Format = "N0";
        }

        private void dgvEvler_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            object? status = dgvEvler.Rows[e.RowIndex].Cells["Status"].Value;
            if (status == null) return;
            if (status.ToString() == "Satılıb") e.CellStyle.BackColor = Color.FromArgb(254, 202, 202);
            else if (status.ToString() == "Satışda") e.CellStyle.BackColor = Color.FromArgb(187, 247, 208);
            e.CellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        }

        private Ev? SecilmisEviTap()
        {
            if (dgvEvler.CurrentRow == null) return null;
            return dgvEvler.CurrentRow.DataBoundItem as Ev;
        }

        private bool SecimYoxla(out Ev? ev)
        {
            ev = SecilmisEviTap();
            if (ev == null)
            {
                MessageBox.Show("Əvvəlcə cədvəldən ev seçin.", "Seçim yoxdur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnYeniEv_Click(object? sender, EventArgs e)
        {
            using EvForm forma = new EvForm();
            if (forma.ShowDialog(this) != DialogResult.OK) return;
            int yeniId = 1;
            foreach (Ev ev in Baza.evler) if (ev.Id >= yeniId) yeniId = ev.Id + 1;
            forma.NeticeEv.Id = yeniId;
            Baza.evler.Add(forma.NeticeEv);
            MelumatiSaxla();
            RayonlariYukle();
            CedveliYenile();
        }

        private void btnRedakte_Click(object? sender, EventArgs e)
        {
            if (!SecimYoxla(out Ev? ev) || ev == null) return;
            if (ev.Status == "Satılıb")
            {
                MessageBox.Show("Satılmış evi redaktə etmək olmaz.", "Məhdudiyyət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using EvForm forma = new EvForm(ev);
            if (forma.ShowDialog(this) != DialogResult.OK) return;
            MelumatiSaxla();
            RayonlariYukle();
            CedveliYenile();
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (!SecimYoxla(out Ev? ev) || ev == null) return;
            if (ev.Status == "Satılıb")
            {
                MessageBox.Show("Satılmış evi silmək olmaz.", "Məhdudiyyət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult cavab = MessageBox.Show("Seçilmiş evi silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cavab != DialogResult.Yes) return;
            Baza.evler.Remove(ev);
            MelumatiSaxla();
            RayonlariYukle();
            CedveliYenile();
        }

        private void btnSat_Click(object? sender, EventArgs e)
        {
            if (!SecimYoxla(out Ev? ev) || ev == null) return;
            if (ev.Status == "Satılıb")
            {
                MessageBox.Show("Bu ev artıq satılıb.", "Məhdudiyyət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using SatisForm forma = new SatisForm(ev);
            if (forma.ShowDialog(this) != DialogResult.OK) return;
            ev.Status = "Satılıb";
            forma.NeticeSatis.Id = 1;
            foreach (Satis satis in Baza.satislar) if (satis.Id >= forma.NeticeSatis.Id) forma.NeticeSatis.Id = satis.Id + 1;
            Baza.satislar.Add(forma.NeticeSatis);
            MelumatiSaxla();
            CedveliYenile();
        }

        private void MelumatiSaxla()
        {
            try
            {
                Baza.Saxla();
            }
            catch (Exception xeta)
            {
                MessageBox.Show("Məlumatı fayla yazmaq mümkün olmadı: " + xeta.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTarixce_Click(object? sender, EventArgs e)
        {
            using TarixceForm forma = new TarixceForm();
            forma.ShowDialog(this);
        }

        private void btnIpoteka_Click(object? sender, EventArgs e)
        {
            using IpotekaForm forma = new IpotekaForm();
            forma.ShowDialog(this);
        }

        private void btnAxtar_Click(object? sender, EventArgs e)
        {
            CedveliYenile();
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtAxtar.Clear();
            txtMaxQiymet.Clear();
            if (cmbRayon.Items.Count > 0) cmbRayon.SelectedIndex = 0;
            if (cmbOtaq.Items.Count > 0) cmbOtaq.SelectedIndex = 0;
            CedveliYenile();
        }
    }
}
