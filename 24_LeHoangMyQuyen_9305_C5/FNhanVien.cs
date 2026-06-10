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
    public partial class FNhanVien : Form
    {
        public FNhanVien()
        {
            InitializeComponent();
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
                FKhachHang fKhachHang = new FKhachHang();
            fKhachHang.ShowDialog();
        
        }

        private void btnMuaHang_Click(object sender, EventArgs e)
        {
            FDanhSachChungTuBanHang danhsachchungtubanhang = new FDanhSachChungTuBanHang();
            danhsachchungtubanhang.ShowDialog();
          
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            FNguoiDung nguoidung   = new FNguoiDung();
            nguoidung.ShowDialog();
          
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            FKhoHang khohang = new FKhoHang();
            khohang.ShowDialog();
         
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FBaoCao baoCao = new FBaoCao();
            baoCao.ShowDialog();
        }
    }
}
