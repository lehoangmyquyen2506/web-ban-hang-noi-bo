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
using static _24_LeHoangMyQuyen_9305_C5.FDanhSachChungTuBanHang;
using static _24_LeHoangMyQuyen_9305_C5.FDanhSachPhieuXuat;
using static _24_LeHoangMyQuyen_9305_C5.FNguoiDung;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FThongKe : Form
    {
        KETNOI data = new KETNOI();
        private string cheDoHienTai = "";
        public FThongKe()
        {
            InitializeComponent();
        }

        public class ChiTietPhieuXuat
        {
            
        }

        public static List<ChiTietPhieuXuat> danhSachChiTiet = new List<ChiTietPhieuXuat>();

        
        private void DgvThongKe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }


        private void dgvDanhSachNguoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FHome home = new FHome();
            home.Show();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FThongKe_Load(object sender, EventArgs e)
        {
            //cboLocNhanh.Items.AddRange(new string[] { "Hôm nay", "Hôm qua", "Tháng này", "Tháng trước", "Năm nay" });

            // 2. Chọn mặc định
           
           // cboLocNhanh.SelectedIndex = 2;    // Mặc định chọn "Tháng này"
         
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

       // private void cboLocNhanh_SelectedIndexChanged(object sender, EventArgs e)
       // {
       //     DateTime today = DateTime.Now;
       //     switch (cboLocNhanh.Text)
       //     {
       //         case "Hôm nay": dtpTuNgay.Value = today; dtpDenNgay.Value = today; break;
       //         case "Tháng này":
       //             dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
       //             dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1).AddDays(-1);
       //             break;
       //             // ... các case khác ...
       //     }
       //     // Tự động load lại nếu đã chọn chế độ
       //     if (!string.IsNullOrEmpty(cheDoHienTai)) LoadDuLieuTongQuat();
       //// }

        private void SanPham_Click(object sender, EventArgs e)
        {
            cheDoHienTai = "SANPHAM";
            // Đổi màu button để biết đang chọn (Optional)
            btnSanPham.BackColor = Color.LightBlue;
            btnNhanVien.BackColor = Color.WhiteSmoke;
            btnKhachHang.BackColor = Color.WhiteSmoke;

            LoadDuLieuTongQuat();
        }

        private void NhanVien_Click(object sender, EventArgs e)
        {
            cheDoHienTai = "NHANVIEN";
            // Đổi màu
            btnNhanVien.BackColor = Color.LightBlue;
            btnSanPham.BackColor = Color.WhiteSmoke;
            btnKhachHang.BackColor = Color.WhiteSmoke;

            LoadDuLieuTongQuat();
        }

        private void KhachHang_Click(object sender, EventArgs e)
        {
            cheDoHienTai = "KHACHHANG";
            // Đổi màu
            btnKhachHang.BackColor = Color.LightBlue;
            btnSanPham.BackColor = Color.WhiteSmoke;
            btnNhanVien.BackColor = Color.WhiteSmoke;

            LoadDuLieuTongQuat();
        }
        private void LoadDuLieuTongQuat()
        {
            // 1. Lấy khoảng thời gian (Chuẩn hóa giờ để lọc chính xác)
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1); // 23:59:59

            string sql = "";

            try
            {
                // 2. Tạo câu SQL dựa trên chế độ đang chọn
                if (cheDoHienTai == "SANPHAM")
                {
                    sql = @"
                SELECT 
                    SP.MaSanPham AS [Mã],
                    SP.TenSanPham AS [Tên Sản Phẩm],
                    SUM(CT.SoLuong) AS [Số Lượng Bán],
                    SUM(CT.ThanhTien) AS [Doanh Thu]
                FROM ChiTietChungTuBanHang CT
                JOIN ChungTuBanHang H ON CT.MaChungTuBanHang = H.MaChungTuBanHang
                JOIN SanPham SP ON CT.MaSanPham = SP.MaSanPham
                WHERE H.NgayChungTu BETWEEN @Tu AND @Den
                GROUP BY SP.MaSanPham, SP.TenSanPham";
                }
                else if (cheDoHienTai == "NHANVIEN")
                {
                    sql = @"
                SELECT 
                    NV.MaNhanVien AS [Mã],
                    NV.TenNhanVien AS [Tên Nhân Viên],
                    COUNT(H.MaChungTuBanHang) AS [Số Đơn Hàng],
                    SUM(H.TongTien) AS [Doanh Thu Mang Về]
                FROM ChungTuBanHang H
                JOIN NhanVien NV ON H.MaNhanVien = NV.MaNhanVien
                WHERE H.NgayChungTu BETWEEN @Tu AND @Den
                GROUP BY NV.MaNhanVien, NV.TenNhanVien";
                }
                else if (cheDoHienTai == "KHACHHANG")
                {
                    sql = @"
                SELECT 
                    KH.MaKhachHang AS [Mã],
                    KH.TenKhachHang AS [Tên Khách Hàng],
                    COUNT(H.MaChungTuBanHang) AS [Số Đơn Đã Mua],
                    SUM(H.TongTien) AS [Tổng Tiền Mua]
                FROM ChungTuBanHang H
                JOIN KhachHang KH ON H.MaKhachHang = KH.MaKhachHang
                WHERE H.NgayChungTu BETWEEN @Tu AND @Den
                GROUP BY KH.MaKhachHang, KH.TenKhachHang";
                }

                // Nếu chưa chọn chế độ nào thì thoát
                if (string.IsNullOrEmpty(sql)) return;

                // 3. Thực thi SQL để lấy dữ liệu mới
                SqlCommand cmd = new SqlCommand(sql, data.getconnect());
                cmd.Parameters.AddWithValue("@Tu", tuNgay);
                cmd.Parameters.AddWithValue("@Den", denNgay);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // ====================================================================
                // PHẦN SỬA LỖI QUAN TRỌNG: LÀM SẠCH LƯỚI TRƯỚC KHI GÁN
                // ====================================================================

                // Bước 1: Ngắt kết nối dữ liệu cũ
                dgvThongTinThongKe.DataSource = null;

                // Bước 2: Xóa sạch các cột cũ (để tránh tên cột cũ chồng lên cột mới)
                dgvThongTinThongKe.Columns.Clear();

                // Bước 3: Gán dữ liệu mới vào lưới TRÊN
                dgvThongTinThongKe.DataSource = dt;
                dgvThongTinThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Bước 4: Định dạng tiền tệ (nếu có hàm Format)
                FormatLuoiTien(dgvThongTinThongKe);

                // Bước 5: Xóa trắng lưới DƯỚI (Chi tiết) để tránh nhầm lẫn
                dgvChiTietThongKe.DataSource = null;
                dgvChiTietThongKe.Columns.Clear(); // Cũng xóa cột lưới dưới cho sạch sẽ
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tổng quát: " + ex.Message);
            }
        }

        private void dgvThongTinThongKe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra click hợp lệ
            if (e.RowIndex < 0 || dgvThongTinThongKe.DataSource == null) return;

            // Lấy Mã (Giả sử cột đầu tiên luôn là Mã: Mã SP, Mã NV, hoặc Mã KH)
            string maDuocChon = dgvThongTinThongKe.Rows[e.RowIndex].Cells[0].Value.ToString();

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);
            string sqlChiTiet = "";

            if (cheDoHienTai == "SANPHAM")
            {
                // Xem chi tiết các lần bán của Sản phẩm này
                sqlChiTiet = @"
            SELECT 
                H.MaChungTuBanHang AS [Mã HĐ],
                H.NgayChungTu AS [Ngày Bán],
                KH.TenKhachHang AS [Khách Mua],
                CT.SoLuong AS [Số Lượng],
                CT.DonGia AS [Đơn Giá],
                CT.ThanhTien AS [Thành Tiền]
            FROM ChiTietChungTuBanHang CT
            JOIN ChungTuBanHang H ON CT.MaChungTuBanHang = H.MaChungTuBanHang
            JOIN KhachHang KH ON H.MaKhachHang = KH.MaKhachHang
            WHERE CT.MaSanPham = @Ma AND H.NgayChungTu BETWEEN @Tu AND @Den
            ORDER BY H.NgayChungTu DESC";
            }
            else if (cheDoHienTai == "NHANVIEN")
            {
                // Xem chi tiết các hóa đơn Nhân viên này lập
                sqlChiTiet = @"
            SELECT 
                H.MaChungTuBanHang AS [Mã HĐ],
                H.NgayChungTu AS [Ngày Lập],
                KH.TenKhachHang AS [Khách Hàng],
                H.DienGiai AS [Diễn Giải],
                H.TongTien AS [Tổng Tiền HĐ]
            FROM ChungTuBanHang H
            JOIN KhachHang KH ON H.MaKhachHang = KH.MaKhachHang
            WHERE H.MaNhanVien = @Ma AND H.NgayChungTu BETWEEN @Tu AND @Den
            ORDER BY H.NgayChungTu DESC";
            }
            else if (cheDoHienTai == "KHACHHANG")
            {
                // Xem chi tiết lịch sử mua hàng của Khách này
                sqlChiTiet = @"
            SELECT 
                H.MaChungTuBanHang AS [Mã HĐ],
                H.NgayChungTu AS [Ngày Mua],
                NV.TenNhanVien AS [NV Bán],
                H.TongTien AS [Giá Trị Đơn]
            FROM ChungTuBanHang H
            JOIN NhanVien NV ON H.MaNhanVien = NV.MaNhanVien
            WHERE H.MaKhachHang = @Ma AND H.NgayChungTu BETWEEN @Tu AND @Den
            ORDER BY H.NgayChungTu DESC";
            }

            // Thực thi và đổ vào lưới DƯỚI (dgvChiTietThongKe)
            try
            {
                SqlCommand cmd = new SqlCommand(sqlChiTiet, data.getconnect());
                cmd.Parameters.AddWithValue("@Ma", maDuocChon);
                cmd.Parameters.AddWithValue("@Tu", tuNgay);
                cmd.Parameters.AddWithValue("@Den", denNgay);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvChiTietThongKe.DataSource = dt;
                dgvChiTietThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                FormatLuoiTien(dgvChiTietThongKe);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xem chi tiết: " + ex.Message);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cheDoHienTai))
            {
                MessageBox.Show("Vui lòng chọn loại thống kê (Sản phẩm/Nhân viên/Khách hàng) trước.");
                return;
            }
            LoadDuLieuTongQuat();
        }
        private void FormatLuoiTien(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                // Nếu tên cột có chữ "Tiền", "Doanh Thu", "Giá"
                if (col.Name.Contains("Tiền") || col.Name.Contains("Doanh") || col.Name.Contains("Giá"))
                {
                    col.DefaultCellStyle.Format = "N0"; // 1,000,000
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
