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
    public partial class FHome : Form
    {
        public FHome()
        {
            InitializeComponent();
        }
        private string role;

        public FHome(string userRole)
        {
            InitializeComponent();
            role = userRole;
        }

        string tendangnhap = "", tennhanvien = "", matkhau = "", quyen = "";

        public FHome(string tendangnhap, string matkhau, string tennhanvien, string quyen)
        {
            InitializeComponent();
            this.tendangnhap = tendangnhap;
            this.tennhanvien = tennhanvien;
            this.matkhau = matkhau;
            this.quyen = quyen;
        }



        private void button8_Click(object sender, EventArgs e)
        {
            FKhachHang nhacungcap = new FKhachHang();
            nhacungcap.ShowDialog();   
        }

       
        private void FHome_Load(object sender, EventArgs e)
        {
             timerclock.Start();

            

            lblTenNguoiDung.Text = tennhanvien;
            lblVaiTro.Text = quyen;


            if (quyen == "Admin" || quyen == "admin")
            {
                btnAdmin.Visible = true;
                btnNhanVien.Visible = true;
                btnKhoHang.Visible = true;
                btnThongKe.Visible = true;
                btnSanPham.Visible = true;
                btnTaiKhoan.Visible = true;
                string path = Application.StartupPath + @"\..\..\Resources\PictureADMIN.png";
                ptbAdmin.SizeMode = PictureBoxSizeMode.StretchImage;
                ptbAdmin.Image = Image.FromFile(path);

            }
            if (quyen != "Admin" && quyen != "admin")
            {
                // Ẩn nút Tài khoản (Giả sử tên nút Tài khoản là btnTroGiup, dựa trên sự kiện click của bạn)
                btnTaiKhoan.Visible = false;

                // Bạn cũng có thể muốn ẩn các nút quản trị khác không dành cho Nhân viên
                // Ví dụ: btnAdmin, btnNhanVien (nếu Nhân viên thường không quản lý danh sách NV)
            }
        }


        

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FAdmin admin = new FAdmin();
            this.Hide();
            admin.ShowDialog();
            this.Show();
          

        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            FNhanVien nhanvien = new FNhanVien();
            this.Hide();
            nhanvien.ShowDialog();
            this.Show();

        
        }

        private void btnKhoHang_Click(object sender, EventArgs e)
        {
            FKhoHang khoHang = new FKhoHang();
            khoHang.ShowDialog();
         
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FThongKe thongKe = new FThongKe();
            thongKe.ShowDialog();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
           FSanPham sanpham = new FSanPham();
            sanpham.ShowDialog();
         
        }

        private void btnTroGiup_Click(object sender, EventArgs e)
        {
      FTaiKhoan taikhoan = new FTaiKhoan();
            taikhoan.ShowDialog();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name != "FLogin") 
                {
                    frm.Hide();
                }
            }
            FLogin loginForm = new FLogin();
            loginForm.Show();
            this.Close();
        }

        private void btnNgonNgu_Click(object sender, EventArgs e)
        {
            FNgonNgu ngonNgu = new FNgonNgu();
            ngonNgu.ShowDialog();
            
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            FMatKhau quenmk = new FMatKhau();
            quenmk.ShowDialog();
          
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timerclock_Tick(object sender, EventArgs e)
        {
            lblThoiGian.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            FDanhSachChungTuBanHang danhsachchungtubanhang = new FDanhSachChungTuBanHang();
            danhsachchungtubanhang.ShowDialog();
        }



    }
}
