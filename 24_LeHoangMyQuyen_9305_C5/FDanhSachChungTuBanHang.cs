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
    public partial class FDanhSachChungTuBanHang : Form
    {

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();
        public FDanhSachChungTuBanHang()
        {
            InitializeComponent();
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FHome home = new FHome();
            home.Show();
        }

        private void loadChungTuBanHang()
        {
            string str =
                "select a.MaChungTuBanHang as [Mã CTBH], b.MaNhanVien as [Mã nhân viên], b.TenNhanVien as [Tên nhân viên], \r\nc.MaKhachHang as [Mã khách hàng], " +
                "c.TenKhachHang as [Tên khách hàng], NgayChungTu as [Ngày Chứng Từ], NgayHachToan as [Ngày hạch toán], \r\nTienHang as [Tiền hàng], TienThueGTGT as [Tiền thuế GTGT],TongTien as [Tổng tiền], DienGiai as [Diễn giải]\r\n" +
                "from ChungTuBanHang a join NhanVien b on a.MaNhanVien = b.MaNhanVien join KhachHang c on a.MaKhachHang = c.MaKhachHang";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvChungTuBanHang.DataSource = dt;
        }

        private void btnThemCTBH_Click(object sender, EventArgs e)
        {
            FChungTuBanHang chungtubanhang = new FChungTuBanHang();
            chungtubanhang.ShowDialog();
        }



        private void FDanhSachChungTuBanHang_Load(object sender, EventArgs e)
        {
            loadChungTuBanHang();
            dgvChungTuBanHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietChungTuBanHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            loadChiTietChungTuBanHang1();
        }

        private void dgvChungTuBanHang_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                txtMACTBANHANG.Text = dgvChungTuBanHang.CurrentRow.Cells[0].Value.ToString();



            }
            catch { }
        }



        private void loadChiTietChungTuBanHang1()
        {

            string mact = txtMACTBANHANG.Text;
            string str = "select MaChiTietCTBH as [Mã chi tiết CTBH], MaChungTuBanHang as [Mã CTBH], MaSanPham as [Mã sản phẩm], DonViTinh as [Đơn vị tính], SoLuong as [Số lượng], DonGia as [Đơn giá], ThanhTien as [Thành tiền]\r\nfrom ChiTietChungTuBanHang where MaChungTuBanHang =N'" + mact + "' ";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvChiTietChungTuBanHang.DataSource = dt;


        }

        private void txtMACTBANHANG_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtMACTBANHANG_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void txtMACTBANHANG_TextChanged(object sender, EventArgs e)
        {
            loadChiTietChungTuBanHang1();
        }

        private void btnXoaCTBH_Click(object sender, EventArgs e)
        {
            string mact = txtMACTBANHANG.Text;

            // Kiểm tra xem có mã nào được chọn không
            if (string.IsNullOrEmpty(mact))
            {
                MessageBox.Show("Bạn chưa chọn chứng từ để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bước 2: Hỏi xác nhận trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa Chứng từ '" + mact + "' và TẤT CẢ chi tiết của nó không? Hành động này không thể hoàn tác.",
                                              "Xác nhận xóa",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {

                    string sql_delete_details = "DELETE FROM ChiTietChungTuBanHang WHERE MaChungTuBanHang = N'" + mact + "'";
                    string sql_delete_header = "DELETE FROM ChungTuBanHang WHERE MaChungTuBanHang = N'" + mact + "'";


                    data.ExcuteNonQuery(sql_delete_details);
                    data.ExcuteNonQuery(sql_delete_header);

                    MessageBox.Show("Đã xóa chứng từ '" + mact + "' thành công.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    loadChungTuBanHang();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa chứng từ: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSuaCTBH_Click(object sender, EventArgs e)
        {
            // Bước 1: Lấy mã chứng từ đang chọn
            string mact = txtMACTBANHANG.Text;

            // Kiểm tra xem có mã nào được chọn không
            if (string.IsNullOrEmpty(mact))
            {
                MessageBox.Show("Bạn chưa chọn chứng từ để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bước 2: Mở form FChungTuBanHang và "truyền" mã chứng từ này qua
            // (Chúng ta sẽ phải sửa FChungTuBanHang để nhận mã này)
            FChungTuBanHang formSua = new FChungTuBanHang(mact); // Dùng một constructor mới
            formSua.ShowDialog();

            // Bước 3: Sau khi formSua đóng, tải lại dữ liệu mới
            loadChungTuBanHang();
            loadChiTietChungTuBanHang1();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string searchTerm = txtTimKiem.Text.Trim();

            // Nếu ô tìm kiếm rỗng, tải lại toàn bộ danh sách và thoát
            if (string.IsNullOrEmpty(searchTerm))
            {
                loadChungTuBanHang();
                return;
            }

            // Câu SELECT và FROM cơ bản (dùng cho cả 3 trường hợp)
            // Chúng ta không cần 'DISTINCT' hay 'JOIN' thêm nữa
            string sqlQuery = @"
                SELECT 
                    a.MaChungTuBanHang as [Mã CTBH], b.MaNhanVien as [Mã nhân viên], b.TenNhanVien as [Tên nhân viên], 
                    c.MaKhachHang as [Mã khách hàng], c.TenKhachHang as [Tên khách hàng], NgayChungTu as [Ngày Chứng Từ], NgayHachToan as [Ngày hạch toán], 
                    TienHang as [Tiền hàng], TienThueGTGT as [Tiền thuế GTGT],TongTien as [Tổng tiền], DienGiai as [Diễn giải]
                FROM ChungTuBanHang a 
                JOIN NhanVien b ON a.MaNhanVien = b.MaNhanVien 
                JOIN KhachHang c ON a.MaKhachHang = c.MaKhachHang
            "; // Lưu ý: sqlQuery đã chứa cả SELECT và FROM

            // Phần WHERE sẽ được xây dựng động
            string sqlWhere = "";

            // --- ĐÂY LÀ PHẦN SỬA ĐỔI ---

            if (rbMaNhanVien.Checked) // 1. Tìm theo Mã Nhân Viên
            {
                // Cột 'Mã nhân viên' trong SQL là 'b.MaNhanVien'
                sqlWhere = " WHERE b.MaNhanVien LIKE @searchTerm";
            }
            else if (rbMaKhachHang.Checked) // 2. Tìm theo Mã Khách Hàng (Giữ nguyên)
            {
                // Cột 'Mã khách hàng' là 'c.MaKhachHang'
                sqlWhere = " WHERE c.MaKhachHang LIKE @searchTerm";
            }
            else if (rbMaChungTu.Checked) // 3. Tìm theo Mã Chứng Từ Bán Hàng
            {
                // Cột 'Mã CTBH' trong SQL là 'a.MaChungTuBanHang'
                sqlWhere = " WHERE a.MaChungTuBanHang LIKE @searchTerm";
            }
            else
            {
                // Cập nhật lại thông báo lỗi
                MessageBox.Show("Vui lòng chọn một tiêu chí tìm kiếm (Mã Nhân Viên, Mã Khách Hàng, hoặc Mã CTBH).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // --- HẾT SỬA ĐỔI ---

            // --- Thực thi câu lệnh SQL ---
            try
            {
                // Ghép các phần lại thành câu SQL hoàn chỉnh
                string finalSql = sqlQuery + sqlWhere;

                // Sử dụng SqlParameter để an toàn
                SqlDataAdapter da = new SqlDataAdapter(finalSql, data.getconnect());
                da.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Cập nhật lại DataGridView
                dgvChungTuBanHang.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvChiTietChungTuBanHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnInChungTu_Click(object sender, EventArgs e)
        {
            if (dgvChungTuBanHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn chứng từ cần in!");
                return;
            }

            // Lấy mã chứng từ (Giả sử cột Mã nằm ở ô số 0 hoặc tên cột là "Mã CTBH")
            string maCT = dgvChungTuBanHang.CurrentRow.Cells["Mã CTBH"].Value.ToString();

            // Mở form in và truyền mã qua
            FInChungTu f = new FInChungTu(maCT);
            f.ShowDialog();
        }
    }
    
}
