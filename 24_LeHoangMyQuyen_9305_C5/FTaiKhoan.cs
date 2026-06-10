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
    public partial class FTaiKhoan : Form
    {
        public FTaiKhoan()
        {
            InitializeComponent();
        }

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        private void loadTaiKhoan()
        {
            string str = "select MaTaiKhoan as [Mã tài khoản], MatKhau [Mật khẩu], nv.MaNhanVien [Mã nhân viên], nv.TenNhanVien as [Tên nhân viên], Quyen [Quyền]\r\nfrom TaiKhoan tk left join NhanVien nv on tk.MaNhanVien = nv.MaNhanVien";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvTK.DataSource = dt;
        }

        private void btnThemTaiKhoan_Click(object sender, EventArgs e)
        {
            FTaiKhoan_CT taikhoanct = new FTaiKhoan_CT();
            this.Hide();
            taikhoanct.ShowDialog();
            this.Show();
        }

        private void FTaiKhoan_Load(object sender, EventArgs e)
        {
            loadTaiKhoan();
            dgvTK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            loadTaiKhoan();
        }


        private void dgvTK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoaTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                string mataikhoan = txtMaTaiKhoan.Text;
                string matkhau = txtMatKhau.Text;
                string manhanvien = txtMaNhanVien.Text;
                string quyen = txtQuyen.Text;
               
                data.ExcuteNonQuery("delete from TaiKhoan where MaTaiKhoan='" + mataikhoan + "'");
                MessageBox.Show("Xoá sản phẩm " + mataikhoan + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadTaiKhoan();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvTK_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                txtMaTaiKhoan.Text = dgvTK.CurrentRow.Cells[0].Value.ToString();
                txtMatKhau.Text = dgvTK.CurrentRow.Cells[1].Value.ToString();
                txtMaNhanVien.Text = dgvTK.CurrentRow.Cells[2].Value.ToString();
                txtTenNhanVien.Text = dgvTK.CurrentRow.Cells[3].Value.ToString();
                txtQuyen.Text = dgvTK.CurrentRow.Cells[4].Value.ToString();
            }
            catch { }
        }

        private void btnSuaThongTinTaiKhoan_Click(object sender, EventArgs e)
        {
            string mataikhoan = txtMaTaiKhoan.Text;
            string matkhau = txtMatKhau.Text;
            string manhanvien = txtMaNhanVien.Text;
            string tennhanvien = txtTenNhanVien.Text;
            string quyen = txtQuyen.Text;
            FTaiKhoan_CT h = new FTaiKhoan_CT(mataikhoan, matkhau, manhanvien, tennhanvien, quyen);

            h.ShowDialog();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (rb1.Checked == true & rb2.Checked == false & rb3.Checked == false)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaTaiKhoan as [Mã tài khoản], MatKhau [Mật khẩu], nv.MaNhanVien [Mã nhân viên], nv.TenNhanVien as [Tên nhân viên], Quyen [Quyền]\r\nfrom TaiKhoan tk left join NhanVien nv on tk.MaNhanVien = nv.MaNhanVien"));
                dv.RowFilter = string.Format("[Mã nhân viên] like  '%{0}%'", txtTim.Text);
                dgvTK.DataSource = dv;
            }
            else if (rb1.Checked == false & rb2.Checked == true & rb3.Checked == false)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaTaiKhoan as [Mã tài khoản], MatKhau [Mật khẩu], nv.MaNhanVien [Mã nhân viên], nv.TenNhanVien as [Tên nhân viên], Quyen [Quyền]\r\nfrom TaiKhoan tk left join NhanVien nv on tk.MaNhanVien = nv.MaNhanVien"));
                dv.RowFilter = string.Format("[Tên nhân viên] like  '%{0}%'", txtTim.Text);
                dgvTK.DataSource = dv;
            }
            else if (rb1.Checked == false & rb2.Checked == false & rb3.Checked == true)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaTaiKhoan as [Mã tài khoản], MatKhau [Mật khẩu], nv.MaNhanVien [Mã nhân viên], nv.TenNhanVien as [Tên nhân viên], Quyen [Quyền]\r\nfrom TaiKhoan tk left join NhanVien nv on tk.MaNhanVien = nv.MaNhanVien"));
                dv.RowFilter = string.Format("[Mã tài khoản] like  '%{0}%'", txtTim.Text);
                dgvTK.DataSource = dv;
            }
        }
    }
}
