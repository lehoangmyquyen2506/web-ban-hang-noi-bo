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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FTaiKhoan_CT : Form
    {
        public FTaiKhoan_CT()
        {
            InitializeComponent();
        }

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();



        string mataikhoan = "", matkhau = "", manhanvien = "", quyen = "", tennhanvien = "" ;

        public FTaiKhoan_CT(string mataikhoan, string matkhau, string manhanvien, string tennhanvien, string quyen)
        {
            InitializeComponent();
            this.mataikhoan = mataikhoan;
            this.matkhau = matkhau;
            this.manhanvien = manhanvien;
            this.tennhanvien = tennhanvien;
            this.quyen = quyen;
        
        }

        private void themcbMANV()
        {
            string str = @"select MaNhanVien, TenNhanVien from nhanvien";
            SqlCommand cmd = new SqlCommand(str, data.getconnect());
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                cmbNV.Items.Add(dr[0].ToString());
                i++;
            }
        }

        private void loadtennv()
        {
            SqlCommand cmd = new SqlCommand("select * from nhanvien where MaNhanVien ='" + cmbNV.Text + "'", data.getconnect());
            data.getconnect();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTENNV.Text = dr["TenNhanVien"].ToString();

            }
        }

        private void btnSuaTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                string manv = cmbNV.Text;
                string matk = txtMATK.Text;
                string mk = txtMK.Text;
                string quyen = cmbQuyen.Text;
                data.ExcuteNonQuery("update TaiKhoan set MaTaiKhoan =N'" + matk + "',MatKhau=N'" + mk + "',MaNhanVien=N'" + manv + "',Quyen=N'" + quyen + "'  where MaTaiKhoan = N'" + matk + "'");
                MessageBox.Show("Sửa tài khoản " + matk + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            themcbMANV();
        }



        //  string mataikhoan = "", matkhau = "", manhanvien = "", quyen = "", tennhanvien = "";
        private void FTaiKhoan_CT_Load(object sender, EventArgs e)
        {
          
            txtMATK.Text = mataikhoan;
            txtMK.Text = matkhau;
            cmbNV.Text = manhanvien;
            txtTENNV.Text = tennhanvien;
            cmbQuyen.Text = quyen;
            
            themcbMANV();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string manv = cmbNV.Text;
                string matk= txtMATK.Text;
                string mk = txtMK.Text;
                string quyen = cmbQuyen.Text;
                
                data.ExcuteNonQuery("insert into TaiKhoan values(N'" + matk + "','" + mk + "',N'" + manv + "',N'" + quyen + "')");
                MessageBox.Show("Thêm tài khoản thành công");
                ///loadNHACUNGCAP
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadtennv();
        }

        private void txtTENNV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
