namespace emlakci_sistemi
{
    partial class TarixceForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvSatislar = null!;
        private Label lblKomissiya = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvSatislar = new DataGridView();
            lblKomissiya = new Label();
            dgvSatislar.Dock = DockStyle.Fill;
            dgvSatislar.ReadOnly = true;
            dgvSatislar.AllowUserToAddRows = false;
            dgvSatislar.AllowUserToDeleteRows = false;
            dgvSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSatislar.RowHeadersVisible = false;
            dgvSatislar.RowTemplate.Height = 34;
            dgvSatislar.BackgroundColor = Color.White;
            dgvSatislar.BorderStyle = BorderStyle.None;
            dgvSatislar.GridColor = Color.FromArgb(226, 232, 240);
            dgvSatislar.EnableHeadersVisualStyles = false;
            dgvSatislar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvSatislar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSatislar.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvSatislar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgvSatislar.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvSatislar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            lblKomissiya.Dock = DockStyle.Bottom;
            lblKomissiya.Height = 55;
            lblKomissiya.Padding = new Padding(18, 12, 0, 0);
            lblKomissiya.BackColor = Color.White;
            lblKomissiya.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(dgvSatislar);
            Controls.Add(lblKomissiya);
            ClientSize = new Size(950, 560);
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(244, 246, 250);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Satış tarixçəsi";
        }
    }
}
