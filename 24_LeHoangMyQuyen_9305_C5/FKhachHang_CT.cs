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
    public partial class FKhachHang_CT : Form
    {

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        public FKhachHang_CT()
        {
            InitializeComponent();
        }

        string makhachhang = "", tenkhachhang = "", masothue = "", sodienthoai = "", diachi = "", email = "";

        public FKhachHang_CT(string makhachhang, string tenkhachhang, string masothue, string sodienthoai, string diachi, string email)
        {
            InitializeComponent();
            this.makhachhang = makhachhang;
            this.tenkhachhang = tenkhachhang;
            this.diachi = diachi;
            this.email = email;
            this.masothue = masothue;
            this.sodienthoai= sodienthoai;
        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                string makh = txtMaKhachHang.Text;
                string tenkh = txtTenKhachHang.Text;
                string mst = txtMaSoThue.Text;
                string sdt = txtSoDienThoai.Text;
                //string tenkho = txtTenKho.Text;
                string diachi = txtDiaChi.Text;
                string email = txtEmail.Text;
                // string dongia = txtDonGia.Text;

                data.ExcuteNonQuery("insert into KhachHang values(N'" + makh + "',N'" + tenkh + "','" + mst + "','" + sdt + "',N'" + diachi + "', '" + email + "')");
                MessageBox.Show("Thêm khách hàng thành công");
                ///loadNHACUNGCAP

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FKhachHang_CT_Load(object sender, EventArgs e)
        {
            txtMaKhachHang.Text = makhachhang;
            txtTenKhachHang.Text = tenkhachhang;
            txtMaSoThue.Text = masothue;
            txtSoDienThoai.Text = sodienthoai;
            txtDiaChi.Text = diachi;
            txtEmail.Text = email;
      
           

        }

        private void bthSuaKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                string makhachhang = txtMaKhachHang.Text;
                string tenkhachhang = txtTenKhachHang.Text;
                string masothue = txtMaSoThue.Text;
                string sodienthoai = txtSoDienThoai.Text;
                string diachi = txtDiaChi.Text;
                string email = txtEmail.Text;
                data.ExcuteNonQuery("update KhachHang set MaKhachHang =N'" + makhachhang + "',TenKhachHang=N'" + tenkhachhang + "',MaSoThue=N'" + masothue + "', SoDienThoai =N'" + sodienthoai + "'  ,DiaChi = N'" + diachi + "',Email = N'" + email + "' where MaKhachHang = N'" + makhachhang + "'");
                MessageBox.Show("Sửa nhà cung cấp " + makhachhang + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
