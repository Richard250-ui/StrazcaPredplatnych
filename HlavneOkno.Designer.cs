namespace StrazcaPredplatnych
{
    partial class HlavneOkno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHlavicka = new System.Windows.Forms.Panel();
            this.lblDnes = new System.Windows.Forms.Label();
            this.lblPodnadpis = new System.Windows.Forms.Label();
            this.lblNadpis = new System.Windows.Forms.Label();
            this.gbPridat = new System.Windows.Forms.GroupBox();
            this.btnPridat = new System.Windows.Forms.Button();
            this.chkPouzivam = new System.Windows.Forms.CheckBox();
            this.dtpPlatba = new System.Windows.Forms.DateTimePicker();
            this.lblPlatba = new System.Windows.Forms.Label();
            this.rbRocne = new System.Windows.Forms.RadioButton();
            this.rbMesacne = new System.Windows.Forms.RadioButton();
            this.lblObdobie = new System.Windows.Forms.Label();
            this.lblCenaZa = new System.Windows.Forms.Label();
            this.numCena = new System.Windows.Forms.NumericUpDown();
            this.lblCena = new System.Windows.Forms.Label();
            this.cmbKategoria = new System.Windows.Forms.ComboBox();
            this.lblKategoria = new System.Windows.Forms.Label();
            this.txtNazov = new System.Windows.Forms.TextBox();
            this.lblNazov = new System.Windows.Forms.Label();
            this.gbSuhrn = new System.Windows.Forms.GroupBox();
            this.lblLimitInfo = new System.Windows.Forms.Label();
            this.progressLimit = new System.Windows.Forms.ProgressBar();
            this.numLimit = new System.Windows.Forms.NumericUpDown();
            this.lblLimit = new System.Windows.Forms.Label();
            this.lblUspora = new System.Windows.Forms.Label();
            this.lblRocne = new System.Windows.Forms.Label();
            this.lblMesacne = new System.Windows.Forms.Label();
            this.lblZoznam = new System.Windows.Forms.Label();
            this.dgvPredplatne = new System.Windows.Forms.DataGridView();
            this.colNazov = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObdobie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMesacne = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlatba = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPouzivam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLegendaPlatba = new System.Windows.Forms.Label();
            this.lblLegendaNepouzivam = new System.Windows.Forms.Label();
            this.btnPrepnut = new System.Windows.Forms.Button();
            this.btnOdstranit = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHlavicka.SuspendLayout();
            this.gbPridat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCena)).BeginInit();
            this.gbSuhrn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPredplatne)).BeginInit();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHlavicka
            //
            this.pnlHlavicka.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.pnlHlavicka.Controls.Add(this.lblDnes);
            this.pnlHlavicka.Controls.Add(this.lblPodnadpis);
            this.pnlHlavicka.Controls.Add(this.lblNadpis);
            this.pnlHlavicka.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHlavicka.Location = new System.Drawing.Point(0, 0);
            this.pnlHlavicka.Name = "pnlHlavicka";
            this.pnlHlavicka.Size = new System.Drawing.Size(1000, 70);
            this.pnlHlavicka.TabIndex = 9;
            //
            // lblDnes
            //
            this.lblDnes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDnes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDnes.ForeColor = System.Drawing.Color.White;
            this.lblDnes.Location = new System.Drawing.Point(700, 24);
            this.lblDnes.Name = "lblDnes";
            this.lblDnes.Size = new System.Drawing.Size(285, 22);
            this.lblDnes.TabIndex = 2;
            this.lblDnes.Text = "Dnes je …";
            this.lblDnes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPodnadpis
            //
            this.lblPodnadpis.AutoSize = true;
            this.lblPodnadpis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.lblPodnadpis.Location = new System.Drawing.Point(18, 44);
            this.lblPodnadpis.Name = "lblPodnadpis";
            this.lblPodnadpis.Size = new System.Drawing.Size(443, 15);
            this.lblPodnadpis.TabIndex = 1;
            this.lblPodnadpis.Text = "Maj prehľad, koľko ťa stoja Netflix, Spotify, posilňovňa a ostatné predplatné.";
            //
            // lblNadpis
            //
            this.lblNadpis.AutoSize = true;
            this.lblNadpis.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblNadpis.ForeColor = System.Drawing.Color.White;
            this.lblNadpis.Location = new System.Drawing.Point(14, 9);
            this.lblNadpis.Name = "lblNadpis";
            this.lblNadpis.Size = new System.Drawing.Size(236, 31);
            this.lblNadpis.TabIndex = 0;
            this.lblNadpis.Text = "Strážca predplatných";
            //
            // gbPridat
            //
            this.gbPridat.BackColor = System.Drawing.Color.White;
            this.gbPridat.Controls.Add(this.btnPridat);
            this.gbPridat.Controls.Add(this.chkPouzivam);
            this.gbPridat.Controls.Add(this.dtpPlatba);
            this.gbPridat.Controls.Add(this.lblPlatba);
            this.gbPridat.Controls.Add(this.rbRocne);
            this.gbPridat.Controls.Add(this.rbMesacne);
            this.gbPridat.Controls.Add(this.lblObdobie);
            this.gbPridat.Controls.Add(this.lblCenaZa);
            this.gbPridat.Controls.Add(this.numCena);
            this.gbPridat.Controls.Add(this.lblCena);
            this.gbPridat.Controls.Add(this.cmbKategoria);
            this.gbPridat.Controls.Add(this.lblKategoria);
            this.gbPridat.Controls.Add(this.txtNazov);
            this.gbPridat.Controls.Add(this.lblNazov);
            this.gbPridat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.gbPridat.Location = new System.Drawing.Point(12, 84);
            this.gbPridat.Name = "gbPridat";
            this.gbPridat.Size = new System.Drawing.Size(320, 300);
            this.gbPridat.TabIndex = 0;
            this.gbPridat.TabStop = false;
            this.gbPridat.Text = "Nové predplatné";
            //
            // btnPridat
            //
            this.btnPridat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnPridat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPridat.FlatAppearance.BorderSize = 0;
            this.btnPridat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnPridat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnPridat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPridat.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnPridat.ForeColor = System.Drawing.Color.White;
            this.btnPridat.Location = new System.Drawing.Point(15, 240);
            this.btnPridat.Name = "btnPridat";
            this.btnPridat.Size = new System.Drawing.Size(280, 42);
            this.btnPridat.TabIndex = 13;
            this.btnPridat.Text = "+  Pridať predplatné";
            this.toolTip.SetToolTip(this.btnPridat, "Pridá predplatné do zoznamu (stačí stlačiť aj Enter).");
            this.btnPridat.UseVisualStyleBackColor = false;
            this.btnPridat.Click += new System.EventHandler(this.btnPridat_Click);
            //
            // chkPouzivam
            //
            this.chkPouzivam.AutoSize = true;
            this.chkPouzivam.Checked = true;
            this.chkPouzivam.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPouzivam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPouzivam.Location = new System.Drawing.Point(140, 203);
            this.chkPouzivam.Name = "chkPouzivam";
            this.chkPouzivam.Size = new System.Drawing.Size(155, 19);
            this.chkPouzivam.TabIndex = 12;
            this.chkPouzivam.Text = "Používam ho pravidelne";
            this.toolTip.SetToolTip(this.chkPouzivam, "Odškrtni, ak predplatné platíš, ale skoro ho nepoužívaš. Aplikácia ti potom ukáže, koľko by si ušetril.");
            this.chkPouzivam.UseVisualStyleBackColor = true;
            //
            // dtpPlatba
            //
            this.dtpPlatba.CustomFormat = "d.M.yyyy";
            this.dtpPlatba.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpPlatba.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPlatba.Location = new System.Drawing.Point(140, 168);
            this.dtpPlatba.Name = "dtpPlatba";
            this.dtpPlatba.Size = new System.Drawing.Size(155, 23);
            this.dtpPlatba.TabIndex = 11;
            this.toolTip.SetToolTip(this.dtpPlatba, "Kedy ti najbližšie stiahnu peniaze. Nájdeš to v aplikácii alebo na webe poskytovateľa.");
            this.dtpPlatba.ValueChanged += new System.EventHandler(this.dtpPlatba_ValueChanged);
            //
            // lblPlatba
            //
            this.lblPlatba.AutoSize = true;
            this.lblPlatba.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlatba.Location = new System.Drawing.Point(15, 172);
            this.lblPlatba.Name = "lblPlatba";
            this.lblPlatba.Size = new System.Drawing.Size(104, 15);
            this.lblPlatba.TabIndex = 10;
            this.lblPlatba.Text = "Najbližšia platba:";
            //
            // rbRocne
            //
            this.rbRocne.AutoSize = true;
            this.rbRocne.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rbRocne.Location = new System.Drawing.Point(230, 135);
            this.rbRocne.Name = "rbRocne";
            this.rbRocne.Size = new System.Drawing.Size(55, 19);
            this.rbRocne.TabIndex = 9;
            this.rbRocne.Text = "ročne";
            this.toolTip.SetToolTip(this.rbRocne, "Platíš raz za rok.");
            this.rbRocne.UseVisualStyleBackColor = true;
            this.rbRocne.CheckedChanged += new System.EventHandler(this.rbObdobie_CheckedChanged);
            //
            // rbMesacne
            //
            this.rbMesacne.AutoSize = true;
            this.rbMesacne.Checked = true;
            this.rbMesacne.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rbMesacne.Location = new System.Drawing.Point(140, 135);
            this.rbMesacne.Name = "rbMesacne";
            this.rbMesacne.Size = new System.Drawing.Size(72, 19);
            this.rbMesacne.TabIndex = 8;
            this.rbMesacne.TabStop = true;
            this.rbMesacne.Text = "mesačne";
            this.toolTip.SetToolTip(this.rbMesacne, "Platíš každý mesiac.");
            this.rbMesacne.UseVisualStyleBackColor = true;
            this.rbMesacne.CheckedChanged += new System.EventHandler(this.rbObdobie_CheckedChanged);
            //
            // lblObdobie
            //
            this.lblObdobie.AutoSize = true;
            this.lblObdobie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblObdobie.Location = new System.Drawing.Point(15, 137);
            this.lblObdobie.Name = "lblObdobie";
            this.lblObdobie.Size = new System.Drawing.Size(44, 15);
            this.lblObdobie.TabIndex = 7;
            this.lblObdobie.Text = "Platím:";
            //
            // lblCenaZa
            //
            this.lblCenaZa.AutoSize = true;
            this.lblCenaZa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCenaZa.Location = new System.Drawing.Point(232, 102);
            this.lblCenaZa.Name = "lblCenaZa";
            this.lblCenaZa.Size = new System.Drawing.Size(68, 15);
            this.lblCenaZa.TabIndex = 6;
            this.lblCenaZa.Text = "€ za mesiac";
            //
            // numCena
            //
            this.numCena.DecimalPlaces = 2;
            this.numCena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numCena.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numCena.Location = new System.Drawing.Point(140, 98);
            this.numCena.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            131072});
            this.numCena.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numCena.Name = "numCena";
            this.numCena.Size = new System.Drawing.Size(85, 23);
            this.numCena.TabIndex = 5;
            this.numCena.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.numCena, "Koľko zaplatíš naraz (od 0,01 do 999,99 €).");
            this.numCena.Value = new decimal(new int[] {
            999,
            0,
            0,
            131072});
            //
            // lblCena
            //
            this.lblCena.AutoSize = true;
            this.lblCena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCena.Location = new System.Drawing.Point(15, 102);
            this.lblCena.Name = "lblCena";
            this.lblCena.Size = new System.Drawing.Size(37, 15);
            this.lblCena.TabIndex = 4;
            this.lblCena.Text = "Cena:";
            //
            // cmbKategoria
            //
            this.cmbKategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbKategoria.FormattingEnabled = true;
            this.cmbKategoria.Items.AddRange(new object[] {
            "Filmy a seriály",
            "Hudba",
            "Hry",
            "Šport a fitness",
            "Cloud a aplikácie",
            "Noviny a časopisy",
            "Iné"});
            this.cmbKategoria.Location = new System.Drawing.Point(140, 63);
            this.cmbKategoria.Name = "cmbKategoria";
            this.cmbKategoria.Size = new System.Drawing.Size(155, 23);
            this.cmbKategoria.TabIndex = 3;
            this.toolTip.SetToolTip(this.cmbKategoria, "Vyber, do akej skupiny predplatné patrí.");
            this.cmbKategoria.SelectedIndexChanged += new System.EventHandler(this.cmbKategoria_SelectedIndexChanged);
            //
            // lblKategoria
            //
            this.lblKategoria.AutoSize = true;
            this.lblKategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKategoria.Location = new System.Drawing.Point(15, 67);
            this.lblKategoria.Name = "lblKategoria";
            this.lblKategoria.Size = new System.Drawing.Size(60, 15);
            this.lblKategoria.TabIndex = 2;
            this.lblKategoria.Text = "Kategória:";
            //
            // txtNazov
            //
            this.txtNazov.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNazov.Location = new System.Drawing.Point(140, 28);
            this.txtNazov.MaxLength = 30;
            this.txtNazov.Name = "txtNazov";
            this.txtNazov.Size = new System.Drawing.Size(155, 23);
            this.txtNazov.TabIndex = 1;
            this.toolTip.SetToolTip(this.txtNazov, "Napíš názov služby, napr. Netflix, Spotify, posilňovňa.");
            this.txtNazov.TextChanged += new System.EventHandler(this.txtNazov_TextChanged);
            //
            // lblNazov
            //
            this.lblNazov.AutoSize = true;
            this.lblNazov.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNazov.Location = new System.Drawing.Point(15, 32);
            this.lblNazov.Name = "lblNazov";
            this.lblNazov.Size = new System.Drawing.Size(42, 15);
            this.lblNazov.TabIndex = 0;
            this.lblNazov.Text = "Názov:";
            //
            // gbSuhrn
            //
            this.gbSuhrn.BackColor = System.Drawing.Color.White;
            this.gbSuhrn.Controls.Add(this.lblLimitInfo);
            this.gbSuhrn.Controls.Add(this.progressLimit);
            this.gbSuhrn.Controls.Add(this.numLimit);
            this.gbSuhrn.Controls.Add(this.lblLimit);
            this.gbSuhrn.Controls.Add(this.lblUspora);
            this.gbSuhrn.Controls.Add(this.lblRocne);
            this.gbSuhrn.Controls.Add(this.lblMesacne);
            this.gbSuhrn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.gbSuhrn.Location = new System.Drawing.Point(12, 394);
            this.gbSuhrn.Name = "gbSuhrn";
            this.gbSuhrn.Size = new System.Drawing.Size(320, 225);
            this.gbSuhrn.TabIndex = 1;
            this.gbSuhrn.TabStop = false;
            this.gbSuhrn.Text = "Koľko ma to stojí";
            //
            // lblLimitInfo
            //
            this.lblLimitInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLimitInfo.Location = new System.Drawing.Point(15, 180);
            this.lblLimitInfo.Name = "lblLimitInfo";
            this.lblLimitInfo.Size = new System.Drawing.Size(290, 36);
            this.lblLimitInfo.TabIndex = 6;
            this.lblLimitInfo.Text = "-";
            //
            // progressLimit
            //
            this.progressLimit.Location = new System.Drawing.Point(15, 156);
            this.progressLimit.Name = "progressLimit";
            this.progressLimit.Size = new System.Drawing.Size(290, 18);
            this.progressLimit.TabIndex = 5;
            this.toolTip.SetToolTip(this.progressLimit, "Koľko z mesačného limitu minú všetky predplatné dokopy.");
            //
            // numLimit
            //
            this.numLimit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numLimit.Location = new System.Drawing.Point(185, 122);
            this.numLimit.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numLimit.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLimit.Name = "numLimit";
            this.numLimit.Size = new System.Drawing.Size(70, 23);
            this.numLimit.TabIndex = 4;
            this.numLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.numLimit, "Koľko maximálne chceš mesačne minúť za všetky predplatné spolu.");
            this.numLimit.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numLimit.ValueChanged += new System.EventHandler(this.numLimit_ValueChanged);
            //
            // lblLimit
            //
            this.lblLimit.AutoSize = true;
            this.lblLimit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLimit.Location = new System.Drawing.Point(15, 126);
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Size = new System.Drawing.Size(130, 15);
            this.lblLimit.TabIndex = 3;
            this.lblLimit.Text = "Môj mesačný limit (€):";
            //
            // lblUspora
            //
            this.lblUspora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUspora.Location = new System.Drawing.Point(15, 80);
            this.lblUspora.Name = "lblUspora";
            this.lblUspora.Size = new System.Drawing.Size(290, 38);
            this.lblUspora.TabIndex = 2;
            this.lblUspora.Text = "-";
            //
            // lblRocne
            //
            this.lblRocne.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblRocne.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRocne.Location = new System.Drawing.Point(15, 56);
            this.lblRocne.Name = "lblRocne";
            this.lblRocne.Size = new System.Drawing.Size(290, 22);
            this.lblRocne.TabIndex = 1;
            this.lblRocne.Text = "Ročne: 0,00 €";
            //
            // lblMesacne
            //
            this.lblMesacne.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMesacne.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblMesacne.Location = new System.Drawing.Point(13, 22);
            this.lblMesacne.Name = "lblMesacne";
            this.lblMesacne.Size = new System.Drawing.Size(292, 32);
            this.lblMesacne.TabIndex = 0;
            this.lblMesacne.Text = "Mesačne: 0,00 €";
            //
            // lblZoznam
            //
            this.lblZoznam.AutoSize = true;
            this.lblZoznam.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblZoznam.Location = new System.Drawing.Point(343, 82);
            this.lblZoznam.Name = "lblZoznam";
            this.lblZoznam.Size = new System.Drawing.Size(338, 20);
            this.lblZoznam.TabIndex = 2;
            this.lblZoznam.Text = "Moje predplatné (navrchu je najbližšia platba)";
            //
            // dgvPredplatne
            //
            this.dgvPredplatne.AllowUserToAddRows = false;
            this.dgvPredplatne.AllowUserToDeleteRows = false;
            this.dgvPredplatne.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvPredplatne.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPredplatne.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPredplatne.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPredplatne.BackgroundColor = System.Drawing.Color.White;
            this.dgvPredplatne.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPredplatne.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPredplatne.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPredplatne.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPredplatne.ColumnHeadersHeight = 44;
            this.dgvPredplatne.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPredplatne.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNazov,
            this.colKategoria,
            this.colCena,
            this.colObdobie,
            this.colMesacne,
            this.colPlatba,
            this.colDni,
            this.colPouzivam});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPredplatne.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPredplatne.EnableHeadersVisualStyles = false;
            this.dgvPredplatne.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPredplatne.Location = new System.Drawing.Point(345, 110);
            this.dgvPredplatne.MultiSelect = false;
            this.dgvPredplatne.Name = "dgvPredplatne";
            this.dgvPredplatne.ReadOnly = true;
            this.dgvPredplatne.RowHeadersVisible = false;
            this.dgvPredplatne.RowTemplate.Height = 32;
            this.dgvPredplatne.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPredplatne.Size = new System.Drawing.Size(643, 452);
            this.dgvPredplatne.TabIndex = 3;
            this.toolTip.SetToolTip(this.dgvPredplatne, "Klikni na riadok a potom použi tlačidlá pod tabuľkou. Kliknutím na hlavičku stĺpca môžeš triediť.");
            //
            // colNazov
            //
            this.colNazov.FillWeight = 18F;
            this.colNazov.HeaderText = "Názov";
            this.colNazov.Name = "colNazov";
            this.colNazov.ReadOnly = true;
            //
            // colKategoria
            //
            this.colKategoria.FillWeight = 18F;
            this.colKategoria.HeaderText = "Kategória";
            this.colKategoria.Name = "colKategoria";
            this.colKategoria.ReadOnly = true;
            //
            // colCena
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            this.colCena.DefaultCellStyle = dataGridViewCellStyle3;
            this.colCena.FillWeight = 9F;
            this.colCena.HeaderText = "Cena (€)";
            this.colCena.Name = "colCena";
            this.colCena.ReadOnly = true;
            //
            // colObdobie
            //
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colObdobie.DefaultCellStyle = dataGridViewCellStyle4;
            this.colObdobie.FillWeight = 10F;
            this.colObdobie.HeaderText = "Platím";
            this.colObdobie.Name = "colObdobie";
            this.colObdobie.ReadOnly = true;
            //
            // colMesacne
            //
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            this.colMesacne.DefaultCellStyle = dataGridViewCellStyle5;
            this.colMesacne.FillWeight = 11F;
            this.colMesacne.HeaderText = "Mesačne (€)";
            this.colMesacne.Name = "colMesacne";
            this.colMesacne.ReadOnly = true;
            //
            // colPlatba
            //
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "d.M.yyyy";
            this.colPlatba.DefaultCellStyle = dataGridViewCellStyle6;
            this.colPlatba.FillWeight = 14F;
            this.colPlatba.HeaderText = "Najbližšia platba";
            this.colPlatba.Name = "colPlatba";
            this.colPlatba.ReadOnly = true;
            //
            // colDni
            //
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDni.DefaultCellStyle = dataGridViewCellStyle7;
            this.colDni.FillWeight = 10F;
            this.colDni.HeaderText = "Dní do platby";
            this.colDni.Name = "colDni";
            this.colDni.ReadOnly = true;
            //
            // colPouzivam
            //
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPouzivam.DefaultCellStyle = dataGridViewCellStyle8;
            this.colPouzivam.FillWeight = 10F;
            this.colPouzivam.HeaderText = "Používam";
            this.colPouzivam.Name = "colPouzivam";
            this.colPouzivam.ReadOnly = true;
            //
            // lblLegendaPlatba
            //
            this.lblLegendaPlatba.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegendaPlatba.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lblLegendaPlatba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblLegendaPlatba.Location = new System.Drawing.Point(345, 576);
            this.lblLegendaPlatba.Name = "lblLegendaPlatba";
            this.lblLegendaPlatba.Size = new System.Drawing.Size(135, 26);
            this.lblLegendaPlatba.TabIndex = 4;
            this.lblLegendaPlatba.Text = "Platba do 3 dní";
            this.lblLegendaPlatba.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLegendaNepouzivam
            //
            this.lblLegendaNepouzivam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegendaNepouzivam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblLegendaNepouzivam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblLegendaNepouzivam.Location = new System.Drawing.Point(488, 576);
            this.lblLegendaNepouzivam.Name = "lblLegendaNepouzivam";
            this.lblLegendaNepouzivam.Size = new System.Drawing.Size(200, 26);
            this.lblLegendaNepouzivam.TabIndex = 5;
            this.lblLegendaNepouzivam.Text = "Nepoužívam – zváž zrušenie";
            this.lblLegendaNepouzivam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnPrepnut
            //
            this.btnPrepnut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrepnut.BackColor = System.Drawing.Color.White;
            this.btnPrepnut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrepnut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnPrepnut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnPrepnut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnPrepnut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrepnut.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnPrepnut.Location = new System.Drawing.Point(708, 571);
            this.btnPrepnut.Name = "btnPrepnut";
            this.btnPrepnut.Size = new System.Drawing.Size(135, 34);
            this.btnPrepnut.TabIndex = 6;
            this.btnPrepnut.Text = "Prepnúť používam";
            this.toolTip.SetToolTip(this.btnPrepnut, "Zmení pri vybranom predplatnom „používam“ na „nepoužívam“ a naopak.");
            this.btnPrepnut.UseVisualStyleBackColor = false;
            this.btnPrepnut.Click += new System.EventHandler(this.btnPrepnut_Click);
            //
            // btnOdstranit
            //
            this.btnOdstranit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOdstranit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnOdstranit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdstranit.FlatAppearance.BorderSize = 0;
            this.btnOdstranit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnOdstranit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnOdstranit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdstranit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnOdstranit.ForeColor = System.Drawing.Color.White;
            this.btnOdstranit.Location = new System.Drawing.Point(853, 571);
            this.btnOdstranit.Name = "btnOdstranit";
            this.btnOdstranit.Size = new System.Drawing.Size(135, 34);
            this.btnOdstranit.TabIndex = 7;
            this.btnOdstranit.Text = "Odstrániť";
            this.toolTip.SetToolTip(this.btnOdstranit, "Vymaže vybrané predplatné zo zoznamu (napr. keď si ho zrušil).");
            this.btnOdstranit.UseVisualStyleBackColor = false;
            this.btnOdstranit.Click += new System.EventHandler(this.btnOdstranit_Click);
            //
            // statusStrip
            //
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 630);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 8;
            //
            // lblStatus
            //
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(12, 17);
            this.lblStatus.Text = "-";
            //
            // toolTip
            //
            this.toolTip.AutoPopDelay = 8000;
            this.toolTip.InitialDelay = 400;
            this.toolTip.ReshowDelay = 100;
            //
            // errorProvider
            //
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            //
            // HlavneOkno
            //
            this.AcceptButton = this.btnPridat;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 652);
            this.Controls.Add(this.pnlHlavicka);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.btnOdstranit);
            this.Controls.Add(this.btnPrepnut);
            this.Controls.Add(this.lblLegendaNepouzivam);
            this.Controls.Add(this.lblLegendaPlatba);
            this.Controls.Add(this.dgvPredplatne);
            this.Controls.Add(this.lblZoznam);
            this.Controls.Add(this.gbSuhrn);
            this.Controls.Add(this.gbPridat);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.MinimumSize = new System.Drawing.Size(1016, 691);
            this.Name = "HlavneOkno";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Strážca predplatných – koľko ma stoja predplatné";
            this.Load += new System.EventHandler(this.HlavneOkno_Load);
            this.Shown += new System.EventHandler(this.HlavneOkno_Shown);
            this.pnlHlavicka.ResumeLayout(false);
            this.pnlHlavicka.PerformLayout();
            this.gbPridat.ResumeLayout(false);
            this.gbPridat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCena)).EndInit();
            this.gbSuhrn.ResumeLayout(false);
            this.gbSuhrn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPredplatne)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHlavicka;
        private System.Windows.Forms.Label lblNadpis;
        private System.Windows.Forms.Label lblPodnadpis;
        private System.Windows.Forms.Label lblDnes;
        private System.Windows.Forms.GroupBox gbPridat;
        private System.Windows.Forms.Label lblNazov;
        private System.Windows.Forms.TextBox txtNazov;
        private System.Windows.Forms.Label lblKategoria;
        private System.Windows.Forms.ComboBox cmbKategoria;
        private System.Windows.Forms.Label lblCena;
        private System.Windows.Forms.NumericUpDown numCena;
        private System.Windows.Forms.Label lblCenaZa;
        private System.Windows.Forms.Label lblObdobie;
        private System.Windows.Forms.RadioButton rbMesacne;
        private System.Windows.Forms.RadioButton rbRocne;
        private System.Windows.Forms.Label lblPlatba;
        private System.Windows.Forms.DateTimePicker dtpPlatba;
        private System.Windows.Forms.CheckBox chkPouzivam;
        private System.Windows.Forms.Button btnPridat;
        private System.Windows.Forms.GroupBox gbSuhrn;
        private System.Windows.Forms.Label lblMesacne;
        private System.Windows.Forms.Label lblRocne;
        private System.Windows.Forms.Label lblUspora;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.NumericUpDown numLimit;
        private System.Windows.Forms.ProgressBar progressLimit;
        private System.Windows.Forms.Label lblLimitInfo;
        private System.Windows.Forms.Label lblZoznam;
        private System.Windows.Forms.DataGridView dgvPredplatne;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNazov;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObdobie;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMesacne;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlatba;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPouzivam;
        private System.Windows.Forms.Label lblLegendaPlatba;
        private System.Windows.Forms.Label lblLegendaNepouzivam;
        private System.Windows.Forms.Button btnPrepnut;
        private System.Windows.Forms.Button btnOdstranit;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
