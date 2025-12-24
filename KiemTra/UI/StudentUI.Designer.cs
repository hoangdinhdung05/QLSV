using System.ComponentModel;
using System.Windows.Forms;

namespace KiemTra.UI
{
    partial class StudentUI
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbTitle = new System.Windows.Forms.Label();
            lbId = new System.Windows.Forms.Label();
            lbFullName = new System.Windows.Forms.Label();
            lbNgaySinh = new System.Windows.Forms.Label();
            lbGioiTinh = new System.Windows.Forms.Label();
            lbHocVan = new System.Windows.Forms.Label();
            lbQueQuan = new System.Windows.Forms.Label();
            lbDiaChi = new System.Windows.Forms.Label();
            lbGhiChu = new System.Windows.Forms.Label();
            txtID = new System.Windows.Forms.TextBox();
            txtFullName = new System.Windows.Forms.TextBox();
            dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            cboHocVan = new System.Windows.Forms.ComboBox();
            txtQueQuan = new System.Windows.Forms.TextBox();
            txtDiaChi = new System.Windows.Forms.TextBox();
            txtGhiChu = new System.Windows.Forms.TextBox();
            dgvStudents = new System.Windows.Forms.DataGridView();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnGhi = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            rbMale = new System.Windows.Forms.RadioButton();
            rbFemale = new System.Windows.Forms.RadioButton();
            lbSearch = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            cboSearchHocVan = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lbTitle
            // 
            lbTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lbTitle.Location = new System.Drawing.Point(1, 9);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new System.Drawing.Size(1350, 61);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "QUẢN LÝ SINH VIÊN";
            lbTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbId
            // 
            lbId.Location = new System.Drawing.Point(60, 100);
            lbId.Name = "lbId";
            lbId.Size = new System.Drawing.Size(130, 30);
            lbId.TabIndex = 1;
            lbId.Text = "Mã sinh viên";
            // 
            // lbFullName
            // 
            lbFullName.Location = new System.Drawing.Point(60, 155);
            lbFullName.Name = "lbFullName";
            lbFullName.Size = new System.Drawing.Size(130, 30);
            lbFullName.TabIndex = 2;
            lbFullName.Text = "Họ và tên";
            // 
            // lbNgaySinh
            // 
            lbNgaySinh.Location = new System.Drawing.Point(60, 210);
            lbNgaySinh.Name = "lbNgaySinh";
            lbNgaySinh.Size = new System.Drawing.Size(130, 30);
            lbNgaySinh.TabIndex = 3;
            lbNgaySinh.Text = "Ngày sinh";
            // 
            // lbGioiTinh
            // 
            lbGioiTinh.Location = new System.Drawing.Point(60, 265);
            lbGioiTinh.Name = "lbGioiTinh";
            lbGioiTinh.Size = new System.Drawing.Size(130, 30);
            lbGioiTinh.TabIndex = 4;
            lbGioiTinh.Text = "Giới tính";
            // 
            // lbHocVan
            // 
            lbHocVan.Location = new System.Drawing.Point(720, 100);
            lbHocVan.Name = "lbHocVan";
            lbHocVan.Size = new System.Drawing.Size(160, 30);
            lbHocVan.TabIndex = 5;
            lbHocVan.Text = "Trình độ học vấn";
            // 
            // lbQueQuan
            // 
            lbQueQuan.Location = new System.Drawing.Point(720, 155);
            lbQueQuan.Name = "lbQueQuan";
            lbQueQuan.Size = new System.Drawing.Size(160, 30);
            lbQueQuan.TabIndex = 6;
            lbQueQuan.Text = "Quê quán";
            // 
            // lbDiaChi
            // 
            lbDiaChi.Location = new System.Drawing.Point(720, 210);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new System.Drawing.Size(160, 30);
            lbDiaChi.TabIndex = 7;
            lbDiaChi.Text = "Địa chỉ";
            // 
            // lbGhiChu
            // 
            lbGhiChu.Location = new System.Drawing.Point(720, 265);
            lbGhiChu.Name = "lbGhiChu";
            lbGhiChu.Size = new System.Drawing.Size(160, 30);
            lbGhiChu.TabIndex = 8;
            lbGhiChu.Text = "Ghi chú";
            // 
            // txtID
            // 
            txtID.Location = new System.Drawing.Point(210, 97);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new System.Drawing.Size(350, 39);
            txtID.TabIndex = 9;
            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(210, 152);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(350, 39);
            txtFullName.TabIndex = 10;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new System.Drawing.Point(210, 207);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new System.Drawing.Size(350, 39);
            dtpNgaySinh.TabIndex = 11;
            // 
            // cboHocVan
            // 
            cboHocVan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboHocVan.FormattingEnabled = true;
            cboHocVan.Items.AddRange(new object[] { "Tiến sĩ", "Thạc sĩ", "Đại học", "Khác" });
            cboHocVan.Location = new System.Drawing.Point(900, 97);
            cboHocVan.Name = "cboHocVan";
            cboHocVan.Size = new System.Drawing.Size(330, 40);
            cboHocVan.TabIndex = 13;
            // 
            // txtQueQuan
            // 
            txtQueQuan.Location = new System.Drawing.Point(900, 152);
            txtQueQuan.Name = "txtQueQuan";
            txtQueQuan.Size = new System.Drawing.Size(330, 39);
            txtQueQuan.TabIndex = 14;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new System.Drawing.Point(900, 207);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new System.Drawing.Size(330, 39);
            txtDiaChi.TabIndex = 15;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new System.Drawing.Point(900, 262);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new System.Drawing.Size(330, 80);
            txtGhiChu.TabIndex = 16;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new System.Drawing.Point(60, 415);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 82;
            dgvStudents.RowTemplate.Height = 33;
            dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new System.Drawing.Size(1170, 335);
            dgvStudents.TabIndex = 17;
            // 
            // btnThem
            // 
            btnThem.Location = new System.Drawing.Point(60, 310);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(130, 45);
            btnThem.TabIndex = 18;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new System.Drawing.Point(210, 310);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(130, 45);
            btnSua.TabIndex = 19;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new System.Drawing.Point(360, 310);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(130, 45);
            btnXoa.TabIndex = 20;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnGhi
            // 
            btnGhi.Location = new System.Drawing.Point(926, 357);
            btnGhi.Name = "btnGhi";
            btnGhi.Size = new System.Drawing.Size(150, 45);
            btnGhi.TabIndex = 21;
            btnGhi.Text = "Ghi dữ liệu";
            btnGhi.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new System.Drawing.Point(1080, 357);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(150, 45);
            btnHuy.TabIndex = 22;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // rbMale
            // 
            rbMale.Location = new System.Drawing.Point(210, 265);
            rbMale.Name = "rbMale";
            rbMale.Size = new System.Drawing.Size(120, 35);
            rbMale.TabIndex = 23;
            rbMale.TabStop = true;
            rbMale.Text = "Nam";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.Location = new System.Drawing.Point(350, 265);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new System.Drawing.Size(120, 35);
            rbFemale.TabIndex = 24;
            rbFemale.TabStop = true;
            rbFemale.Text = "Nữ";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // lbSearch
            // 
            lbSearch.Location = new System.Drawing.Point(60, 365);
            lbSearch.Name = "lbSearch";
            lbSearch.Size = new System.Drawing.Size(150, 30);
            lbSearch.TabIndex = 25;
            lbSearch.Text = "Tìm kiếm tên:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(210, 360);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(350, 39);
            txtSearch.TabIndex = 26;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(580, 358);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(120, 42);
            btnSearch.TabIndex = 27;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // cboSearchHocVan
            // 
            cboSearchHocVan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboSearchHocVan.Items.AddRange(new object[] { "Tất cả", "Tiến sĩ", "Thạc sĩ", "Đại học", "Khác" });
            cboSearchHocVan.Location = new System.Drawing.Point(720, 360);
            cboSearchHocVan.Name = "cboSearchHocVan";
            cboSearchHocVan.Size = new System.Drawing.Size(200, 40);
            cboSearchHocVan.TabIndex = 28;
            // 
            // StudentUI
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1350, 780);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lbSearch);
            Controls.Add(rbFemale);
            Controls.Add(rbMale);
            Controls.Add(btnHuy);
            Controls.Add(btnGhi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvStudents);
            Controls.Add(txtGhiChu);
            Controls.Add(txtDiaChi);
            Controls.Add(txtQueQuan);
            Controls.Add(cboHocVan);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtFullName);
            Controls.Add(txtID);
            Controls.Add(lbGhiChu);
            Controls.Add(lbDiaChi);
            Controls.Add(lbQueQuan);
            Controls.Add(lbHocVan);
            Controls.Add(lbGioiTinh);
            Controls.Add(lbNgaySinh);
            Controls.Add(lbFullName);
            Controls.Add(lbId);
            Controls.Add(lbTitle);
            Controls.Add(cboSearchHocVan);
            Margin = new System.Windows.Forms.Padding(4);
            Text = "Quản lý sinh viên";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbTitle;
        private Label lbId;
        private Label lbFullName;
        private Label lbNgaySinh;
        private Label lbGioiTinh;
        private Label lbHocVan;
        private Label lbQueQuan;
        private Label lbDiaChi;
        private Label lbGhiChu;

        private TextBox txtID;
        private TextBox txtFullName;
        private DateTimePicker dtpNgaySinh;
        private ComboBox cboHocVan;
        private TextBox txtQueQuan;
        private TextBox txtDiaChi;
        private TextBox txtGhiChu;

        private DataGridView dgvStudents;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnHuy;

        private RadioButton rbMale;
        private RadioButton rbFemale;

        private Label lbSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private ComboBox cboSearchHocVan;
    }
}
