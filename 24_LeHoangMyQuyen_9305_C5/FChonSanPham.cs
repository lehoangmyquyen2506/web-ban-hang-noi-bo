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
    public partial class FChonSanPham : Form
    {
        private int editingRowIndex = -1;
        private DataTable dtDaChon = new DataTable();
        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();

        string masanphamduocchon = "", soluong = "";

        public FChonSanPham()
        {
            InitializeDataTableDaChon();
            InitializeComponent();

          
        }
        public FChonSanPham(DataTable dtCu)
        {
            InitializeComponent();

            // Quan trọng: Lấy DataTable cũ và gán vào biến của form này
            // Chúng ta dùng .Copy() để nó tạo 1 bản sao, không ảnh hưởng form kia
            if (dtCu != null)
            {
                this.dtDaChon = dtCu.Copy();
            }
            else
            {
                // Phòng trường hợp dtCu bị null
                InitializeDataTableDaChon();
            }
        }
        private void InitializeDataTableDaChon()
        {
            dtDaChon.Columns.Add("MaSP", typeof(string));
            dtDaChon.Columns.Add("TenSP", typeof(string)); // Thêm cột này
            dtDaChon.Columns.Add("DonViTinh", typeof(string));
            dtDaChon.Columns.Add("SoLuong", typeof(int));
            dtDaChon.Columns.Add("DonGia", typeof(decimal));
            dtDaChon.Columns.Add("ThanhTien", typeof(decimal));
        }
        private void loadSanPham()
        {
            string str = "select MaSanPham  as [Mã sản phẩm], TenSanPham AS [ Tên sản phẩm], LoaiSanPham as [Loại sản phẩm], \r\nSP.MaKho as [Mã kho] , K.TenKho AS [ Tên Kho], DonViTinh as [Đơn vị tính], SoLuongTon as [Số lượng tồn], DonGia as [Đơn giá] \r\nfrom SanPham SP left join Kho K \r\nON SP.MaKho = K.MaKho";
            SqlDataAdapter da = new SqlDataAdapter(str, data.getconnect());
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSanPham.DataSource = dt;
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                txtMaSanPhamDuocChon.Text = dgvSanPham.CurrentRow.Cells[0].Value.ToString();
                txtTenSanPhamDuocChon.Text = dgvSanPham.CurrentRow.Cells[1].Value.ToString();
                txtDonViTinh.Text = dgvSanPham.CurrentRow.Cells[5].Value.ToString();
                txtDonGia.Text = dgvSanPham.CurrentRow.Cells[7].Value.ToString();
                txtSoLuong.Clear(); // Xóa số lượng cũ

                // === THÊM 2 DÒNG NÀY ===
                // 1. Đặt lại trạng thái: -1 = "Thêm mới"
                this.editingRowIndex = -1;

                // 2. Bật lại ô Mã SP (vì khi Sửa chúng ta sẽ tắt nó đi)
                txtMaSanPhamDuocChon.Enabled = true;
                txtTenSanPhamDuocChon.Enabled = true;
            }
            catch { }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSanPhamDuocChon.Text) ||
           string.IsNullOrWhiteSpace(txtTenSanPhamDuocChon.Text) ||
           string.IsNullOrWhiteSpace(txtDonGia.Text) ||
           string.IsNullOrWhiteSpace(txtDonViTinh.Text) ||
           string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Lấy tất cả giá trị mới từ TextBoxes
                string maSP = txtMaSanPhamDuocChon.Text;
                string tenSP = txtTenSanPhamDuocChon.Text;
                string donViTinh = txtDonViTinh.Text;
                int soLuongMoi = Convert.ToInt32(txtSoLuong.Text);
                decimal donGia = Convert.ToDecimal(txtDonGia.Text);
                decimal thanhTienMoi = soLuongMoi * donGia;

                // 3. Kiểm tra xem là THÊM MỚI hay CẬP NHẬT
                if (this.editingRowIndex == -1)
                {
                    // === CHẾ ĐỘ THÊM MỚI ===

                    // --- SỬA LOGIC Ở ĐÂY ---
                    // Kiểm tra xem MaSP này đã có trong dtDaChon chưa
                    DataRow existingRow = dtDaChon.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaSP") == maSP);

                    if (existingRow != null)
                    {
                        // ĐÃ TỒN TẠI: Cộng dồn số lượng
                        int soLuongCu = Convert.ToInt32(existingRow["SoLuong"]);
                        int soLuongTong = soLuongCu + soLuongMoi;
                        decimal thanhTienTong = soLuongTong * donGia;

                        // Cập nhật lại dòng cũ
                        existingRow["SoLuong"] = soLuongTong;
                        existingRow["ThanhTien"] = thanhTienTong;
                    }
                    else
                    {
                        // CHƯA TỒN TẠI: Thêm dòng mới như bình thường
                        DataRow newRow = dtDaChon.NewRow();
                        newRow["MaSP"] = maSP;
                        newRow["TenSP"] = tenSP;
                        newRow["DonViTinh"] = donViTinh;
                        newRow["SoLuong"] = soLuongMoi;
                        newRow["DonGia"] = donGia;
                        newRow["ThanhTien"] = thanhTienMoi;
                        dtDaChon.Rows.Add(newRow);
                    }
                    // --- HẾT SỬA ---
                }
                else
                {
                    // === CHẾ ĐỘ CẬP NHẬT (Sửa dòng tại index) ===
                    DataRow rowToUpdate = dtDaChon.Rows[this.editingRowIndex];

                    // Cập nhật lại các giá trị đã sửa (chỉ sửa số lượng, không cộng dồn)
                    rowToUpdate["SoLuong"] = soLuongMoi;
                    rowToUpdate["ThanhTien"] = thanhTienMoi;
                    // (Bạn có thể cho phép sửa Đơn giá hoặc Đơn vị tính ở đây nếu muốn)
                    // rowToUpdate["DonGia"] = donGia;
                    // rowToUpdate["DonViTinh"] = donViTinh;
                }

                // 4. Xóa các ô textbox và Reset trạng thái (giống code cũ)
                txtMaSanPhamDuocChon.Clear();
                txtTenSanPhamDuocChon.Clear();
                txtDonViTinh.Clear();
                txtDonGia.Clear();
                txtSoLuong.Clear();

                txtMaSanPhamDuocChon.Enabled = true;
                txtTenSanPhamDuocChon.Enabled = true;
                this.editingRowIndex = -1;

                dgvSanPham.ClearSelection();
                dgvDanhSachSanPhamDuocChon.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xác nhận: " + ex.Message);
            }
        }

        private void btnLuuThongTin_Click(object sender, EventArgs e)
        {
            this.Tag = dtDaChon;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void dgvDanhSachSanPhamDuocChon_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào được chọn không
                if (dgvDanhSachSanPhamDuocChon.CurrentRow != null)
                {
                    DataGridViewRow row = dgvDanhSachSanPhamDuocChon.CurrentRow;

                    // 1. Lấy dữ liệu từ LƯỚI DƯỚI nạp lên TextBoxes
                    txtMaSanPhamDuocChon.Text = row.Cells["MaSP"].Value.ToString();
                    txtTenSanPhamDuocChon.Text = row.Cells["TenSP"].Value.ToString();
                    txtDonViTinh.Text = row.Cells["DonViTinh"].Value.ToString();
                    txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                    txtDonGia.Text = row.Cells["DonGia"].Value.ToString();

                    // 2. Lưu lại index của dòng đang SỬA
                    this.editingRowIndex = row.Index;

                    // 3. Khóa các ô không cho sửa (chỉ cho sửa Số Lượng/Đơn Giá)
                    txtMaSanPhamDuocChon.Enabled = false;
                    txtTenSanPhamDuocChon.Enabled = false;
                }
            }
            catch { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // KIỂM TRA: Nút xóa đang ở chế độ "Xóa khỏi danh sách" (chọn lưới dưới)
                if (this.editingRowIndex != -1)
                {
                    // Hỏi xác nhận trước khi xóa khỏi danh sách
                    DialogResult confirm = MessageBox.Show(
                        "Bạn có chắc muốn xóa sản phẩm '" + txtTenSanPhamDuocChon.Text + "' khỏi danh sách đã chọn?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        // Xóa dòng khỏi DataTable
                        dtDaChon.Rows[this.editingRowIndex].Delete();
                        dtDaChon.AcceptChanges(); // Xác nhận xóa
                    }
                    else
                    {
                        // Nếu người dùng chọn "No", không làm gì cả
                        return;
                    }
                }
                // NẾU KHÔNG: Nút xóa đang ở chế độ "Hủy lựa chọn" (chọn lưới trên)
                // (Hoặc không có gì được chọn)
                // Chúng ta sẽ chỉ xóa trắng các ô textbox

                // --- Dọn dẹp và reset trạng thái ---
                txtMaSanPhamDuocChon.Clear();
                txtTenSanPhamDuocChon.Clear();
                txtDonViTinh.Clear();
                txtDonGia.Clear();
                txtSoLuong.Clear();

                // Bật lại các ô (phòng trường hợp chúng bị khóa)
                txtMaSanPhamDuocChon.Enabled = true;
                txtTenSanPhamDuocChon.Enabled = true;

                // Reset lại trạng thái về "Thêm mới"
                this.editingRowIndex = -1;

                // Bỏ chọn ở cả 2 lưới
                dgvSanPham.ClearSelection();
                dgvDanhSachSanPhamDuocChon.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void FChonSanPham_Load(object sender, EventArgs e)
        {
            loadSanPham();
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachSanPhamDuocChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // (Giả sử tên lưới là dgvSanPhamDuocChon)
            dgvDanhSachSanPhamDuocChon.DataSource = dtDaChon;
            dgvDanhSachSanPhamDuocChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

    }
}
