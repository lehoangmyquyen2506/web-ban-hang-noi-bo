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
    public partial class FSanPham : Form
    {

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        public FSanPham()
        {
            InitializeComponent();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

     

        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            FSanPham_CT sanphamct = new FSanPham_CT();
            this.Hide();
            sanphamct.ShowDialog();
            this.Show();

        }

        private void loadSanPham()
        {
            string str = "select MaSanPham  as [Mã sản phẩm], TenSanPham AS [ Tên sản phẩm], LoaiSanPham as [Loại sản phẩm], \r\nSP.MaKho as [Mã kho] , K.TenKho AS [ Tên Kho], DonViTinh as [Đơn vị tính], SoLuongTon as [Số lượng tồn], DonGia as [Đơn giá] \r\nfrom SanPham SP left join Kho K \r\nON SP.MaKho = K.MaKho";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSanPham.DataSource = dt;
        }


        private void FSanPham_Load(object sender, EventArgs e)
        {
            loadSanPham();
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btnXem_Click(object sender, EventArgs e)
        {
            loadSanPham();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            try
            {
                string masanpham = txtMaSanPham.Text;
                string tensanpham = txtTenSanPham.Text;
                string loaisanpham = txtLoaiSanPham.Text;
                string makho = txtMaKho.Text;
                string donvitinh = txtDonViTinh.Text;
                string soluongton = txtSoLuongTon.Text;
                string dongia = txtDonGia.Text;
                data.ExcuteNonQuery("delete from SanPham where MaSanPham='" + masanpham + "'");
                MessageBox.Show("Xoá sản phẩm " + tensanpham + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadSanPham();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {

            try
            {
                txtMaSanPham.Text = dgvSanPham.CurrentRow.Cells[0].Value.ToString();
                txtTenSanPham.Text = dgvSanPham.CurrentRow.Cells[1].Value.ToString();
                txtLoaiSanPham.Text = dgvSanPham.CurrentRow.Cells[2].Value.ToString();
                txtMaKho.Text = dgvSanPham.CurrentRow.Cells[3].Value.ToString();

                txtDonViTinh.Text = dgvSanPham.CurrentRow.Cells[5].Value.ToString(); 
                txtSoLuongTon.Text = dgvSanPham.CurrentRow.Cells[6].Value.ToString();
                txtDonGia.Text = dgvSanPham.CurrentRow.Cells[7].Value.ToString();     
            }
            catch { }
        }

        private void btnSuaSP_Click(object sender, EventArgs e)
        {

            string masanpham = txtMaSanPham.Text;
            string tensanpham = txtTenSanPham.Text;
            string loaisanpham = txtLoaiSanPham.Text;
            string makho = txtMaKho.Text;
           
            string donvitinh = txtDonViTinh.Text;
            string soluongton = txtSoLuongTon.Text;
            string dongia = txtDonGia.Text;
            FSanPham_CT h = new FSanPham_CT (masanpham, tensanpham, loaisanpham, makho, donvitinh,soluongton, dongia);

            h.ShowDialog();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (rb1.Checked == true & rb2.Checked == false & rb3.Checked == false)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaSanPham  as [Mã sản phẩm], TenSanPham AS [ Tên sản phẩm], LoaiSanPham as [Loại sản phẩm], \r\nSP.MaKho as [Mã kho] , K.TenKho AS [ Tên Kho], DonViTinh as [Đơn vị tính], SoLuongTon as [Số lượng tồn], DonGia as [Đơn giá] \r\nfrom SanPham SP left join Kho K \r\nON SP.MaKho = K.MaKho"));
                dv.RowFilter = string.Format("[Mã sản phẩm] like  '%{0}%'", txtTim.Text);
                dgvSanPham.DataSource = dv;
            }
            else if (rb1.Checked == false & rb2.Checked == true & rb3.Checked == false)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaSanPham  as [Mã sản phẩm], TenSanPham as [Tên sản phẩm], LoaiSanPham as [Loại sản phẩm], \r\nSP.MaKho as [Mã kho] , K.TenKho AS [ Tên Kho], DonViTinh as [Đơn vị tính], SoLuongTon as [Số lượng tồn], DonGia as [Đơn giá] \r\nfrom SanPham SP left join Kho K \r\nON SP.MaKho = K.MaKho"));
                dv.RowFilter = string.Format("[Tên sản phẩm] like  '%{0}%'", txtTim.Text);
                dgvSanPham.DataSource = dv;
            }
            else if (rb1.Checked == false & rb2.Checked == false & rb3.Checked == true)
            {
                DataView dv = new DataView(data.ExcuteQuery("select MaSanPham  as [Mã sản phẩm], TenSanPham AS [ Tên sản phẩm], LoaiSanPham as [Loại sản phẩm], \r\nSP.MaKho as [Mã kho] , K.TenKho AS [ Tên Kho], DonViTinh as [Đơn vị tính], SoLuongTon as [Số lượng tồn], DonGia as [Đơn giá] \r\nfrom SanPham SP left join Kho K \r\nON SP.MaKho = K.MaKho"));
                dv.RowFilter = string.Format("[Mã kho] like  '%{0}%'", txtTim.Text);
                dgvSanPham.DataSource = dv;
            }
        }
    }
}
