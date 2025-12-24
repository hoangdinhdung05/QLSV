using System.Data;
using Microsoft.Data.SqlClient;

namespace KiemTra.UI;

public partial class StudentUI : Form
{
    private DataTable _dtStudents;
    private bool _isAdding = false;
    
    public StudentUI()
    {
        InitializeComponent();
        Load += StudentUI_Load;

        btnThem.Click += btnThem_Click;
        btnSua.Click  += btnSua_Click;
        btnXoa.Click  += btnXoa_Click;
        btnGhi.Click  += btnGhi_Click;
        btnHuy.Click  += btnHuy_Click;
        btnSearch.Click += btnSearch_Click;

        dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
    }

    // private void StudentUI_Load(object? sender, EventArgs e)
    // {
    //     rbMale.Checked = true;
    //     LoadStudents();
    //     SetInputEnabled(false);
    //     SetButtonIdle();
    // }
    private void StudentUI_Load(object? sender, EventArgs e)
    {
        rbMale.Checked = true;
        LoadStudents("", -1);
        SetInputEnabled(false);
        SetButtonIdle();
    }


    // private void LoadStudents(string keyword = null)
    // {
    //     string sql = "SELECT * FROM tblSinhVien";
    //     
    //     if (!string.IsNullOrWhiteSpace(keyword))
    //     {
    //         sql += " WHERE TenSV LIKE @kw";
    //     }
    //
    //     sql += " ORDER BY ID DESC";
    //
    //     using SqlConnection connection = new SqlConnection(DBConfig.connectionString);
    //     using SqlCommand command = new SqlCommand(sql, connection);
    //     
    //     if (!string.IsNullOrWhiteSpace(keyword))
    //     {
    //         command.Parameters.AddWithValue("@kw", "%" + keyword + "%");
    //     }
    //
    //     SqlDataAdapter da = new SqlDataAdapter(command);
    //     _dtStudents = new DataTable();
    //     da.Fill(_dtStudents);
    //
    //     dgvStudents.DataSource = _dtStudents;
    //
    //     if (dgvStudents.Rows.Count > 0)
    //     {
    //         dgvStudents.Rows[0].Selected = true;
    //         BindRowToForm();
    //     }
    // }
    
    private void LoadStudents(string keyword = null, int hocVan = -1)
    {
        string sql = "SELECT * FROM tblSinhVien WHERE 1=1";

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            sql += " AND TenSV LIKE @kw";
        }

        if (hocVan != -1)
        {
            sql += " AND TrinhDoHocVan = @hocVan";
        }

        sql += " ORDER BY ID DESC";

        using SqlConnection connection = new SqlConnection(DBConfig.connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            command.Parameters.AddWithValue("@kw", "%" + keyword + "%");
        }

        if (hocVan != -1)
        {
            command.Parameters.AddWithValue("@hocVan", hocVan);
        }

        SqlDataAdapter da = new SqlDataAdapter(command);
        _dtStudents = new DataTable();
        da.Fill(_dtStudents);

        dgvStudents.DataSource = _dtStudents;

        if (dgvStudents.Rows.Count > 0)
        {
            dgvStudents.Rows[0].Selected = true;
            BindRowToForm();
        }
    }
    
    private void btnThem_Click(object? sender, EventArgs e)
    {
        _isAdding = true;
        ClearForm();
        SetInputEnabled(true);
        SetButtonEdit();
        txtFullName.Focus(); // Con trỏ vào ô đầu tiên
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        
        _isAdding = false;
        SetInputEnabled(true);
        SetButtonEdit();
        txtFullName.Focus();
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow == null || string.IsNullOrEmpty(txtID.Text))
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
    
        string tenSV = txtFullName.Text;
        var result = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa sinh viên '{tenSV}'?", 
            "Xác nhận xóa", 
            MessageBoxButtons.YesNo, 
            MessageBoxIcon.Question);
    
        if (result == DialogResult.Yes)
        {
            try
            {
                using SqlConnection connection = new SqlConnection(DBConfig.connectionString);
                connection.Open();
                string sql = "DELETE FROM tblSinhVien WHERE ID=@ID";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ID", Convert.ToInt32(txtID.Text));
            
                int rowsAffected = command.ExecuteNonQuery();
            
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa sinh viên thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // LoadStudents();
                    LoadStudents(txtSearch.Text.Trim(), cboSearchHocVan.SelectedIndex - 1);
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Lỗi cơ sở dữ liệu: {sqlEx.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
    private void btnGhi_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Họ tên không được để trống!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }
        
        if (txtFullName.Text.Trim().Length > 100)
        {
            MessageBox.Show("Họ tên không được vượt quá 100 ký tự!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }
        
        if (dtpNgaySinh.Value > DateTime.Now)
        {
            MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dtpNgaySinh.Focus();
            return;
        }
        
        int age = DateTime.Now.Year - dtpNgaySinh.Value.Year;
        if (age < 16 || age > 100)
        {
            MessageBox.Show("Tuổi sinh viên phải từ 16 đến 100!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dtpNgaySinh.Focus();
            return;
        }
        
        if (!rbMale.Checked && !rbFemale.Checked)
        {
            MessageBox.Show("Vui lòng chọn giới tính!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            rbMale.Focus();
            return;
        }
        
        if (cboHocVan.SelectedIndex == -1)
        {
            MessageBox.Show("Vui lòng chọn trình độ học vấn!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboHocVan.Focus();
            return;
        }
        
        if (txtQueQuan.Text.Trim().Length > 200)
        {
            MessageBox.Show("Quê quán không được vượt quá 200 ký tự!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtQueQuan.Focus();
            return;
        }
        
        if (txtDiaChi.Text.Trim().Length > 200)
        {
            MessageBox.Show("Địa chỉ không được vượt quá 200 ký tự!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDiaChi.Focus();
            return;
        }
        
        if (txtGhiChu.Text.Trim().Length > 300)
        {
            MessageBox.Show("Ghi chú không được vượt quá 300 ký tự!", "Lỗi nhập liệu", 
                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtGhiChu.Focus();
            return;
        }
        
        try
        {
            using SqlConnection connection = new SqlConnection(DBConfig.connectionString);
            connection.Open();
            SqlCommand command;

            if (_isAdding)
            {
                string sql = "INSERT INTO tblSinhVien (TenSV, NgaySinh, GioiTinh, TrinhDoHocVan, QueQuan, DiaChi, GhiChu) " +
                             "VALUES (@TenSV, @NgaySinh, @GioiTinh, @TrinhDoHocVan, @QueQuan, @DiaChi, @GhiChu)";
                command = new SqlCommand(sql, connection);
            }
            else
            {
                string sql = "UPDATE tblSinhVien SET TenSV=@TenSV, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, " +
                             "TrinhDoHocVan=@TrinhDoHocVan, QueQuan=@QueQuan, DiaChi=@DiaChi, GhiChu=@GhiChu " +
                             "WHERE ID=@ID";
                command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ID", Convert.ToInt32(txtID.Text));
            }
            
            command.Parameters.AddWithValue("@TenSV", txtFullName.Text.Trim());
            command.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date); 
            command.Parameters.AddWithValue("@GioiTinh", rbMale.Checked ? 1 : 0);
            command.Parameters.AddWithValue("@TrinhDoHocVan", cboHocVan.SelectedIndex);
            command.Parameters.AddWithValue("@QueQuan", string.IsNullOrWhiteSpace(txtQueQuan.Text) ? DBNull.Value : txtQueQuan.Text.Trim());
            command.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(txtDiaChi.Text) ? DBNull.Value : txtDiaChi.Text.Trim());
            command.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(txtGhiChu.Text) ? DBNull.Value : txtGhiChu.Text.Trim());
            
            int rowsAffected = command.ExecuteNonQuery();
            
            if (rowsAffected > 0)
            {
                MessageBox.Show(
                    _isAdding ? "Thêm mới sinh viên thành công!" : "Cập nhật thông tin sinh viên thành công!", 
                    "Thành công", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
                
                SetInputEnabled(false);
                SetButtonIdle();
                // LoadStudents();
                LoadStudents(txtSearch.Text.Trim(), cboSearchHocVan.SelectedIndex - 1);
            }
            else
            {
                MessageBox.Show("Không thể lưu dữ liệu. Vui lòng thử lại!", "Lỗi", 
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (SqlException sqlEx)
        {
            MessageBox.Show($"Lỗi cơ sở dữ liệu: {sqlEx.Message}", "Lỗi", 
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", 
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    
    private void btnHuy_Click(object? sender, EventArgs e)
    {
        SetInputEnabled(false);
        SetButtonIdle();
        if (dgvStudents.CurrentRow != null)
        {
            BindRowToForm();
        }
    }
    
    // private void btnSearch_Click(object? sender, EventArgs e)
    // {
    //     LoadStudents(txtSearch.Text.Trim());
    // }
    
    private void btnSearch_Click(object? sender, EventArgs e)
    {
        string keyword = txtSearch.Text.Trim();
        int hocVan = cboSearchHocVan.SelectedIndex - 1; 
        // 0 = tất cả → -1

        LoadStudents(keyword, hocVan);
    }

    
    private void dgvStudents_SelectionChanged(object sender, EventArgs e)
    {
        if (btnGhi.Enabled) return;
        BindRowToForm();
    }

    private void BindRowToForm()
    {
        if (dgvStudents.CurrentRow == null) return;
        var row = dgvStudents.CurrentRow;
    
        txtID.Text = row.Cells["ID"].Value.ToString();
        txtFullName.Text = row.Cells["TenSV"].Value.ToString();
        dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
        
        int gt = Convert.ToInt32(row.Cells["GioiTinh"].Value);
        rbMale.Checked = gt == 1;
        rbFemale.Checked = gt == 0;
        
        int trinhDo = Convert.ToInt32(row.Cells["TrinhDoHocVan"].Value);
        cboHocVan.SelectedIndex = trinhDo; // 0: Tiến sĩ, 1: Thạc sĩ, 2: Đại học, 3: Khác
        
        txtQueQuan.Text = row.Cells["QueQuan"].Value?.ToString() ?? "";
        txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
        txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";
    }
    
    private void ClearForm()
    {
        txtID.Clear();
        txtFullName.Clear();
        dtpNgaySinh.Value = DateTime.Today;
        rbMale.Checked = true;
        cboHocVan.SelectedIndex = 2; // Mặc định: Đại học
        txtQueQuan.Clear();
        txtDiaChi.Clear();
        txtGhiChu.Clear();
    }
    
    private void SetButtonIdle()
    {
        btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = true;
        btnGhi.Enabled = btnHuy.Enabled = false;
    }

    private void SetButtonEdit()
    {
        btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = false;
        btnGhi.Enabled = btnHuy.Enabled = true;
    }
    
    private void SetInputEnabled(bool enable)
    {
        txtFullName.Enabled = enable;
        dtpNgaySinh.Enabled = enable;
        rbMale.Enabled = rbFemale.Enabled = enable;
        cboHocVan.Enabled = enable;
        txtQueQuan.Enabled = enable;
        txtDiaChi.Enabled = enable;
        txtGhiChu.Enabled = enable;
    }
}