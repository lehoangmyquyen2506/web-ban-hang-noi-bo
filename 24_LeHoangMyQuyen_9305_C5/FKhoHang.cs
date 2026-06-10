using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _24_LeHoangMyQuyen_9305_C5.FNguoiDung;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FKhoHang : Form
    {
        
        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        public FKhoHang()
        {
            InitializeComponent();
        }

        private void btnThemKhoHang_Click(object sender, EventArgs e)
        {
            FKhoHang_CT khohangct = new FKhoHang_CT();
            this.Hide();
            khohangct.ShowDialog();
            this.Show();
        }

        private void loadKhoHang()
        {
            string str = "select MaKho as [Mã Kho], TenKho as [Tên Kho], DiaChi as [Địa chỉ] from Kho;";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvKhoHang.DataSource = dt;
        }

        private void FKhoHang_Load(object sender, EventArgs e)
        {
            loadKhoHang();
            dgvKhoHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            loadKhoHang();
        }

        private void dgvKhoHang_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                txtmakho.Text = dgvKhoHang.CurrentRow.Cells[0].Value.ToString();
                txtTenKho.Text = dgvKhoHang.CurrentRow.Cells[1].Value.ToString();
                txtDiaChi.Text = dgvKhoHang.CurrentRow.Cells[2].Value.ToString();
                //dgvSANPHAM.Columns[0].Width = 100;
               

            }
            catch { }
        }

        private void btnXoaKhoHang_Click(object sender, EventArgs e)
        {
            try
            {
                string makhohang = txtmakho.Text;
                string tenkhohang = txtTenKho.Text;
                string diachikhohang = txtDiaChi.Text;

                data.ExcuteNonQuery("delete from KHO where MaKho='" + makhohang + "'");
                MessageBox.Show("Xoá kho hàng " + tenkhohang +" thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadKhoHang();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSuaThongTinKhoHang_Click(object sender, EventArgs e)
        {
            string makho = txtmakho.Text;
            string tenkho = txtTenKho.Text;
            string diachi = txtDiaChi.Text;
            FKhoHang_CT h = new FKhoHang_CT(makho,tenkho,diachi);
            
            h.ShowDialog();
           

        }

        private void btnThemKhoHang_Click_1(object sender, EventArgs e)
        {
            FKhoHang_CT h = new FKhoHang_CT();

            h.ShowDialog();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            if (rb1.Checked == true & rb2.Checked == false)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaKho as [Mã Kho], TenKho as [Tên Kho], DiaChi as [Địa chỉ] from Kho"));
                dv.RowFilter = string.Format("[Mã Kho] like  '%{0}%'", txtTim.Text);
                dgvKhoHang.DataSource = dv;
            }
            else if (rb1.Checked == false & rb2.Checked == true)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaKho as [Mã Kho], TenKho as [Tên Kho], DiaChi as [Địa chỉ] from Kho"));
                dv.RowFilter = string.Format("[Tên Kho] like  '%{0}%'", txtTim.Text);
                dgvKhoHang.DataSource = dv;
            }

        }
    }

}
