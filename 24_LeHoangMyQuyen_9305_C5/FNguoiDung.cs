using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FNguoiDung : Form
    {
        public FNguoiDung()
        {
            InitializeComponent();
        }

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        private void loadNhanVien()
        {
            string str = "select a.MaNhanVien as [Mã nhân viên], a.TenNhanVien as [Tên Nhân Viên], a.SoDienThoai as [Số điện thoại], \r\na.Email as [Email], a.MaPhongBan as [Mã Phòng Ban], b.TenPhongBan as [Tên phòng ban], a.MaVaiTro as [Mã vai trò], c.TenVaiTro as [Tên Vai Trò] \r\nfrom NhanVien a left join PhongBan b\r\non a.MaPhongBan = b.MaPhongBan \r\nleft join VaiTro c on a.MaVaiTro = c.MaVaiTro";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvNhanVien.DataSource = dt;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FHome home = new FHome();
            home.Show();

        }


        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            FNguoiDung_CT nguoidungct = new FNguoiDung_CT();
            this.Hide();
            nguoidungct.ShowDialog();
            this.Show();
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            // Lấy mã nhân viên đang được chọn từ Textbox
            string manv = txtMaNhanVien.Text;

            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(manv))
            {
                MessageBox.Show("Vui lòng chọn một nhân viên cần xóa từ danh sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhân viên '{manv}'? \nLưu ý: Thao tác này sẽ xóa mọi tài khoản liên quan.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            // 3. Thực hiện xóa với Transaction
            SqlConnection conn = data.getconnect();
            SqlTransaction transaction = null;

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                transaction = conn.BeginTransaction();

                // 3.1. Xóa TÀI KHOẢN (FK từ TaiKhoan -> NhanVien)
                // Nếu nhân viên không có tài khoản, lệnh này vẫn chạy an toàn.
                string sqlDeleteTaiKhoan = "DELETE FROM TaiKhoan WHERE MaNhanVien = @MaNV";
                using (SqlCommand cmd = new SqlCommand(sqlDeleteTaiKhoan, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MaNV", manv);
                    cmd.ExecuteNonQuery();
                }

                // 3.2. CẬP NHẬT/XÓA CHỨNG TỪ BÁN HÀNG (FK từ ChungTuBanHang -> NhanVien)
                // Lựa chọn: 
                //   A) Xóa chứng từ (Nếu muốn loại bỏ hoàn toàn lịch sử). 
                //   B) Set MaNhanVien về NULL (Nếu muốn giữ lại lịch sử hóa đơn). 
                // -> Chọn B (Giữ lại lịch sử hóa đơn, chỉ cần set MaNhanVien = NULL)

                string sqlUpdateCTBH = "UPDATE ChungTuBanHang SET MaNhanVien = NULL WHERE MaNhanVien = @MaNV";
                using (SqlCommand cmd = new SqlCommand(sqlUpdateCTBH, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MaNV", manv);
                    cmd.ExecuteNonQuery();
                }

                // 3.3. Xóa chính NHÂN VIÊN
                string sqlDeleteNhanVien = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNV";
                using (SqlCommand cmd = new SqlCommand(sqlDeleteNhanVien, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MaNV", manv);
                    cmd.ExecuteNonQuery();
                }

                // 4. Hoàn tất giao dịch
                transaction.Commit();
                MessageBox.Show($"Đã xóa nhân viên '{manv}' thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tải lại dữ liệu trên form
                loadNhanVien();

                // Xóa thông tin trên Textboxes sau khi xóa thành công (Optional)
                txtMaNhanVien.Clear();
                // ... (xóa các textbox khác) ...
            }
            catch (Exception ex)
            {
                // Hoàn tác giao dịch nếu có bất kỳ lỗi nào xảy ra
                try { transaction?.Rollback(); } catch { }
                MessageBox.Show($"Xóa thất bại! Lỗi: {ex.Message}", "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnSuaThongTinNV_Click(object sender, EventArgs e)
        {
            string manv = txtMaNhanVien.Text;
            string sdt = txtSDT.Text;
            string hoten = txtHoTenNV.Text;
            string email = txtEmail.Text;

            string mapb = txtMaPhongBan.Text;
            string mavt = txtMaVaiTro.Text;

            FNguoiDung_CT h = new FNguoiDung_CT(manv, sdt, hoten, email, mapb, mavt);

            h.ShowDialog();
        }

        private void btnTimKiemNV_Click(object sender, EventArgs e)
        {
            DataView dv = ((DataTable)dgvNhanVien.DataSource).DefaultView;

            string filterExpression = "";
            string searchTerm = txtTim.Text.Replace("'", "''"); // Xử lý ký tự '

            if (rb1.Checked) // Giả sử rb1 là Mã nhân viên
            {
                filterExpression = string.Format("[Mã nhân viên] LIKE '%{0}%'", searchTerm);
            }
            else if (rb2.Checked) // Giả sử rb2 là Tên nhân viên
            {
                filterExpression = string.Format("[Tên Nhân Viên] LIKE '%{0}%'", searchTerm);
            }
            else if (rb3.Checked) // Giả sử rb3 là Mã phòng ban
            {
                // Tên cột này (viết hoa) phải khớp với alias trong loadNhanVien
                filterExpression = string.Format("[Mã Phòng Ban] LIKE '%{0}%'", searchTerm);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một tiêu chí tìm kiếm.");
                return;
            }

            // Áp dụng bộ lọc
            dv.RowFilter = filterExpression;
        }

        private void FNguoiDung_Load(object sender, EventArgs e)
        {
            loadNhanVien();
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

       

        private void loadChiTietTaiKhoan(string maNhanVien)
        {
            if (string.IsNullOrEmpty(maNhanVien))
            {
                dgvChiTietTaiKhoan.DataSource = null;
                return;
            }

            try
            {
                // === SỬA CÂU SQL TẠI ĐÂY ===
                // Thêm JOIN với bảng NhanVien (b) để lấy được b.TenNhanVien
                string strSql = @"
                    SELECT 
                        a.MaTaiKhoan as [Mã tài khoản], 
                        a.MatKhau as [Mật khẩu], 
                        a.MaNhanVien as [Mã nhân viên], 
                        b.TenNhanVien as [Tên nhân viên], 
                        a.Quyen as [Quyền] 
                    FROM TaiKhoan a
                    LEFT JOIN NhanVien b ON a.MaNhanVien = b.MaNhanVien
                    WHERE a.MaNhanVien = @MaNV"; // Dùng parameter @MaNV

                // Giả sử biến 'data' là đối tượng KETNOI của bạn
                SqlDataAdapter da = new SqlDataAdapter(strSql, data.getconnect());

                // Thêm parameter @MaNV để tránh lỗi SQL Injection
                da.SelectCommand.Parameters.AddWithValue("@MaNV", maNhanVien);

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Gán dữ liệu cho lưới chi tiết (lưới bên dưới)
                dgvChiTietTaiKhoan.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết tài khoản: " + ex.Message);
                dgvChiTietTaiKhoan.DataSource = null;
            }
        }

        private void dgvNhanVien_SelectionChanged_1(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào đang được chọn không
                if (dgvNhanVien.CurrentRow != null && dgvNhanVien.CurrentRow.Cells[0].Value != null)
                {
                    DataGridViewRow row = dgvNhanVien.CurrentRow;

                    // 1. Tải dữ liệu lên các TextBoxes
                    txtMaNhanVien.Text = row.Cells[0].Value.ToString();
                    txtHoTenNV.Text = row.Cells[1].Value.ToString();
                    txtSDT.Text = row.Cells[2].Value.ToString();
                    txtEmail.Text = row.Cells[3].Value.ToString();
                    txtMaPhongBan.Text = row.Cells[4].Value.ToString();
                    txtTenPhongBan.Text = row.Cells[5].Value.ToString();
                    txtMaVaiTro.Text = row.Cells[6].Value.ToString();

                    // 2. Tải chi tiết tài khoản (dùng chính mã nhân viên đó)
                    string maNV = row.Cells[0].Value.ToString();
                    loadChiTietTaiKhoan(maNV);
                }
                else
                {
                    // Nếu không có dòng nào được chọn (ví dụ: grid rỗng)
                    loadChiTietTaiKhoan(null); // Xóa lưới bên dưới
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi có thể phát sinh khi grid đang tải hoặc thay đổi nhanh
                loadChiTietTaiKhoan(null);
            }
        }
    }
}
    

