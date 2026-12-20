namespace emlakci_sistemi
{
    partial class EvForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUnvan = null!;
        private TextBox txtRayon = null!;
        private TextBox txtOtaq = null!;
        private TextBox txtSahe = null!;
        private TextBox txtQiymet = null!;
        private TextBox txtSahib = null!;
        private TextBox txtTelefon = null!;
        private Button btnYaddaSaxla = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUnvan = new TextBox();
            txtRayon = new TextBox();
            txtOtaq = new TextBox();
            txtSahe = new TextBox();
            txtQiymet = new TextBox();
            txtSahib = new TextBox();
            txtTelefon = new TextBox();
            btnYaddaSaxla = new Button();
            string[] adlar = { "Ünvan", "Rayon", "Otaq sayı", "Sahə (m²)", "Qiymət (AZN)", "Sahibin adı", "Telefon" };
            TextBox[] xanalar = { txtUnvan, txtRayon, txtOtaq, txtSahe, txtQiymet, txtSahib, txtTelefon };
            for (int i = 0; i < adlar.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = adlar[i];
                lbl.Location = new Point(32, 24 + i * 58);
                lbl.Size = new Size(150, 25);
                Controls.Add(lbl);
                xanalar[i].Location = new Point(185, 20 + i * 58);
                xanalar[i].Size = new Size(260, 32);
                xanalar[i].Font = new Font("Segoe UI", 10);
                Controls.Add(xanalar[i]);
            }
            btnYaddaSaxla.Text = "Yadda saxla";
            btnYaddaSaxla.Location = new Point(185, 435);
            btnYaddaSaxla.Size = new Size(260, 42);
            btnYaddaSaxla.BackColor = Color.FromArgb(37, 99, 235);
            btnYaddaSaxla.ForeColor = Color.White;
            btnYaddaSaxla.FlatStyle = FlatStyle.Flat;
            btnYaddaSaxla.FlatAppearance.BorderSize = 0;
            btnYaddaSaxla.Cursor = Cursors.Hand;
            btnYaddaSaxla.Click += btnYaddaSaxla_Click;
            Controls.Add(btnYaddaSaxla);
            ClientSize = new Size(500, 510);
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(244, 246, 250);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ev məlumatları";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }
    }
}
