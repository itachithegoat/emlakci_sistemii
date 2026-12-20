namespace emlakci_sistemi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlMenu = null!;
        private Panel pnlMain = null!;
        private FlowLayoutPanel pnlCards = null!;
        private TableLayoutPanel pnlKontent = null!;
        private TableLayoutPanel pnlFiltr = null!;
        private DataGridView dgvEvler = null!;
        private TextBox txtAxtar = null!;
        private ComboBox cmbRayon = null!;
        private ComboBox cmbOtaq = null!;
        private TextBox txtMaxQiymet = null!;
        private Button btnAxtar = null!;
        private Button btnTemizle = null!;
        private Button btnYeniEv = null!;
        private Button btnRedakte = null!;
        private Button btnSil = null!;
        private Button btnSat = null!;
        private Button btnTarixce = null!;
        private Button btnIpoteka = null!;
        private Label lblCemEv = null!;
        private Label lblSatisaEv = null!;
        private Label lblSatilanEv = null!;
        private Label lblKomissiya = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private Button MenyuDugmesi(string metn)
        {
            Button dugme = new Button();
            dugme.Text = metn;
            dugme.Width = 190;
            dugme.Height = 48;
            dugme.Margin = new Padding(0, 5, 0, 5);
            dugme.BackColor = Color.FromArgb(30, 41, 59);
            dugme.ForeColor = Color.White;
            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;
            dugme.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            dugme.TextAlign = ContentAlignment.MiddleLeft;
            dugme.Padding = new Padding(14, 0, 0, 0);
            dugme.Cursor = Cursors.Hand;
            return dugme;
        }

        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            pnlMain = new Panel();
            pnlCards = new FlowLayoutPanel();
            pnlKontent = new TableLayoutPanel();
            pnlFiltr = new TableLayoutPanel();
            dgvEvler = new DataGridView();
            txtAxtar = new TextBox();
            cmbRayon = new ComboBox();
            cmbOtaq = new ComboBox();
            txtMaxQiymet = new TextBox();
            btnAxtar = new Button();
            btnTemizle = new Button();
            btnYeniEv = MenyuDugmesi("➕  Yeni ev");
            btnRedakte = MenyuDugmesi("✏  Redaktə et");
            btnSil = MenyuDugmesi("🗑  Sil");
            btnSat = MenyuDugmesi("🏠  Evi sat");
            btnTarixce = MenyuDugmesi("📋  Satış tarixçəsi");
            btnIpoteka = MenyuDugmesi("💰  İpoteka");
            btnSil.BackColor = Color.FromArgb(185, 28, 28);
            lblCemEv = new Label();
            lblSatisaEv = new Label();
            lblSatilanEv = new Label();
            lblKomissiya = new Label();
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 220;
            pnlMenu.BackColor = Color.FromArgb(30, 41, 59);
            Label lblBasliq = new Label { Text = "ƏMLAK\nAGENTLİYİ", ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold), Location = new Point(20, 24), Size = new Size(180, 75) };
            FlowLayoutPanel pnlMenyuDugmeleri = new FlowLayoutPanel { Location = new Point(15, 135), Size = new Size(195, 400), FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.FromArgb(30, 41, 59) };
            pnlMenyuDugmeleri.Controls.AddRange(new Control[] { btnYeniEv, btnRedakte, btnSil, btnSat, btnTarixce, btnIpoteka });
            pnlMenu.Controls.Add(lblBasliq);
            pnlMenu.Controls.Add(pnlMenyuDugmeleri);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(20);
            pnlMain.BackColor = Color.FromArgb(244, 246, 250);
            pnlKontent.Dock = DockStyle.Fill;
            pnlKontent.ColumnCount = 1;
            pnlKontent.RowCount = 3;
            pnlKontent.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            pnlKontent.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            pnlKontent.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            pnlCards.Dock = DockStyle.Fill;
            pnlCards.WrapContents = false;
            pnlCards.Padding = new Padding(0, 0, 0, 8);
            pnlCards.FlowDirection = FlowDirection.LeftToRight;
            pnlCards.SizeChanged += pnlCards_SizeChanged;
            Label[] basliqlar = { new Label { Text = "Bütün evlər" }, new Label { Text = "Satışda" }, new Label { Text = "Satılıb" }, new Label { Text = "Ümumi komissiya" } };
            Label[] deyerler = { lblCemEv, lblSatisaEv, lblSatilanEv, lblKomissiya };
            Color[] rengler = { Color.FromArgb(37, 99, 235), Color.FromArgb(21, 128, 61), Color.FromArgb(185, 28, 28), Color.FromArgb(180, 83, 9) };
            for (int i = 0; i < 4; i++)
            {
                Panel kart = new Panel { Width = 226, Height = 96, BackColor = Color.White, Margin = new Padding(0, 0, i == 3 ? 0 : 12, 0), Padding = new Padding(15, 10, 10, 8) };
                kart.BackColor = rengler[i];
                basliqlar[i].Dock = DockStyle.Top;
                basliqlar[i].Height = 28;
                basliqlar[i].ForeColor = Color.White;
                deyerler[i].Dock = DockStyle.Fill;
                deyerler[i].Font = new Font("Segoe UI", 17, FontStyle.Bold);
                deyerler[i].ForeColor = Color.White;
                kart.Controls.Add(deyerler[i]);
                kart.Controls.Add(basliqlar[i]);
                pnlCards.Controls.Add(kart);
            }
            pnlFiltr.Dock = DockStyle.Fill;
            pnlFiltr.ColumnCount = 6;
            pnlFiltr.RowCount = 1;
            pnlFiltr.ColumnStyles.Clear();
            pnlFiltr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
            pnlFiltr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
            pnlFiltr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
            pnlFiltr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
            pnlFiltr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
            pnlFiltr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
            pnlFiltr.RowStyles.Clear();
            pnlFiltr.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            pnlFiltr.Padding = new Padding(0, 8, 0, 8);
            txtAxtar.Dock = DockStyle.Fill;
            txtAxtar.Margin = new Padding(0, 0, 8, 0);
            txtAxtar.Font = new Font("Segoe UI", 10);
            txtAxtar.PlaceholderText = "Ünvan üzrə axtarış";
            cmbRayon.Dock = DockStyle.Fill;
            cmbRayon.Margin = new Padding(0, 0, 8, 0);
            cmbRayon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRayon.Font = new Font("Segoe UI", 10);
            cmbOtaq.Dock = DockStyle.Fill;
            cmbOtaq.Margin = new Padding(0, 0, 8, 0);
            cmbOtaq.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOtaq.Font = new Font("Segoe UI", 10);
            cmbOtaq.Items.AddRange(new object[] { "Bütün otaqlar", "1 otaq", "2 otaq", "3 otaq", "4 otaq", "5+ otaq" });
            cmbOtaq.SelectedIndex = 0;
            txtMaxQiymet.Dock = DockStyle.Fill;
            txtMaxQiymet.Margin = new Padding(0, 0, 8, 0);
            txtMaxQiymet.Font = new Font("Segoe UI", 10);
            txtMaxQiymet.PlaceholderText = "Maksimum qiymət";
            btnAxtar.Text = "Axtar";
            btnTemizle.Text = "Təmizlə";
            foreach (Button dugme in new Button[] { btnAxtar, btnTemizle })
            {
                dugme.Dock = DockStyle.Fill;
                dugme.Margin = new Padding(0, 0, 8, 0);
                dugme.BackColor = Color.FromArgb(37, 99, 235);
                dugme.ForeColor = Color.White;
                dugme.FlatStyle = FlatStyle.Flat;
                dugme.FlatAppearance.BorderSize = 0;
                dugme.Cursor = Cursors.Hand;
            }
            btnTemizle.Margin = new Padding(0);
            pnlFiltr.Controls.Add(txtAxtar, 0, 0);
            pnlFiltr.Controls.Add(cmbRayon, 1, 0);
            pnlFiltr.Controls.Add(cmbOtaq, 2, 0);
            pnlFiltr.Controls.Add(txtMaxQiymet, 3, 0);
            pnlFiltr.Controls.Add(btnAxtar, 4, 0);
            pnlFiltr.Controls.Add(btnTemizle, 5, 0);
            dgvEvler.Dock = DockStyle.Fill;
            dgvEvler.ReadOnly = true;
            dgvEvler.AllowUserToAddRows = false;
            dgvEvler.AllowUserToDeleteRows = false;
            dgvEvler.AllowUserToResizeRows = false;
            dgvEvler.AutoGenerateColumns = true;
            dgvEvler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvler.MultiSelect = false;
            dgvEvler.RowHeadersVisible = false;
            dgvEvler.RowTemplate.Height = 34;
            dgvEvler.BackgroundColor = Color.White;
            dgvEvler.BorderStyle = BorderStyle.None;
            dgvEvler.GridColor = Color.FromArgb(226, 232, 240);
            dgvEvler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEvler.EnableHeadersVisualStyles = false;
            dgvEvler.ColumnHeadersHeight = 42;
            dgvEvler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvEvler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEvler.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvEvler.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvEvler.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvEvler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgvEvler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvEvler.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvEvler.CellFormatting += dgvEvler_CellFormatting;
            dgvEvler.DataBindingComplete += dgvEvler_DataBindingComplete;
            pnlKontent.Controls.Add(pnlCards, 0, 0);
            pnlKontent.Controls.Add(pnlFiltr, 0, 1);
            pnlKontent.Controls.Add(dgvEvler, 0, 2);
            pnlMain.Controls.Add(pnlKontent);
            Controls.Add(pnlMain);
            Controls.Add(pnlMenu);
            ClientSize = new Size(1200, 720);
            MinimumSize = new Size(1050, 650);
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(244, 246, 250);
            Text = "Daşınmaz əmlak agentliyi";
            Load += Form1_Load;
            btnYeniEv.Click += btnYeniEv_Click;
            btnRedakte.Click += btnRedakte_Click;
            btnSil.Click += btnSil_Click;
            btnSat.Click += btnSat_Click;
            btnTarixce.Click += btnTarixce_Click;
            btnIpoteka.Click += btnIpoteka_Click;
            btnAxtar.Click += btnAxtar_Click;
            btnTemizle.Click += btnTemizle_Click;
        }
    }
}
