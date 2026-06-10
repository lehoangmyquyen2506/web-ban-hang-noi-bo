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
    public partial class FSanPham_CT : Form
    {

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();
        public FSanPham_CT()
        {
            InitializeComponent();
        }

        string masanpham = "", tensanpham = "", loaisanpham = "", makho = "",  donvitinh = "", soluongton = "", dongia = "";

        private void btnSuaThongTin_Click(object sender, EventArgs e)
        {
            try
            {
                string masp = txtMaSP.Text;
                string tensp = txtTenSP.Text;
                string loaisp = txtLoaiSP.Text;
                string makho = cbxMaKho.Text;
                //string tenkho = txtTenKho.Text;
                string dvt = txtDVT.Text;
                string soluongton = txtSoLuongTon.Text;
                string dongia = txtDonGia.Text;
                data.ExcuteNonQuery("update SanPham set MaSanPham =N'" + masp + "',TenSanPham =N'" + tensp + "',LoaiSanPham=N'" + loaisp + "', MaKho =N'" + makho + "'  ,DonViTinh = N'" + dvt + "',SoLuongTon = '" + soluongton + "',DonGia = '" + dongia + "' where MaSanPham = N'" + masanpham + "'");
                MessageBox.Show("Sửa sản phẩm " + masp + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public FSanPham_CT(string masanpham, string tensanpham, string loaisanpham, string makho, string donvitinh, string soluongton, string dongia)
        {
            InitializeComponent();
            this.masanpham = masanpham;
            this.tensanpham = tensanpham;
            this.loaisanpham = loaisanpham;
            this.makho = makho;
           
            this.donvitinh = donvitinh;
            this.soluongton = soluongton;
            this.dongia = dongia;
        }

       

        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                string masp = txtMaSP.Text;
                string tensp = txtTenSP.Text;
                string loaisp = txtLoaiSP.Text;
                string makho = cbxMaKho.Text;
                //string tenkho = txtTenKho.Text;
                string dvt = txtDVT.Text;
                string soluongton = txtSoLuongTon.Text;
                string dongia = txtDonGia.Text;

                data.ExcuteNonQuery("insert into SanPham values(N'" + masp + "',N'" + tensp + "',N'" + loaisp + "',N'" + makho + "',N'" + dvt + "', "+ soluongton +", "+ dongia +")");
                MessageBox.Show("Thêm sản phẩm thành công"); 
                ///loadNHACUNGCAP

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void themcbMANV()
        {
            string str = @"select MaKho from Kho";
            SqlCommand cmd = new SqlCommand(str, data.getconnect());
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                cbxMaKho.Items.Add(dr[0].ToString());
                i++;
            }
        }

        private void loadtenkho()
        {
            SqlCommand cmd = new SqlCommand("select * from Kho where MaKho ='" + cbxMaKho.Text + "'", data.getconnect());
            data.getconnect();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTenKho.Text = dr["TenKho"].ToString();

            }
        }

        private void FSanPham_CT_Load(object sender, EventArgs e)
        {
            this.cbxMaKho.SelectedIndexChanged -= new System.EventHandler(this.cbxMaKho_SelectedIndexChanged);
            //    masanpham, string tensanpham, string loaisanpham, string makho string donvitinh, string soluongton, string dongia)
            //{
            themcbMANV();
            txtMaSP.Text = masanpham;
            txtTenSP.Text = tensanpham;
            txtLoaiSP.Text = loaisanpham;
            cbxMaKho.Text = makho;
           
            txtDVT.Text = donvitinh; 
            txtSoLuongTon.Text = soluongton;
            txtDonGia.Text = dongia;
          
            loadtenkho();
            this.cbxMaKho.SelectedIndexChanged += new System.EventHandler(this.cbxMaKho_SelectedIndexChanged);
        }

        private void cbxMaKho_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadtenkho();
        }
    }
}
