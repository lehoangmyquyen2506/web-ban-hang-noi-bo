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
    public partial class FKhachHang : Form
    {
        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();


        private string maKhachHangSua = null;

        public FKhachHang()
        {
            InitializeComponent();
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
      

        private void btnSuaThongTinKH_Click(object sender, EventArgs e)
        {

            string makhachhang = txtMaKhachHang.Text;
            string tenkhachhang = txtTenKhachHang.Text;
            string masothue = txtMaSoThue.Text;
            string sodienthoai = txtSoDienThoai.Text;
            string diachi = txtDiaChi.Text;
            string email = txtEmail.Text;
            FKhachHang_CT h = new FKhachHang_CT(makhachhang, tenkhachhang, masothue,sodienthoai, diachi, email);

            h.ShowDialog();

        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
           FKhachHang_CT khachhangct = new FKhachHang_CT(); 
            this.Hide();
            khachhangct.ShowDialog();
            this.Show();
        }

        private void loadKhachHang()
        {
            string str = "select MaKhachHang as [Mã khách hàng], TenKhachHang AS [Tên khách hàng], MaSoThue as [Mã số thuế], SoDienThoai as [Số điện thoại], DiaChi AS [Địa chỉ], Email as [Email]\r\nfrom KhachHang;";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvKhachHang.DataSource = dt;
        }

        private void FKhachHang_Load(object sender, EventArgs e)
        {
            loadKhachHang();
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            loadKhachHang();
        }

        private void btnXoaKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                string makhachhang = txtMaKhachHang.Text;
                string tenkhachhang = txtTenKhachHang.Text;
                string masothue = txtMaSoThue.Text;
                string sodienthoai = txtSoDienThoai.Text;
                string diachi = txtDiaChi.Text;
                string email = txtEmail.Text;

                data.ExcuteNonQuery("delete from KhachHang where MaKhachHang='" + makhachhang + "'");
                MessageBox.Show("Xoá kho hàng " + tenkhachhang + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadKhachHang();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }



        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                txtMaKhachHang.Text = dgvKhachHang.CurrentRow.Cells[0].Value.ToString();
                txtTenKhachHang.Text = dgvKhachHang.CurrentRow.Cells[1].Value.ToString();
                txtMaSoThue.Text = dgvKhachHang.CurrentRow.Cells[2].Value.ToString();
                txtSoDienThoai.Text = dgvKhachHang.CurrentRow.Cells[3].Value.ToString();              
                txtDiaChi.Text = dgvKhachHang.CurrentRow.Cells[4].Value.ToString();
                txtEmail.Text = dgvKhachHang.CurrentRow.Cells[5].Value.ToString();
                //dgvSANPHAM.Columns[0].Width = 100;


            }
            catch { }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (rb1.Checked == true & rb2.Checked == false)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaKhachHang as [Mã Khách Hàng], TenKhachHang as [Tên Khách Hàng], DiaChi as [Địa chỉ] from KhachHang"));
                dv.RowFilter = string.Format("[Mã Khách Hàng] like  '%{0}%'", txtTim.Text);
                dgvKhachHang.DataSource = dv;
            }
            else if (rb1.Checked == false & rb2.Checked == true)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaKhachHang as [Mã Khách Hàng], TenKhachHang as [Tên Khách Hàng], DiaChi as [Địa chỉ] from KhachHang"));
                dv.RowFilter = string.Format("[Tên Khách Hàng] like  '%{0}%'", txtTim.Text);
                dgvKhachHang.DataSource = dv;
            }
        }
    }
}

