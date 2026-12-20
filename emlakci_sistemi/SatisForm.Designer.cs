namespace emlakci_sistemi
{
    partial class SatisForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblEv = null!;
        private Label lblQiymet = null!;
        private Label lblKomissiya = null!;
        private TextBox txtAlici = null!;
        private TextBox txtTelefon = null!;
        private Button btnTesdiq = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblEv = new Label();
            lblQiymet = new Label();
            lblKomissiya = new Label();
            txtAlici = new TextBox();
            txtTelefon = new TextBox();
            btnTesdiq = new Button();
            lblEv.Location = new Point(28, 25);
            lblEv.Size = new Size(420, 50);
            lblEv.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblQiymet.Location = new Point(28, 90);
            lblQiymet.Size = new Size(420, 28);
            lblKomissiya.Location = new Point(28, 125);
            lblKomissiya.Size = new Size(420, 28);
            Label lblAlici = new Label { Text = "Alıcının adı", Location = new Point(28, 180), Size = new Size(140, 25) };
            Label lblTelefon = new Label { Text = "Telefon", Location = new Point(28, 235), Size = new Size(140, 25) };
            txtAlici.Location = new Point(170, 175);
            txtAlici.Size = new Size(280, 32);
            txtTelefon.Location = new Point(170, 230);
            txtTelefon.Size = new Size(280, 32);
            btnTesdiq.Text = "Satışı təsdiqlə";
            btnTesdiq.Location = new Point(170, 300);
            btnTesdiq.Size = new Size(280, 42);
            btnTesdiq.BackColor = Color.FromArgb(37, 99, 235);
            btnTesdiq.ForeColor = Color.White;
            btnTesdiq.FlatStyle = FlatStyle.Flat;
            btnTesdiq.FlatAppearance.BorderSize = 0;
            btnTesdiq.Cursor = Cursors.Hand;
            btnTesdiq.Click += btnTesdiq_Click;
            Controls.AddRange(new Control[] { lblEv, lblQiymet, lblKomissiya, lblAlici, lblTelefon, txtAlici, txtTelefon, btnTesdiq });
            ClientSize = new Size(490, 380);
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(244, 246, 250);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Evin satışı";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }
    }
}
