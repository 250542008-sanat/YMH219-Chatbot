namespace YMH219.Chatbot.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlUstBar = null!;
    private Label lblModel = null!;
    private ComboBox cmbModel = null!;
    private Button btnModelleriYenile = null!;
    private Label lblRol = null!;
    private ComboBox cmbRolSablonu = null!;
    private Button btnKaydet = null!;
    private Button btnYukle = null!;
    private Button btnTemizle = null!;

    private Panel pnlSistemTalimati = null!;
    private Label lblSistemTalimati = null!;
    private TextBox txtSistemTalimati = null!;

    private RichTextBox rtbSohbet = null!;

    private Panel pnlAltGiris = null!;
    private TextBox txtMesaj = null!;
    private Button btnGonder = null!;

    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblDurum = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _chatServisi?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlUstBar = new Panel();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnModelleriYenile = new Button();
        lblRol = new Label();
        cmbRolSablonu = new ComboBox();
        btnKaydet = new Button();
        btnYukle = new Button();
        btnTemizle = new Button();

        pnlSistemTalimati = new Panel();
        lblSistemTalimati = new Label();
        txtSistemTalimati = new TextBox();

        rtbSohbet = new RichTextBox();

        pnlAltGiris = new Panel();
        txtMesaj = new TextBox();
        btnGonder = new Button();

        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();

        pnlUstBar.SuspendLayout();
        pnlSistemTalimati.SuspendLayout();
        pnlAltGiris.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // pnlUstBar
        pnlUstBar.BackColor = Color.FromArgb(245, 247, 250);
        pnlUstBar.Dock = DockStyle.Top;
        pnlUstBar.Height = 52;
        pnlUstBar.Padding = new Padding(10, 10, 10, 8);
        pnlUstBar.Controls.Add(lblModel);
        pnlUstBar.Controls.Add(cmbModel);
        pnlUstBar.Controls.Add(btnModelleriYenile);
        pnlUstBar.Controls.Add(lblRol);
        pnlUstBar.Controls.Add(cmbRolSablonu);
        pnlUstBar.Controls.Add(btnKaydet);
        pnlUstBar.Controls.Add(btnYukle);
        pnlUstBar.Controls.Add(btnTemizle);

        lblModel.AutoSize = true;
        lblModel.Location = new Point(12, 16);
        lblModel.Text = "Model:";
        lblModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        cmbModel.Location = new Point(66, 12);
        cmbModel.Size = new Size(160, 26);
        cmbModel.Font = new Font("Segoe UI", 9.5F);
        cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
        cmbModel.Text = "llama3.2";

        btnModelleriYenile.Location = new Point(232, 11);
        btnModelleriYenile.Size = new Size(76, 28);
        btnModelleriYenile.Text = "Yenile";
        btnModelleriYenile.Font = new Font("Segoe UI", 9F);
        btnModelleriYenile.Click += BtnModelleriYenile_Click;

        lblRol.AutoSize = true;
        lblRol.Location = new Point(322, 16);
        lblRol.Text = "Rol:";
        lblRol.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        cmbRolSablonu.Location = new Point(358, 12);
        cmbRolSablonu.Size = new Size(175, 26);
        cmbRolSablonu.Font = new Font("Segoe UI", 9.5F);
        cmbRolSablonu.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRolSablonu.SelectedIndexChanged += CmbRolSablonu_SelectedIndexChanged;

        btnKaydet.Location = new Point(550, 11);
        btnKaydet.Size = new Size(92, 28);
        btnKaydet.Text = "Kaydet";
        btnKaydet.Font = new Font("Segoe UI", 9F);
        btnKaydet.Click += BtnKaydet_Click;

        btnYukle.Location = new Point(648, 11);
        btnYukle.Size = new Size(92, 28);
        btnYukle.Text = "Yükle";
        btnYukle.Font = new Font("Segoe UI", 9F);
        btnYukle.Click += BtnYukle_Click;

        btnTemizle.Location = new Point(746, 11);
        btnTemizle.Size = new Size(120, 28);
        btnTemizle.Text = "Geçmişi Temizle";
        btnTemizle.Font = new Font("Segoe UI", 9F);
        btnTemizle.Click += BtnTemizle_Click;

        // pnlSistemTalimati
        pnlSistemTalimati.BackColor = Color.FromArgb(250, 251, 253);
        pnlSistemTalimati.Dock = DockStyle.Top;
        pnlSistemTalimati.Height = 42;
        pnlSistemTalimati.Padding = new Padding(12, 6, 12, 6);
        pnlSistemTalimati.Controls.Add(txtSistemTalimati);
        pnlSistemTalimati.Controls.Add(lblSistemTalimati);

        lblSistemTalimati.AutoSize = false;
        lblSistemTalimati.Dock = DockStyle.Left;
        lblSistemTalimati.Width = 115;
        lblSistemTalimati.Text = "Sistem Talimatı:";
        lblSistemTalimati.TextAlign = ContentAlignment.MiddleLeft;
        lblSistemTalimati.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        txtSistemTalimati.Dock = DockStyle.Fill;
        txtSistemTalimati.Font = new Font("Segoe UI", 9.5F);
        txtSistemTalimati.PlaceholderText = "Botun rolünü veya davranış talimatını buraya yazabilirsiniz...";

        // rtbSohbet
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10.5F);
        rtbSohbet.ReadOnly = true;
        rtbSohbet.WordWrap = true;
        rtbSohbet.ScrollBars = RichTextBoxScrollBars.Vertical;

        // pnlAltGiris
        pnlAltGiris.BackColor = Color.FromArgb(245, 247, 250);
        pnlAltGiris.Dock = DockStyle.Bottom;
        pnlAltGiris.Height = 84;
        pnlAltGiris.Padding = new Padding(12, 10, 12, 10);
        pnlAltGiris.Controls.Add(txtMesaj);
        pnlAltGiris.Controls.Add(btnGonder);

        btnGonder.Dock = DockStyle.Right;
        btnGonder.Width = 110;
        btnGonder.Text = "Gönder";
        btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGonder.BackColor = Color.FromArgb(37, 99, 235);
        btnGonder.ForeColor = Color.White;
        btnGonder.FlatStyle = FlatStyle.Flat;
        btnGonder.FlatAppearance.BorderSize = 0;
        btnGonder.Cursor = Cursors.Hand;
        btnGonder.Click += BtnGonder_Click;

        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Font = new Font("Segoe UI", 10.5F);
        txtMesaj.Multiline = true;
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.PlaceholderText = "Mesajınızı yazın... (Göndermek için Enter, yeni satır için Shift+Enter)";
        txtMesaj.KeyDown += TxtMesaj_KeyDown;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip.Location = new Point(0, 638);
        statusStrip.Size = new Size(900, 22);

        lblDurum.Text = "Hazır — Yerel Ollama servisi bekleniyor (http://localhost:11434)";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 660);
        MinimumSize = new Size(880, 520);
        Text = "YMH 219 — LLM Sohbet Botu";
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(rtbSohbet);
        Controls.Add(pnlSistemTalimati);
        Controls.Add(pnlUstBar);
        Controls.Add(pnlAltGiris);
        Controls.Add(statusStrip);

        Load += MainForm_Load;

        pnlUstBar.ResumeLayout(false);
        pnlUstBar.PerformLayout();
        pnlSistemTalimati.ResumeLayout(false);
        pnlSistemTalimati.PerformLayout();
        pnlAltGiris.ResumeLayout(false);
        pnlAltGiris.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
