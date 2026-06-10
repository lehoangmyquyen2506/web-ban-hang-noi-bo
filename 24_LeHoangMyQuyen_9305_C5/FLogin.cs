using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FLogin : Form
    {
        public FLogin()
        {
            InitializeComponent();           
        }

        DangNhap con = new DangNhap();


        private void FLogin_Load(object sender, EventArgs e)
        {

        }

        private void linkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
        }

        private void btnGioiThieu_Click(object sender, EventArgs e)
        {
           
         

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = con.GetData("select tk.*, nv.TenNhanVien from TaiKhoan tk join NhanVien nv on tk.MaNhanVien = nv.MaNhanVien where tk.MaTaiKhoan ='" + txtTenDangNhap.Text + "' and tk.MatKhau = '" + txtMatKhau.Text + "' ");
            if (dt.Rows.Count > 0)
            {
                //BTableManager b = new BTableManager(dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString(),dt.Rows[0][2].ToString(),dt.Rows[0][3].ToString());
                //this.Hide();
                //b.ShowDialog();
                //this.Show(); ;
                FHome h = new FHome(dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString(), dt.Rows[0][4].ToString(), dt.Rows[0][3].ToString());
                this.Hide();
                h.ShowDialog();
                this.Show(); 
            }
            else
            {
                MessageBox.Show("Bạn đã nhập sai tên tài khoản hoặc mật khẩu");
            }

            //FHome home = new FHome();
            //this.Hide();
            //home.ShowDialog();
            //this.Show();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMatKhau.Checked)
            {
                // HIỆN: Phải tắt UseSystemPasswordChar đi trước
                txtMatKhau.UseSystemPasswordChar = false;
                txtMatKhau.PasswordChar = '\0';
            }
            else
            {
                // ẨN: Bật lại UseSystemPasswordChar (nó sẽ tự hiện dấu chấm tròn đẹp như hình)
                txtMatKhau.UseSystemPasswordChar = true;

                // (Dòng này có thể không cần nếu đã bật UseSystemPasswordChar, nhưng cứ để cho chắc)
                // txtMatKhau.PasswordChar = '*'; 
            }
        }
    }
    
}
