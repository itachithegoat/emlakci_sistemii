namespace emlakci_sistemi
{
    partial class IpotekaForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtQiymet = null!;
        private TextBox txtIlkinOdenis = null!;
        private TextBox txtFaiz = null!;
        private TextBox txtIl = null!;
        private Label lblNetice = null!;
        private Button btnHesabla = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtQiymet = new TextBox();
            txtIlkinOdenis = new TextBox();
            txtFaiz = new TextBox();
            txtIl = new TextBox();
            lblNetice = new Label();
            btnHesabla = new Button();
            string[] adlar = { "Evin qiyməti (AZN)", "İlkin ödəniş (AZN)", "İllik faiz (%)", "Müddət (il)" };
            TextBox[] xanalar = { txtQiymet, txtIlkinOdenis, txtFaiz, txtIl };
            for (int i = 0; i < adlar.Length; i++)
            {
                Label lbl = new Label { Text = adlar[i], Location = new Point(35, 38 + i * 58), Size = new Size(200, 28) };
                xanalar[i].Location = new Point(245, 34 + i * 58);
                xanalar[i].Size = new Size(230, 32);
                Controls.Add(lbl);
                Controls.Add(xanalar[i]);
            }
            btnHesabla.Text = "Hesabla";
            btnHesabla.Location = new Point(245, 280);
            btnHesabla.Size = new Size(230, 42);
            btnHesabla.BackColor = Color.FromArgb(37, 99, 235);
            btnHesabla.ForeColor = Color.White;
            btnHesabla.FlatStyle = FlatStyle.Flat;
            btnHesabla.FlatAppearance.BorderSize = 0;
            btnHesabla.Cursor = Cursors.Hand;
            btnHesabla.Click += btnHesabla_Click;
            lblNetice.Location = new Point(35, 350);
            lblNetice.Size = new Size(440, 120);
            lblNetice.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(btnHesabla);
            Controls.Add(lblNetice);
            ClientSize = new Size(520, 510);
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(244, 246, 250);
            StartPosition = FormStartPosition.CenterParent;
            Text = "İpoteka kalkulyatoru";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }
    }
}
