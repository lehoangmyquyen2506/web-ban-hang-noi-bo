using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _24_LeHoangMyQuyen_9305_C5.FNguoiDung; 
using static _24_LeHoangMyQuyen_9305_C5.FDanhSachChungTuBanHang;


namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FBaoCao : Form
    {
       
        public FBaoCao()
        {
            InitializeComponent();
        }

       
       
        private void txtMaNhanVien_Leave(object sender, EventArgs e)
        {
            

        }

        private void txtMaChungTu_Leave(object sender, EventArgs e)
        {
            

           
        }

        

        private void btnThem_Click(object sender, EventArgs e)
        {
             
        }



        private void txtMaBaoCao_Enter(object sender, EventArgs e)
        {
            
        }

        private void MaBaoCao_TextChanged(object sender, EventArgs e)
        {

        }



        private void FBaoCao_Load(object sender, EventArgs e)
        {
           
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
           
            
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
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
    }
}

