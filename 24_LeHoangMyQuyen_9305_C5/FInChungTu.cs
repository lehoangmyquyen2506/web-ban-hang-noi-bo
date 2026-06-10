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
    public partial class FInChungTu : Form
    {
        string maChungTuCanIn;
        KETNOI data = new KETNOI();
        public FInChungTu(string maCT)
        {
            InitializeComponent();
            this.maChungTuCanIn = maCT;
        }

        private void FInChungTu_Load(object sender, EventArgs e)
        {
            LoadReport();
        }
        private void LoadReport()
        {
            try
            {
                // 1. VIẾT CÂU SQL (đã fix Alias và dùng LEFT JOIN cho an toàn)
                string sql = @"
            SELECT 
                H.MaChungTuBanHang AS MaChungTu,
                H.NgayChungTu,
                H.TienHang,              
                H.TienThueGTGT,            
                H.TongTien AS TongTienThanhToan,
                
                KH.TenKhachHang,
                KH.DiaChi AS DiaChiKhachHang,
                NV.TenNhanVien AS TenNhanVien,

                CT.SoLuong,
                CT.DonViTinh,
                CT.DonGia,
                CT.ThanhTien,
                
                SP.MaSanPham AS MaSanPham,    -- FIX ALIAS MÃ SP
                SP.TenSanPham AS TenSanPham   -- FIX ALIAS TÊN SP
            FROM ChungTuBanHang H
            LEFT JOIN KhachHang KH ON H.MaKhachHang = KH.MaKhachHang
            LEFT JOIN NhanVien NV ON H.MaNhanVien = NV.MaNhanVien
            JOIN ChiTietChungTuBanHang CT ON H.MaChungTuBanHang = CT.MaChungTuBanHang
            LEFT JOIN SanPham SP ON CT.MaSanPham = SP.MaSanPham
            WHERE H.MaChungTuBanHang = @MaCT";

                // 2. Thực thi và Đổ dữ liệu
                SqlCommand cmd = new SqlCommand(sql, data.getconnect());
                cmd.Parameters.AddWithValue("@MaCT", this.maChungTuCanIn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Khởi tạo DataSet
                // Đảm bảo tên DataSet và Tên Bảng (dtInChungTu) là chính xác
                _24_LeHoangMyQuyen_9305_C5.dsChungTu ds = new _24_LeHoangMyQuyen_9305_C5.dsChungTu();
                da.Fill(ds, "dtInChungTu"); // Tên bảng trong DataSet

                DataTable dtKiemTra = ds.Tables["dtInChungTu"];

                if (dtKiemTra.Rows.Count == 0)
                {
                    MessageBox.Show("Mã Chứng Từ '" + this.maChungTuCanIn + "' không tìm thấy chi tiết. Report sẽ hiển thị trống.",
                                   "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // 3. Load Report và Hiển thị
                rptChungTuBanHang rpt = new rptChungTuBanHang();

                // CHỈ ĐỊNH NGUỒN LÀ DATATABLE CẦN THIẾT
                // dtInChungTu là tên bảng trong file dsChungTu.xsd
                rpt.SetDataSource(ds.Tables["dtInChungTu"]);

                // crystalReportViewer1 phải là tên chính xác của control trên Form FInChungTu
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in ấn: " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
