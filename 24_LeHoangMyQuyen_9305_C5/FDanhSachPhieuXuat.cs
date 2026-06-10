using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FDanhSachPhieuXuat : Form
    {

        public FDanhSachPhieuXuat()
        {
            InitializeComponent();
            LoadDanhSachPhieuXuat();
        }

        private void LoadDanhSachPhieuXuat()
        {
            dgvPhieuXuat.DataSource = null;
            dgvPhieuXuat.DataSource = danhSachPhieuXuat.Select(p => new
            {
                p.MaPhieu,
                p.NhanVien,
                p.KhachHang,
                p.NgayChungTu,
                p.NgayHachToan,
                TongTien = p.TongTien.ToString("N0")
            }).ToList();

            if (dgvPhieuXuat.Columns.Count > 0)
                dgvPhieuXuat.Columns[0].HeaderText = "Mã phiếu xuất";
        }

        public class PhieuXuat
        {
            public string MaPhieu { get; set; }
            public string NhanVien { get; set; }
            public string KhachHang { get; set; }
            public DateTime NgayChungTu { get; set; }
            public DateTime NgayHachToan { get; set; }
            public decimal TongTien { get; set; }
            public List<ChiTietPhieuXuat> ChiTiet { get; set; } = new List<ChiTietPhieuXuat>();

        }

        public static List<PhieuXuat> danhSachPhieuXuat = new List<PhieuXuat>
        {
            new PhieuXuat { MaPhieu = "PX001", NhanVien = "ND001", KhachHang = "Lê Thanh Nhàn", NgayChungTu = DateTime.Today.AddDays(-1), NgayHachToan = DateTime.Today, TongTien = 1680000 },
            new PhieuXuat { MaPhieu = "PX002", NhanVien = "ND003", KhachHang = "Lưu Minh Hoa", NgayChungTu = DateTime.Today.AddDays(-2), NgayHachToan = DateTime.Today.AddDays(-1), TongTien = 1788000 },
            new PhieuXuat { MaPhieu = "PX003", NhanVien = "ND005", KhachHang = "Minh Quang Tùng", NgayChungTu = DateTime.Today.AddDays(-3), NgayHachToan = DateTime.Today.AddDays(-2), TongTien = 5820000 },
            new PhieuXuat { MaPhieu = "PX004", NhanVien = "ND009", KhachHang = "Nguyễn Thị Mai", NgayChungTu = DateTime.Today.AddDays(-4), NgayHachToan = DateTime.Today.AddDays(-3), TongTien = 4940000 },
            new PhieuXuat { MaPhieu = "PX005", NhanVien = "ND008", KhachHang = "Siêu thị BigC", NgayChungTu = DateTime.Today.AddDays(-5), NgayHachToan = DateTime.Today.AddDays(-4), TongTien = 5870000 },
            new PhieuXuat { MaPhieu = "PX006", NhanVien = "ND007", KhachHang = "Lê Ánh Hồng", NgayChungTu = DateTime.Today.AddDays(-6), NgayHachToan = DateTime.Today.AddDays(-5), TongTien = 5735000 },
            new PhieuXuat { MaPhieu = "PX007", NhanVien = "ND009", KhachHang = "Cửa hàng ABC", NgayChungTu = DateTime.Today.AddDays(-7), NgayHachToan = DateTime.Today.AddDays(-6), TongTien = 5140000 },
            new PhieuXuat { MaPhieu = "PX008", NhanVien = "ND008", KhachHang = "Văn Anh Khánh", NgayChungTu = DateTime.Today.AddDays(-8), NgayHachToan = DateTime.Today.AddDays(-7), TongTien = 6300000 },
            new PhieuXuat { MaPhieu = "PX009", NhanVien = "ND005", KhachHang = "Cửa hàng Hoa Mai", NgayChungTu = DateTime.Today.AddDays(-9), NgayHachToan = DateTime.Today.AddDays(-8), TongTien = 5940000 },
            new PhieuXuat { MaPhieu = "PX010", NhanVien = "ND007", KhachHang = "Trương Mỹ Lan", NgayChungTu = DateTime.Today.AddDays(-10), NgayHachToan = DateTime.Today.AddDays(-9), TongTien = 5800000 },
            new PhieuXuat { MaPhieu = "PX011", NhanVien = "ND004", KhachHang = "Tạp hóa Ánh Dương", NgayChungTu = DateTime.Today.AddDays(-11), NgayHachToan = DateTime.Today.AddDays(-10), TongTien = 6090000 },
            new PhieuXuat { MaPhieu = "PX012", NhanVien = "ND002", KhachHang = "Minh Thị Trinh", NgayChungTu = DateTime.Today.AddDays(-12), NgayHachToan = DateTime.Today.AddDays(-11), TongTien = 5845000 },
            new PhieuXuat { MaPhieu = "PX013", NhanVien = "ND001", KhachHang = "Siêu thị MegaMart", NgayChungTu = DateTime.Today.AddDays(-13), NgayHachToan = DateTime.Today.AddDays(-12), TongTien = 6245000 },
            new PhieuXuat { MaPhieu = "PX014", NhanVien = "ND003", KhachHang = "Cửa hàng Tươi Xanh", NgayChungTu = DateTime.Today.AddDays(-14), NgayHachToan = DateTime.Today.AddDays(-13), TongTien = 5820000 },
            new PhieuXuat { MaPhieu = "PX015", NhanVien = "ND002", KhachHang = "Nguyễn Văn Hiếu", NgayChungTu = DateTime.Today.AddDays(-15), NgayHachToan = DateTime.Today.AddDays(-14), TongTien = 6180000 }

        };

        public class ChiTietPhieuXuat
        {
            public string MaPhieu { get; set; }
            public string MaSanPham { get; set; }
            public string TenSanPham { get; set; }
            public string DonViTinh { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
        }


        public static List<ChiTietPhieuXuat> danhSachChiTiet = new List<ChiTietPhieuXuat>
        {
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP011", TenSanPham = "Twister Dứa 330ml", DonViTinh = "Chai", SoLuong = 3, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 4, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP016", TenSanPham = "Twister Mix Hộp 250ml", DonViTinh = "Hộp", SoLuong = 10, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP008", TenSanPham = "Twister Tropical Mix 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP023", TenSanPham = "Twister Chanh Muối 500ml", DonViTinh = "Chai", SoLuong = 10, DonGia = 14000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 4, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP001", TenSanPham = "Twister Cam 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX001", MaSanPham = "SP005", TenSanPham = "Twister Cam 1L", DonViTinh = "Chai", SoLuong = 7, DonGia = 25000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 3, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP020", TenSanPham = "Twister Tropical Pack 6 chai", DonViTinh = "Lốc", SoLuong = 12, DonGia = 60000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP009", TenSanPham = "Twister Nho 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP015", TenSanPham = "Twister Xoài Đặc Biệt 500ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 15000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP016", TenSanPham = "Twister Mix Hộp 250ml", DonViTinh = "Hộp", SoLuong = 4, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP021", TenSanPham = "Twister Cam Mật Ong 330ml", DonViTinh = "Chai", SoLuong = 9, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP017", TenSanPham = "Twister Cam Hộp 250ml", DonViTinh = "Hộp", SoLuong = 9, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX002", MaSanPham = "SP025", TenSanPham = "Twister Mix Vị Nhiệt Đới 1L", DonViTinh = "Chai", SoLuong = 12, DonGia = 27000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP007", TenSanPham = "Twister Dâu 1L", DonViTinh = "Chai", SoLuong = 13, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP011", TenSanPham = "Twister Dứa 330ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 4, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP013", TenSanPham = "Twister Chanh Leo 330ml", DonViTinh = "Chai", SoLuong = 12, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 12, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP003", TenSanPham = "Twister Dâu 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP021", TenSanPham = "Twister Cam Mật Ong 330ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX003", MaSanPham = "SP005", TenSanPham = "Twister Cam 1L", DonViTinh = "Chai", SoLuong = 3, DonGia = 25000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP001", TenSanPham = "Twister Cam 330ml", DonViTinh = "Chai", SoLuong = 7, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP016", TenSanPham = "Twister Mix Hộp 250ml", DonViTinh = "Hộp", SoLuong = 9, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP006", TenSanPham = "Twister Xoài 1L", DonViTinh = "Chai", SoLuong = 12, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP015", TenSanPham = "Twister Xoài Đặc Biệt 500ml", DonViTinh = "Chai", SoLuong = 4, DonGia = 15000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP021", TenSanPham = "Twister Cam Mật Ong 330ml", DonViTinh = "Chai", SoLuong = 12, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP009", TenSanPham = "Twister Nho 330ml", DonViTinh = "Chai", SoLuong = 12, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP003", TenSanPham = "Twister Dâu 330ml", DonViTinh = "Chai", SoLuong = 4, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX004", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 11, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP012", TenSanPham = "Twister Kiwi 330ml", DonViTinh = "Chai", SoLuong = 4, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP017", TenSanPham = "Twister Cam Hộp 250ml", DonViTinh = "Hộp", SoLuong = 12, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP013", TenSanPham = "Twister Chanh Leo 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 14, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP006", TenSanPham = "Twister Xoài 1L", DonViTinh = "Chai", SoLuong = 8, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP009", TenSanPham = "Twister Nho 330ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP008", TenSanPham = "Twister Tropical Mix 330ml", DonViTinh = "Chai", SoLuong = 3, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX005", MaSanPham = "SP007", TenSanPham = "Twister Dâu 1L", DonViTinh = "Chai", SoLuong = 12, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP007", TenSanPham = "Twister Dâu 1L", DonViTinh = "Chai", SoLuong = 7, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 9, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 6, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP005", TenSanPham = "Twister Cam 1L", DonViTinh = "Chai", SoLuong = 13, DonGia = 25000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP020", TenSanPham = "Twister Tropical Pack 6 chai", DonViTinh = "Lốc", SoLuong = 9, DonGia = 60000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP022", TenSanPham = "Twister Dâu Tằm 330ml", DonViTinh = "Chai", SoLuong = 10, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP017", TenSanPham = "Twister Cam Hộp 250ml", DonViTinh = "Hộp", SoLuong = 14, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX006", MaSanPham = "SP008", TenSanPham = "Twister Tropical Mix 330ml", DonViTinh = "Chai", SoLuong = 12, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP020", TenSanPham = "Twister Tropical Pack 6 chai", DonViTinh = "Lốc", SoLuong = 13, DonGia = 60000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP006", TenSanPham = "Twister Xoài 1L", DonViTinh = "Chai", SoLuong = 12, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP012", TenSanPham = "Twister Kiwi 330ml", DonViTinh = "Chai", SoLuong = 11, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 10, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 11, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP011", TenSanPham = "Twister Dứa 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP003", TenSanPham = "Twister Dâu 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX007", MaSanPham = "SP022", TenSanPham = "Twister Dâu Tằm 330ml", DonViTinh = "Chai", SoLuong = 11, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 3, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP020", TenSanPham = "Twister Tropical Pack 6 chai", DonViTinh = "Lốc", SoLuong = 11, DonGia = 60000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 8, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP007", TenSanPham = "Twister Dâu 1L", DonViTinh = "Chai", SoLuong = 3, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP005", TenSanPham = "Twister Cam 1L", DonViTinh = "Chai", SoLuong = 3, DonGia = 25000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 8, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP022", TenSanPham = "Twister Dâu Tằm 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX008", MaSanPham = "SP025", TenSanPham = "Twister Mix Vị Nhiệt Đới 1L", DonViTinh = "Chai", SoLuong = 9, DonGia = 27000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP013", TenSanPham = "Twister Chanh Leo 330ml", DonViTinh = "Chai", SoLuong = 12, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP003", TenSanPham = "Twister Dâu 330ml", DonViTinh = "Chai", SoLuong = 7, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP006", TenSanPham = "Twister Xoài 1L", DonViTinh = "Chai", SoLuong = 14, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP002", TenSanPham = "Twister Táo 330ml", DonViTinh = "Chai", SoLuong = 7, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP016", TenSanPham = "Twister Mix Hộp 250ml", DonViTinh = "Hộp", SoLuong = 3, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 7, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP017", TenSanPham = "Twister Cam Hộp 250ml", DonViTinh = "Hộp", SoLuong = 14, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX009", MaSanPham = "SP022", TenSanPham = "Twister Dâu Tằm 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP025", TenSanPham = "Twister Mix Vị Nhiệt Đới 1L", DonViTinh = "Chai", SoLuong = 5, DonGia = 27000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP007", TenSanPham = "Twister Dâu 1L", DonViTinh = "Chai", SoLuong = 13, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP008", TenSanPham = "Twister Tropical Mix 330ml", DonViTinh = "Chai", SoLuong = 4, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP018", TenSanPham = "Twister Dứa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 14, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP003", TenSanPham = "Twister Dâu 330ml", DonViTinh = "Chai", SoLuong = 7, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP014", TenSanPham = "Twister Cam Đặc Biệt 500ml", DonViTinh = "Chai", SoLuong = 6, DonGia = 15000 },
    new ChiTietPhieuXuat { MaPhieu = "PX010", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 8, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP017", TenSanPham = "Twister Cam Hộp 250ml", DonViTinh = "Hộp", SoLuong = 14, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP016", TenSanPham = "Twister Mix Hộp 250ml", DonViTinh = "Hộp", SoLuong = 10, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP002", TenSanPham = "Twister Táo 330ml", DonViTinh = "Chai", SoLuong = 9, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP011", TenSanPham = "Twister Dứa 330ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 6, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP014", TenSanPham = "Twister Cam Đặc Biệt 500ml", DonViTinh = "Chai", SoLuong = 13, DonGia = 15000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP025", TenSanPham = "Twister Mix Vị Nhiệt Đới 1L", DonViTinh = "Chai", SoLuong = 4, DonGia = 27000 },
    new ChiTietPhieuXuat { MaPhieu = "PX011", MaSanPham = "SP008", TenSanPham = "Twister Tropical Mix 330ml", DonViTinh = "Chai", SoLuong = 11, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP013", TenSanPham = "Twister Chanh Leo 330ml", DonViTinh = "Chai", SoLuong = 3, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 11, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP021", TenSanPham = "Twister Cam Mật Ong 330ml", DonViTinh = "Chai", SoLuong = 6, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP001", TenSanPham = "Twister Cam 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 13, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP020", TenSanPham = "Twister Tropical Pack 6 chai", DonViTinh = "Lốc", SoLuong = 12, DonGia = 60000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP006", TenSanPham = "Twister Xoài 1L", DonViTinh = "Chai", SoLuong = 15, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX012", MaSanPham = "SP016", TenSanPham = "Twister Mix Hộp 250ml", DonViTinh = "Hộp", SoLuong = 3, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP002", TenSanPham = "Twister Táo 330ml", DonViTinh = "Chai", SoLuong = 11, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP013", TenSanPham = "Twister Chanh Leo 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP012", TenSanPham = "Twister Kiwi 330ml", DonViTinh = "Chai", SoLuong = 8, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP021", TenSanPham = "Twister Cam Mật Ong 330ml", DonViTinh = "Chai", SoLuong = 14, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP011", TenSanPham = "Twister Dứa 330ml", DonViTinh = "Chai", SoLuong = 13, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP020", TenSanPham = "Twister Tropical Pack 6 chai", DonViTinh = "Lốc", SoLuong = 13, DonGia = 60000 },
    new ChiTietPhieuXuat { MaPhieu = "PX013", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 9, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP022", TenSanPham = "Twister Dâu Tằm 330ml", DonViTinh = "Chai", SoLuong = 9, DonGia = 13000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP014", TenSanPham = "Twister Cam Đặc Biệt 500ml", DonViTinh = "Chai", SoLuong = 3, DonGia = 15000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP017", TenSanPham = "Twister Cam Hộp 250ml", DonViTinh = "Hộp", SoLuong = 10, DonGia = 8000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP007", TenSanPham = "Twister Dâu 1L", DonViTinh = "Chai", SoLuong = 13, DonGia = 26000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP001", TenSanPham = "Twister Cam 330ml", DonViTinh = "Chai", SoLuong = 4, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 13, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 5, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX014", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 9, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP024", TenSanPham = "Twister Cam Sữa Hộp 250ml", DonViTinh = "Hộp", SoLuong = 13, DonGia = 9000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP003", TenSanPham = "Twister Dâu 330ml", DonViTinh = "Chai", SoLuong = 15, DonGia = 10000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP004", TenSanPham = "Twister Xoài 330ml", DonViTinh = "Chai", SoLuong = 11, DonGia = 12000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP019", TenSanPham = "Twister Nho Hộp 250ml", DonViTinh = "Hộp", SoLuong = 6, DonGia = 8500 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP023", TenSanPham = "Twister Chanh Muối 500ml", DonViTinh = "Chai", SoLuong = 5, DonGia = 14000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP010", TenSanPham = "Twister Lựu 330ml", DonViTinh = "Chai", SoLuong = 6, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP008", TenSanPham = "Twister Tropical Mix 330ml", DonViTinh = "Chai", SoLuong = 10, DonGia = 11000 },
    new ChiTietPhieuXuat { MaPhieu = "PX015", MaSanPham = "SP025", TenSanPham = "Twister Mix Vị Nhiệt Đới 1L", DonViTinh = "Chai", SoLuong = 3, DonGia = 27000 },
    };


        private void dgvPhieuXuat_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieuXuat.CurrentRow != null)
            {
                if (dgvPhieuXuat.CurrentRow != null)
                {
                    string maPhieu = dgvPhieuXuat.CurrentRow.Cells["MaPhieu"].Value.ToString();

                    var chiTiet = danhSachChiTiet
                        .Where(ct => ct.MaPhieu == maPhieu)
                        .Select(ct => new
                        {
                            ct.MaPhieu,
                            ct.MaSanPham,
                            ct.TenSanPham,
                            ct.DonViTinh,
                            ct.SoLuong,
                            ct.DonGia,
                            ThanhTien = ct.SoLuong * ct.DonGia
                        })
                        .ToList();

                    dgvChiTiet.DataSource = null;
                    dgvChiTiet.DataSource = chiTiet;
                }
                dgvChiTiet.Columns["TenSanPham"].FillWeight = 190;

                
            }

        }

        public void CapNhatDanhSach()
        {
            dgvPhieuXuat.DataSource = null;
            dgvPhieuXuat.DataSource = danhSachPhieuXuat;

            dgvPhieuXuat.Columns["NgayChungTu"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvPhieuXuat.Columns["NgayHachToan"].DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvPhieuXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvPhieuXuat.DataSource = null;
            dgvPhieuXuat.DataSource = danhSachPhieuXuat.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FDanhSachPhieuXuat_Activated(object sender, EventArgs e)
        {
            CapNhatDanhSach();
        }

        private void FDanhSachPhieuXuat_Load(object sender, EventArgs e)
        {
           
            dgvPhieuXuat.DataSource = null;
            dgvPhieuXuat.DataSource = danhSachPhieuXuat;
            dgvPhieuXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuXuat.SelectionChanged += dgvPhieuXuat_SelectionChanged;
            
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvPhieuXuat.DefaultCellStyle.ForeColor = Color.Tan;
            dgvChiTiet.DefaultCellStyle.ForeColor = Color.DarkSeaGreen;
          
            dgvPhieuXuat.Columns["MaPhieu"].FillWeight = 60;
            dgvPhieuXuat.Columns["KhachHang"].FillWeight = 130;
            dgvPhieuXuat.Columns["NhanVien"].FillWeight = 130;
            dgvPhieuXuat.SelectionChanged += dgvPhieuXuat_SelectionChanged;
            CapNhatDanhSach();

        }
       

        private void button3_Click(object sender, EventArgs e)
        {
            
        
        }

        private void btnXoaPhieuXuat_Click(object sender, EventArgs e)
        {
            if (dgvPhieuXuat.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPhieu = dgvPhieuXuat.CurrentRow.Cells["MaPhieu"].Value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(maPhieu))
            {
                MessageBox.Show("Mã phiếu không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa phiếu '{maPhieu}' không?",
                                         "Xác nhận xóa",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    
                    int removedPhieuXuat = danhSachPhieuXuat.RemoveAll(p => p.MaPhieu == maPhieu);
                    int removedChiTiet = danhSachChiTiet.RemoveAll(ct => ct.MaPhieu == maPhieu);

                    if (removedPhieuXuat > 0)
                    {
                        
                        CapNhatDanhSach();
                        MessageBox.Show("Đã xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Không tìm thấy phiếu '{maPhieu}'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa phiếu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FHome home = new FHome();
            home.Show();
        }
    }
}
