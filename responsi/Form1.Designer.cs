namespace responsi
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
            lbl_title = new Label();
            lbl_title2 = new Label();
            gb_dev = new GroupBox();
            cb_kontrak = new ComboBox();
            cb_proyek = new ComboBox();
            txt_nama = new TextBox();
            lbl_proyek = new Label();
            lbl_status = new Label();
            lbl_nama = new Label();
            pb_logo = new PictureBox();
            gb_kinerja = new GroupBox();
            txt_bug = new TextBox();
            txt_fitur = new TextBox();
            lbl_fitur = new Label();
            lbl_bug = new Label();
            lbl_fitur2 = new Label();
            lbl_bug2 = new Label();
            gb_performa = new GroupBox();
            btnLoad = new Button();
            dgvData = new DataGridView();
            btn_insert = new Button();
            btn_delete = new Button();
            btn_update = new Button();
            gb_dev.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_logo).BeginInit();
            gb_kinerja.SuspendLayout();
            gb_performa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_title.Location = new Point(361, 19);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(70, 37);
            lbl_title.TabIndex = 0;
            lbl_title.Text = "APP";
            // 
            // lbl_title2
            // 
            lbl_title2.AutoSize = true;
            lbl_title2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_title2.Location = new Point(227, 56);
            lbl_title2.Name = "lbl_title2";
            lbl_title2.Size = new Size(370, 30);
            lbl_title2.TabIndex = 1;
            lbl_title2.Text = "Developer Team Performance Tracker";
            // 
            // gb_dev
            // 
            gb_dev.Controls.Add(cb_kontrak);
            gb_dev.Controls.Add(cb_proyek);
            gb_dev.Controls.Add(txt_nama);
            gb_dev.Controls.Add(lbl_proyek);
            gb_dev.Controls.Add(lbl_status);
            gb_dev.Controls.Add(lbl_nama);
            gb_dev.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gb_dev.Location = new Point(33, 105);
            gb_dev.Name = "gb_dev";
            gb_dev.Size = new Size(729, 172);
            gb_dev.TabIndex = 2;
            gb_dev.TabStop = false;
            gb_dev.Text = "DATA DEVELOPER";
            // 
            // cb_kontrak
            // 
            cb_kontrak.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cb_kontrak.FormattingEnabled = true;
            cb_kontrak.Location = new Point(120, 123);
            cb_kontrak.Name = "cb_kontrak";
            cb_kontrak.Size = new Size(344, 25);
            cb_kontrak.TabIndex = 8;
            // 
            // cb_proyek
            // 
            cb_proyek.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cb_proyek.FormattingEnabled = true;
            cb_proyek.Location = new Point(120, 74);
            cb_proyek.Name = "cb_proyek";
            cb_proyek.Size = new Size(344, 25);
            cb_proyek.TabIndex = 7;
            // 
            // txt_nama
            // 
            txt_nama.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_nama.Location = new Point(120, 25);
            txt_nama.Name = "txt_nama";
            txt_nama.Size = new Size(344, 25);
            txt_nama.TabIndex = 6;
            // 
            // lbl_proyek
            // 
            lbl_proyek.AutoSize = true;
            lbl_proyek.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_proyek.Location = new Point(6, 77);
            lbl_proyek.Name = "lbl_proyek";
            lbl_proyek.Size = new Size(85, 17);
            lbl_proyek.TabIndex = 2;
            lbl_proyek.Text = "Pilih Proyek : ";
            // 
            // lbl_status
            // 
            lbl_status.AutoSize = true;
            lbl_status.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_status.Location = new Point(6, 123);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(103, 17);
            lbl_status.TabIndex = 1;
            lbl_status.Text = "Status Kontrak : ";
            // 
            // lbl_nama
            // 
            lbl_nama.AutoSize = true;
            lbl_nama.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_nama.Location = new Point(6, 31);
            lbl_nama.Name = "lbl_nama";
            lbl_nama.Size = new Size(118, 17);
            lbl_nama.TabIndex = 0;
            lbl_nama.Text = "Nama Developer : ";
            // 
            // gb_kinerja
            // 
            gb_kinerja.Controls.Add(txt_bug);
            gb_kinerja.Controls.Add(txt_fitur);
            gb_kinerja.Controls.Add(lbl_fitur);
            gb_kinerja.Controls.Add(lbl_bug);
            gb_kinerja.Controls.Add(lbl_fitur2);
            gb_kinerja.Controls.Add(lbl_bug2);
            gb_kinerja.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gb_kinerja.Location = new Point(33, 283);
            gb_kinerja.Name = "gb_kinerja";
            gb_kinerja.Size = new Size(729, 108);
            gb_kinerja.TabIndex = 4;
            gb_kinerja.TabStop = false;
            gb_kinerja.Text = "DATA KINERJA";
            // 
            // txt_bug
            // 
            txt_bug.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_bug.Location = new Point(89, 56);
            txt_bug.Name = "txt_bug";
            txt_bug.Size = new Size(90, 25);
            txt_bug.TabIndex = 5;
            // 
            // txt_fitur
            // 
            txt_fitur.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_fitur.Location = new Point(89, 22);
            txt_fitur.Name = "txt_fitur";
            txt_fitur.Size = new Size(90, 25);
            txt_fitur.TabIndex = 3;
            // 
            // lbl_fitur
            // 
            lbl_fitur.AutoSize = true;
            lbl_fitur.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_fitur.Location = new Point(6, 25);
            lbl_fitur.Name = "lbl_fitur";
            lbl_fitur.Size = new Size(88, 17);
            lbl_fitur.TabIndex = 4;
            lbl_fitur.Text = "Fitur Selesai : ";
            // 
            // lbl_bug
            // 
            lbl_bug.AutoSize = true;
            lbl_bug.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_bug.Location = new Point(6, 64);
            lbl_bug.Name = "lbl_bug";
            lbl_bug.Size = new Size(85, 17);
            lbl_bug.TabIndex = 3;
            lbl_bug.Text = "Jumlah Bug : ";
            // 
            // lbl_fitur2
            // 
            lbl_fitur2.AutoSize = true;
            lbl_fitur2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_fitur2.Location = new Point(185, 25);
            lbl_fitur2.Name = "lbl_fitur2";
            lbl_fitur2.Size = new Size(178, 17);
            lbl_fitur2.TabIndex = 2;
            lbl_fitur2.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // lbl_bug2
            // 
            lbl_bug2.AutoSize = true;
            lbl_bug2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_bug2.Location = new Point(185, 64);
            lbl_bug2.Name = "lbl_bug2";
            lbl_bug2.Size = new Size(175, 17);
            lbl_bug2.TabIndex = 1;
            lbl_bug2.Text = "Jumlah bug yang ditemukan)";
            // 
            // gb_performa
            // 
            gb_performa.Controls.Add(btnLoad);
            gb_performa.Controls.Add(dgvData);
            gb_performa.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gb_performa.Location = new Point(33, 441);
            gb_performa.Name = "gb_performa";
            gb_performa.Size = new Size(729, 192);
            gb_performa.TabIndex = 5;
            gb_performa.TabStop = false;
            gb_performa.Text = "DAFTAR PERFORMA TIM";
            // 
            // btnLoad
            // 
            btnLoad.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(648, 152);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 31);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(6, 26);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(717, 120);
            dgvData.TabIndex = 0;
            // 
            // btn_insert
            // 
            btn_insert.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_insert.Location = new Point(93, 397);
            btn_insert.Name = "btn_insert";
            btn_insert.Size = new Size(141, 38);
            btn_insert.TabIndex = 6;
            btn_insert.Text = "INSERT";
            btn_insert.UseVisualStyleBackColor = true;
            btn_insert.Click += btn_insert_Click;
            // 
            // btn_delete
            // 
            btn_delete.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_delete.Location = new Point(551, 397);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(141, 38);
            btn_delete.TabIndex = 7;
            btn_delete.Text = "DELETE";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_update
            // 
            btn_update.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_update.Location = new Point(321, 397);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(141, 38);
            btn_update.TabIndex = 8;
            btn_update.Text = "UPDATE";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 637);
            Controls.Add(btn_update);
            Controls.Add(btn_delete);
            Controls.Add(btn_insert);
            Controls.Add(gb_performa);
            Controls.Add(gb_kinerja);
            Controls.Add(pb_logo);
            Controls.Add(gb_dev);
            Controls.Add(lbl_title2);
            Controls.Add(lbl_title);
            Name = "Form1";
            Text = "Form1";
            gb_dev.ResumeLayout(false);
            gb_dev.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb_logo).EndInit();
            gb_kinerja.ResumeLayout(false);
            gb_kinerja.PerformLayout();
            gb_performa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_title;
        private Label lbl_title2;
        private GroupBox gb_dev;
        private PictureBox pb_logo;
        private Label lbl_proyek;
        private Label lbl_status;
        private Label lbl_nama;
        private GroupBox gb_kinerja;
        private Label lbl_fitur;
        private Label lbl_bug;
        private Label lbl_fitur2;
        private Label lbl_bug2;
        private GroupBox gb_performa;
        private DataGridView dgvData;
        private Button btn_insert;
        private Button btn_delete;
        private Button btn_update;
        private TextBox txt_fitur;
        private TextBox txt_bug;
        private TextBox txt_nama;
        private ComboBox cb_kontrak;
        private ComboBox cb_proyek;
        private Button btnLoad;
    }
}
