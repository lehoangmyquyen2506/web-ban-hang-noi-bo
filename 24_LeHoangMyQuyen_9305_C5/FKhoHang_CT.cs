using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FKhoHang_CT : Form
    {
        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        public FKhoHang_CT()
        {
            InitializeComponent();
        }

        string makho = "", tenkho = "", diachi = "";

        // tự tạo thêm số field là số cột em muốn truyền qua
        public FKhoHang_CT(string makho, string tenkho, string diachi)
        {
            InitializeComponent();
            this.makho  = makho;
            this.tenkho = tenkho;
            this.diachi = diachi;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string makho = txtMaKho.Text;
                string tenkho = txtTenKho.Text;
                string diachi = txtDiaChi.Text;
                data.ExcuteNonQuery("update Kho set MaKho =N'" + makho + "',TenKho=N'" + tenkho + "', DiaChi = N'" + diachi + "' where MaKho = N'" + makho + "'");
                MessageBox.Show("Sửa nhà cung cấp " + makho + " thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      //  data.ExcuteNonQuery("update Kho set MaKho =N'" + makho + "',TenKho=N'" + tenkho + "', DiaChi = N'" + diachi + "' where MaKho = N'" + makho + "'");
                

        private void btnThemKhoHang_Click(object sender, EventArgs e)
        {
            
            try
            {
                string makho = txtMaKho.Text;
                string tenkho = txtTenKho.Text;
                string diachi = txtDiaChi.Text;
                
                data.ExcuteNonQuery("insert into Kho values(N'" + makho + "',N'" + tenkho + "',N'" + diachi + "')");
                MessageBox.Show("Thêm kho hàng thành công");
             
                //data.ExcuteNonQuery("delete from CTPHIEUXUAT where sopx ='" + sopx + "'");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FKhoHang_CT_Load(object sender, EventArgs e)
        {
            txtMaKho.Text = makho;
            txtTenKho.Text = tenkho;
            txtDiaChi.Text = diachi;
        }
    }
}
