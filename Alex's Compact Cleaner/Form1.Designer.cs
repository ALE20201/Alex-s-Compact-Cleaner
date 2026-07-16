namespace Alex_s_Compact_Cleaner
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            selector_discos = new Panel();
            gb_cSeguridad = new GroupBox();
            btn_cSeguridad = new Button();
            gb_formateos = new GroupBox();
            btn_Pformateo = new Button();
            splitContainer1 = new SplitContainer();
            txt_sisarchivos = new Label();
            rbtn_ntfs = new RadioButton();
            rbtn_exfat = new RadioButton();
            rbtn_fat32 = new RadioButton();
            rbtn_seguro = new RadioButton();
            rbtn_rapido = new RadioButton();
            txt_formatMode = new Label();
            groupBox1 = new GroupBox();
            lblSaludResultado = new Label();
            btn_limpiarBasura = new Button();
            txt_Salud = new Label();
            gb_selectorDiscos = new GroupBox();
            comboBox_selector_Discos = new ComboBox();
            selector_discos.SuspendLayout();
            gb_cSeguridad.SuspendLayout();
            gb_formateos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox1.SuspendLayout();
            gb_selectorDiscos.SuspendLayout();
            SuspendLayout();
            // 
            // selector_discos
            // 
            selector_discos.AutoScroll = true;
            selector_discos.BackColor = SystemColors.Control;
            selector_discos.BorderStyle = BorderStyle.FixedSingle;
            selector_discos.Controls.Add(gb_cSeguridad);
            selector_discos.Controls.Add(gb_formateos);
            selector_discos.Controls.Add(groupBox1);
            selector_discos.Controls.Add(gb_selectorDiscos);
            selector_discos.Dock = DockStyle.Fill;
            selector_discos.Location = new Point(0, 0);
            selector_discos.Name = "selector_discos";
            selector_discos.Size = new Size(512, 463);
            selector_discos.TabIndex = 0;
            // 
            // gb_cSeguridad
            // 
            gb_cSeguridad.AutoSize = true;
            gb_cSeguridad.Controls.Add(btn_cSeguridad);
            gb_cSeguridad.Location = new Point(0, 367);
            gb_cSeguridad.Name = "gb_cSeguridad";
            gb_cSeguridad.Size = new Size(510, 87);
            gb_cSeguridad.TabIndex = 6;
            gb_cSeguridad.TabStop = false;
            gb_cSeguridad.Text = "GUARDADO DE DATOS";
            gb_cSeguridad.Enter += groupBox2_Enter_1;
            // 
            // btn_cSeguridad
            // 
            btn_cSeguridad.BackColor = Color.DarkGreen;
            btn_cSeguridad.Dock = DockStyle.Top;
            btn_cSeguridad.Font = new Font("Segoe UI", 12F);
            btn_cSeguridad.ForeColor = SystemColors.ButtonFace;
            btn_cSeguridad.Location = new Point(3, 23);
            btn_cSeguridad.Name = "btn_cSeguridad";
            btn_cSeguridad.Size = new Size(504, 54);
            btn_cSeguridad.TabIndex = 0;
            btn_cSeguridad.Text = "HACER COPIA DE SEGURIDAD";
            btn_cSeguridad.UseVisualStyleBackColor = false;
            btn_cSeguridad.Click += btn_cSeguridad_Click;
            // 
            // gb_formateos
            // 
            gb_formateos.BackColor = SystemColors.Control;
            gb_formateos.Controls.Add(btn_Pformateo);
            gb_formateos.Controls.Add(splitContainer1);
            gb_formateos.Dock = DockStyle.Top;
            gb_formateos.Location = new Point(0, 149);
            gb_formateos.Name = "gb_formateos";
            gb_formateos.Size = new Size(510, 218);
            gb_formateos.TabIndex = 4;
            gb_formateos.TabStop = false;
            gb_formateos.Text = "FORMATEOS (CUIDADO)";
            gb_formateos.Enter += groupBox2_Enter;
            // 
            // btn_Pformateo
            // 
            btn_Pformateo.BackColor = Color.DarkRed;
            btn_Pformateo.Dock = DockStyle.Bottom;
            btn_Pformateo.Font = new Font("Segoe UI", 12F);
            btn_Pformateo.ForeColor = SystemColors.Control;
            btn_Pformateo.Location = new Point(3, 164);
            btn_Pformateo.Name = "btn_Pformateo";
            btn_Pformateo.Size = new Size(504, 51);
            btn_Pformateo.TabIndex = 8;
            btn_Pformateo.Text = "PROCEDER CON EL FORMATEO";
            btn_Pformateo.UseVisualStyleBackColor = false;
            btn_Pformateo.Click += btn_Pformateo_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Top;
            splitContainer1.Location = new Point(3, 23);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(txt_sisarchivos);
            splitContainer1.Panel1.Controls.Add(rbtn_ntfs);
            splitContainer1.Panel1.Controls.Add(rbtn_exfat);
            splitContainer1.Panel1.Controls.Add(rbtn_fat32);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(rbtn_seguro);
            splitContainer1.Panel2.Controls.Add(rbtn_rapido);
            splitContainer1.Panel2.Controls.Add(txt_formatMode);
            splitContainer1.Size = new Size(504, 137);
            splitContainer1.SplitterDistance = 238;
            splitContainer1.TabIndex = 0;
            // 
            // txt_sisarchivos
            // 
            txt_sisarchivos.AutoSize = true;
            txt_sisarchivos.Location = new Point(13, 15);
            txt_sisarchivos.Name = "txt_sisarchivos";
            txt_sisarchivos.Size = new Size(142, 20);
            txt_sisarchivos.TabIndex = 4;
            txt_sisarchivos.Text = "Sistema de Archivos";
            txt_sisarchivos.Click += txt_sisarchivos_Click;
            // 
            // rbtn_ntfs
            // 
            rbtn_ntfs.AutoSize = true;
            rbtn_ntfs.BackColor = SystemColors.ActiveCaption;
            rbtn_ntfs.Location = new Point(13, 47);
            rbtn_ntfs.Name = "rbtn_ntfs";
            rbtn_ntfs.Size = new Size(101, 24);
            rbtn_ntfs.TabIndex = 2;
            rbtn_ntfs.Text = "NTFS (win)";
            rbtn_ntfs.UseVisualStyleBackColor = false;
            rbtn_ntfs.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rbtn_exfat
            // 
            rbtn_exfat.AutoSize = true;
            rbtn_exfat.Location = new Point(13, 77);
            rbtn_exfat.Name = "rbtn_exfat";
            rbtn_exfat.Size = new Size(139, 24);
            rbtn_exfat.TabIndex = 1;
            rbtn_exfat.Text = "exFAT (win/mac)";
            rbtn_exfat.UseVisualStyleBackColor = true;
            rbtn_exfat.CheckedChanged += rbtn_exfat_CheckedChanged;
            // 
            // rbtn_fat32
            // 
            rbtn_fat32.AutoSize = true;
            rbtn_fat32.Checked = true;
            rbtn_fat32.Location = new Point(13, 107);
            rbtn_fat32.Name = "rbtn_fat32";
            rbtn_fat32.Size = new Size(105, 24);
            rbtn_fat32.TabIndex = 0;
            rbtn_fat32.TabStop = true;
            rbtn_fat32.Text = "FAT32 (old)";
            rbtn_fat32.UseVisualStyleBackColor = true;
            rbtn_fat32.CheckedChanged += rbtn_CheckedChanged;
            // 
            // rbtn_seguro
            // 
            rbtn_seguro.AutoSize = true;
            rbtn_seguro.Location = new Point(16, 87);
            rbtn_seguro.Name = "rbtn_seguro";
            rbtn_seguro.Size = new Size(145, 24);
            rbtn_seguro.TabIndex = 7;
            rbtn_seguro.TabStop = true;
            rbtn_seguro.Text = "Formateo Seguro";
            rbtn_seguro.UseVisualStyleBackColor = true;
            // 
            // rbtn_rapido
            // 
            rbtn_rapido.AutoSize = true;
            rbtn_rapido.Location = new Point(16, 47);
            rbtn_rapido.Name = "rbtn_rapido";
            rbtn_rapido.Size = new Size(146, 24);
            rbtn_rapido.TabIndex = 6;
            rbtn_rapido.TabStop = true;
            rbtn_rapido.Text = "Formateo Rapido";
            rbtn_rapido.UseVisualStyleBackColor = true;
            rbtn_rapido.CheckedChanged += radioButton1_CheckedChanged_1;
            // 
            // txt_formatMode
            // 
            txt_formatMode.AutoSize = true;
            txt_formatMode.Location = new Point(16, 15);
            txt_formatMode.Name = "txt_formatMode";
            txt_formatMode.Size = new Size(138, 20);
            txt_formatMode.TabIndex = 5;
            txt_formatMode.Text = "Modo de Formateo";
            txt_formatMode.Click += txt_formatMode_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Controls.Add(lblSaludResultado);
            groupBox1.Controls.Add(btn_limpiarBasura);
            groupBox1.Controls.Add(txt_Salud);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 70);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(510, 79);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "ESTADO Y MANTENIMIENTO RAPIDO";
            groupBox1.Enter += groupBox1_Enter_1;
            // 
            // lblSaludResultado
            // 
            lblSaludResultado.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblSaludResultado.AutoSize = true;
            lblSaludResultado.Location = new Point(144, 41);
            lblSaludResultado.Name = "lblSaludResultado";
            lblSaludResultado.Size = new Size(36, 20);
            lblSaludResultado.TabIndex = 2;
            lblSaludResultado.Text = "N/A";
            // 
            // btn_limpiarBasura
            // 
            btn_limpiarBasura.Dock = DockStyle.Right;
            btn_limpiarBasura.Location = new Point(310, 23);
            btn_limpiarBasura.Name = "btn_limpiarBasura";
            btn_limpiarBasura.Size = new Size(197, 53);
            btn_limpiarBasura.TabIndex = 1;
            btn_limpiarBasura.Text = "Limpiar Basura del Disco";
            btn_limpiarBasura.UseVisualStyleBackColor = true;
            btn_limpiarBasura.Click += btn_limpiarBasura_Click;
            // 
            // txt_Salud
            // 
            txt_Salud.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txt_Salud.AutoSize = true;
            txt_Salud.Location = new Point(22, 41);
            txt_Salud.Name = "txt_Salud";
            txt_Salud.Size = new Size(127, 20);
            txt_Salud.TabIndex = 0;
            txt_Salud.Text = "Estado del Disco: ";
            // 
            // gb_selectorDiscos
            // 
            gb_selectorDiscos.BackColor = SystemColors.Control;
            gb_selectorDiscos.Controls.Add(comboBox_selector_Discos);
            gb_selectorDiscos.Dock = DockStyle.Top;
            gb_selectorDiscos.Location = new Point(0, 0);
            gb_selectorDiscos.Name = "gb_selectorDiscos";
            gb_selectorDiscos.Size = new Size(510, 70);
            gb_selectorDiscos.TabIndex = 2;
            gb_selectorDiscos.TabStop = false;
            gb_selectorDiscos.Text = "SELECCIONE EL DDISCO A FORMATEAR";
            gb_selectorDiscos.Enter += groupBox1_Enter;
            // 
            // comboBox_selector_Discos
            // 
            comboBox_selector_Discos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBox_selector_Discos.FormattingEnabled = true;
            comboBox_selector_Discos.Location = new Point(6, 26);
            comboBox_selector_Discos.Name = "comboBox_selector_Discos";
            comboBox_selector_Discos.Size = new Size(498, 28);
            comboBox_selector_Discos.TabIndex = 1;
            comboBox_selector_Discos.SelectedIndexChanged += comboBox_selector_Discos_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            BackColor = SystemColors.Control;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(512, 463);
            Controls.Add(selector_discos);
            HelpButton = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "Form1";
            SizeGripStyle = SizeGripStyle.Show;
            Text = "Alex's Compact Cleaner";
            Load += Form1_Load;
            selector_discos.ResumeLayout(false);
            selector_discos.PerformLayout();
            gb_cSeguridad.ResumeLayout(false);
            gb_formateos.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gb_selectorDiscos.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel selector_discos;
        private ComboBox comboBox_selector_Discos;
        private GroupBox gb_selectorDiscos;
        private GroupBox groupBox1;
        private Button btn_limpiarBasura;
        private Label txt_Salud;
        private GroupBox gb_formateos;
        private RadioButton rbtn_fat32;
        private RadioButton rbtn_ntfs;
        private RadioButton rbtn_exfat;
        private Label txt_formatMode;
        private Label txt_sisarchivos;
        private SplitContainer splitContainer1;
        private RadioButton rbtn_seguro;
        private RadioButton rbtn_rapido;
        private GroupBox gb_cSeguridad;
        private Button btn_cSeguridad;
        private Label lblSaludResultado;
        private Button btn_Pformateo;
    }
}
