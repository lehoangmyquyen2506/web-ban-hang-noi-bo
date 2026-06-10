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
    public partial class FAdmin : Form
    {
        public FAdmin()
        {
            InitializeComponent();
        }

      

        private void btnNguoiDung_Click(object sender, EventArgs e)
        {
           FNguoiDung nguoidung = new FNguoiDung();       
            nguoidung.ShowDialog();
       
        }

        
        private void btnSanPham_Click(object sender, EventArgs e)
        {
            FSanPham sanpham = new FSanPham();
            sanpham.ShowDialog();
            
           
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FTaiKhoan khohang = new FTaiKhoan();
            khohang.ShowDialog();
        }

        private void btnKhoHang_Click(object sender, EventArgs e)
        {
            FKhoHang khohang = new FKhoHang();
            khohang.ShowDialog();

        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            FKhachHang khachhang = new FKhachHang();
            khachhang.ShowDialog(); 
        }

        private void FAdmin_Load(object sender, EventArgs e)
        {

        }
    }
}
