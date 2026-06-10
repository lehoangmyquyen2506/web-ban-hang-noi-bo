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
    public partial class FNguoiDung_CT : Form
    {
        public FNguoiDung_CT()
        {
            InitializeComponent();
        }

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();


        string manv = "", sdt = "", hoten = "", email = "", mapb = "", mavt = "";

        public FNguoiDung_CT(string manv, string sdt, string hoten, string email, string mapb, string mavt)
        {
            InitializeComponent();
            this.manv = manv;
            this.sdt = sdt;
            this.hoten = hoten;
            this.email = email;

            this.mapb = mapb;
            this.mavt = mavt;

        
           
        }


        private void FNguoiDung_CT_Load(object sender, EventArgs e)
        {
            loadtenVT();
            loadtenPB();
            themcbMaPB();
            themcbMaVT();
            //this.cbxMaPhongBan.SelectedIndexChanged -= new System.EventHandler(this.cbxMaPhongBan_SelectedIndexChanged);
            //    masanpham, string tensanpham, string loaisanpham, string makho string donvitinh, string soluongton, string dongia)
            //{           
            txtMaNV.Text = manv;
            txtSDT.Text = sdt;
            txtHoTenNV.Text = hoten;
            txtEmail.Text = email;
            cbxMaPhongBan.Text = mapb;
            cbxMaVaiTro.Text = mavt;        
            this.cbxMaVaiTro.SelectedIndexChanged += new System.EventHandler(this.cbxMaVaiTro_SelectedIndexChanged);

        }

        private void themcbMaPB()
        {
            string str = @"select MaPhongBan from PhongBan";
            SqlCommand cmd = new SqlCommand(str, data.getconnect());
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                cbxMaPhongBan.Items.Add(dr[0].ToString());
                i++;
            }
        }
        private void loadtenPB()
        {
            SqlCommand cmd = new SqlCommand("select * from PhongBan where MaPhongBan ='" + cbxMaPhongBan.Text + "'", data.getconnect());
            data.getconnect();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTenPhongBan.Text = dr["TenPhongBan"].ToString();

            }
        }

        private void themcbMaVT()
        {
            string str = @"select MaVaiTro from VaiTro";
            SqlCommand cmd = new SqlCommand(str, data.getconnect());
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                cbxMaVaiTro.Items.Add(dr[0].ToString());
                i++;
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtHoTenNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void loadtenVT()
        {
            SqlCommand cmd = new SqlCommand("select * from VaiTro where MaVaiTro ='" + cbxMaVaiTro.Text + "'", data.getconnect());
            data.getconnect();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTenVaiTro.Text = dr["TenVaiTro"].ToString();

            }
        }
        private void btnXN_Click(object sender, EventArgs e)
        {
            try
            {
                string manv = txtMaNV.Text;
                string sdt = txtSDT.Text; // SĐT là chuỗi (VARCHAR/NVARCHAR)
                string hotennv = txtHoTenNV.Text;
                string email = txtEmail.Text;
                string mapb = cbxMaPhongBan.Text;
                string mavt = cbxMaVaiTro.Text;

                // DÙNG CÚ PHÁP ĐỊNH DANH CỘT ĐỂ TRÁNH SAI THỨ TỰ (AN TOÀN HƠN)
                // VÀ ĐẢM BẢO TẤT CẢ CHUỖI ĐỀU CÓ N'...'

                string sql = @"INSERT INTO NhanVien (MaNhanVien, TenNhanVien, SoDienThoai, Email, MaPhongBan, MaVaiTro)
                       VALUES (N'" + manv + "', N'" + hotennv + "', N'" + sdt + "', N'" + email + "', N'" + mapb + "', N'" + mavt + "')";

                data.ExcuteNonQuery(sql);
                MessageBox.Show("Thêm nhân viên thành công");
            }
            catch (Exception ex)
            {
                // Chú ý: Dùng MessageBox.Show(ex.Message) sẽ dễ đọc lỗi hơn
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void cbxMaPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadtenPB();
        }

        private void cbxMaVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadtenVT();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string manv = txtMaNV.Text;
                string sdt = txtSDT.Text;
                string hoten = txtHoTenNV.Text;
                string email = txtEmail.Text;
                string mapb = cbxMaPhongBan.Text;
                string mavt = cbxMaVaiTro.Text;

                // === FIX THỨ TỰ CỘT VÀ SỬ DỤNG CÚ PHÁP UPDATE CHUẨN ===
                // Đảm bảo MaNhanVien không bị UPDATE (vì nó là khóa chính)

                string sql = @"UPDATE NhanVien SET 
                        TenNhanVien = N'" + hoten + @"', 
                        SoDienThoai = N'" + sdt + @"', 
                        Email = N'" + email + @"', 
                        MaPhongBan = N'" + mapb + @"', 
                        MaVaiTro = N'" + mavt + @"' 
                    WHERE MaNhanVien = N'" + manv + @"'";

                data.ExcuteNonQuery(sql);
                MessageBox.Show("Sửa nhân viên " + manv + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
