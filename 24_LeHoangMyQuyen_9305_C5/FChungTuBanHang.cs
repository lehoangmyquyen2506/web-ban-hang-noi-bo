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
using static _24_LeHoangMyQuyen_9305_C5.FDanhSachPhieuXuat;
using static _24_LeHoangMyQuyen_9305_C5.FKhoHang;


namespace _24_LeHoangMyQuyen_9305_C5
{
    public partial class FChungTuBanHang : Form
    {

        KETNOI data = new KETNOI();
        private BindingSource bdsource = new BindingSource();
        private DataTable DT = new DataTable();


        private string maChungTuDangSua = null;
        public FChungTuBanHang(string maCTBH_DeSua)
        {
            InitializeComponent();
            this.maChungTuDangSua = maCTBH_DeSua; // Lưu lại mã cần sửa
        }

        public FChungTuBanHang()
        {
            InitializeComponent();
            

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FHome home = new FHome();
            home.Show();
            this.Close();
        }

        private void themcbMANV()
        {
            string str = @"select MaNhanVien, TenNhanVien from nhanvien";
            SqlCommand cmd = new SqlCommand(str, data.getconnect());
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                cmbNV.Items.Add(dr[0].ToString());
                i++;
            }
        }
        private void themcbMAKH()
        {
            string str = @"select MaKhachHang, TenKhachHang from KhachHang";
            SqlCommand cmd = new SqlCommand(str, data.getconnect());
            SqlDataReader dr = cmd.ExecuteReader();
            int i = 0;
            while (dr.Read())
            {
                cmbKH.Items.Add(dr[0].ToString());
                i++;
            }
        }

        private void loadtennv()
        {
            SqlCommand cmd = new SqlCommand("select * from nhanvien where MaNhanVien ='" + cmbNV.Text + "'", data.getconnect());
            data.getconnect();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTENNV.Text = dr["TenNhanVien"].ToString();

            }
        }

        private void loadtenkh()
        {
            SqlCommand cmd = new SqlCommand("select * from KhachHang where MaKhachHang ='" + cmbKH.Text + "'", data.getconnect());
            data.getconnect();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTenKhachHang.Text = dr["TenKhachHang"].ToString();

            }
        }
        private void LoadDuLieuDeSua(string mact)
        {
            try
            {
                // 1. Tải thông tin Header (ChungTuBanHang)
                // === SỬA DÙNG PARAMETER (@MaCT) ĐỂ AN TOÀN HƠN ===
                string sqlHeader = "SELECT * FROM ChungTuBanHang WHERE MaChungTuBanHang = @MaCT";
                SqlCommand cmdHeader = new SqlCommand(sqlHeader, data.getconnect());
                cmdHeader.Parameters.AddWithValue("@MaCT", mact); // Thêm parameter

                SqlDataReader drHeader = cmdHeader.ExecuteReader();
                if (drHeader.Read())
                {
                    txtMaChungTu.Text = drHeader["MaChungTuBanHang"].ToString();
                    dtpNgayChungTu.Value = (DateTime)drHeader["NgayChungTu"];
                    dtpNgayHachToan.Value = (DateTime)drHeader["NgayHachToan"];
                    txtDienGiai.Text = drHeader["DienGiai"].ToString();

                    cmbKH.Text = drHeader["MaKhachHang"].ToString();
                    cmbNV.Text = drHeader["MaNhanVien"].ToString();

                    // (Bạn tự thêm các control còn thiếu của bạn ở đây)
                    // Ví dụ:
                    // cmbHinhThucTT.Text = drHeader["HinhThucThanhToan"].ToString();
                    // txtDiaChi.Text = drHeader["DiaChi"].ToString();

                    // Tải lại các ô Tiền
                    lblTongTienHang.Text = Convert.ToDecimal(drHeader["TienHang"]).ToString("N0");
                    lblTienThueGTGT.Text = Convert.ToDecimal(drHeader["TienThueGTGT"]).ToString("N0");
                    lblTongTien.Text = Convert.ToDecimal(drHeader["TongTien"]).ToString("N0");
                }
                drHeader.Close(); // Phải đóng DataReader

                // 2. Tải thông tin Details (ChiTietChungTuBanHang)

                // === SỬA SQL ĐỂ JOIN LẤY TÊN SP VÀ DÙNG PARAMETER ===
                // (Đây là phần sửa lỗi chính của bạn)
                string sql_details = @"
            SELECT 
                ct.MaSanPham AS MaSP, 
                sp.TenSanPham AS TenSP,  -- << THÊM CỘT NÀY
                ct.DonViTinh, 
                ct.SoLuong, 
                ct.DonGia, 
                ct.ThanhTien 
            FROM ChiTietChungTuBanHang ct
            LEFT JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
            WHERE ct.MaChungTuBanHang = @MaCT"; // Dùng parameter

                SqlDataAdapter da = new SqlDataAdapter(sql_details, data.getconnect());
                da.SelectCommand.Parameters.AddWithValue("@MaCT", mact); // Thêm parameter

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChiTietBanHang.DataSource = dt; // Giả sử tên là dgvChiTietBanHang
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu để sửa: " + ex.Message);
            }
        }

        private void FChungTuBanHang_Load(object sender, EventArgs e)
        {
            themcbMANV();
            themcbMAKH();
            dgvChiTietBanHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (this.maChungTuDangSua == null)
            {
                // ---------- CHẾ ĐỘ THÊM MỚI (code cũ của bạn) ----------
                // (Giữ nguyên code load combobox, tạo mã chứng từ mới, v.v...)
                // Ví dụ:
                // txtMaCTBH.Text = ... (tạo mã mới)
                // loadComboboxKhachHang();
                // loadComboboxNhanVien();
            }
            else
            {
                // ---------- CHẾ ĐỘ SỬA (code mới) ----------
                this.Text = "Cập nhật Chứng từ Bán hàng"; // Đổi tiêu đề form
                btnLuuChungTu.Text = "Cập nhật"; // Đổi chữ trên nút Lưu

                // Tải dữ liệu cũ của chứng từ này lên
                LoadDuLieuDeSua(this.maChungTuDangSua);
            }
        }



        public void ThemSanPhamVaoChiTiet(string maSP, string tenSP, string donVi, int soLuong, decimal donGia)
        {
            dgvChiTietBanHang.Rows.Add(maSP, tenSP, donVi, soLuong, donGia);
        }


        private void btnTinhTong_Click(object sender, EventArgs e)
        {
            decimal tongTienHang = 0;
            foreach (DataGridViewRow row in dgvChiTietBanHang.Rows)
            {
                if (row.IsNewRow) continue;

                int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                decimal dg = Convert.ToDecimal(row.Cells["DonGia"].Value);
                tongTienHang += sl * dg;
            }
            decimal thue = tongTienHang * 0.2m;
            lblTongTienHang.Text = tongTienHang.ToString("N0");
            lblTienThueGTGT.Text = thue.ToString("N0");
            lblTongTien.Text = (tongTienHang + thue).ToString("N0");

        }
            
        

        private void button3_Click(object sender, EventArgs e)
        {
            btnTinhTong_Click(sender, e);
        }



        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            DataTable dtHienTai = null;

            if (dgvChiTietBanHang.DataSource is BindingSource)
            {
                // Nếu nguồn là BindingSource, lấy DataTable từ bên trong nó
                dtHienTai = (DataTable)((BindingSource)dgvChiTietBanHang.DataSource).DataSource;
            }
            else if (dgvChiTietBanHang.DataSource is DataTable)
            {
                // Nếu nguồn là DataTable (giống code cũ của bạn)
                dtHienTai = (DataTable)dgvChiTietBanHang.DataSource;
            }
            else
            {
                // Nếu không có data, tạo 1 table rỗng
                // (Phòng trường hợp đây là chứng từ mới tinh, chưa có sản phẩm nào)
                dtHienTai = new DataTable();
                dtHienTai.Columns.Add("MaSP", typeof(string));
                dtHienTai.Columns.Add("TenSP", typeof(string));
                dtHienTai.Columns.Add("DonViTinh", typeof(string));
                dtHienTai.Columns.Add("SoLuong", typeof(int));
                dtHienTai.Columns.Add("DonGia", typeof(decimal));
                dtHienTai.Columns.Add("ThanhTien", typeof(decimal));
            }
            // === HẾT SỬA ===


            // Khởi tạo FChonSanPham và dùng constructor MỚI
            // (dtHienTai lúc này đã có cột 'TenSP' từ Bước 1)
            FChonSanPham chonsanpham = new FChonSanPham(dtHienTai);

            // (Phần code còn lại của bạn giữ nguyên)
            this.Hide();
            DialogResult result = chonsanpham.ShowDialog();
            this.Show();

            if (result == DialogResult.OK)
            {
                DataTable dsDaCapNhat = chonsanpham.Tag as DataTable;
                if (dsDaCapNhat != null)
                {
                    dgvChiTietBanHang.DataSource = dsDaCapNhat;
                }
            }
        }

        private void cmbNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadtennv();
        }

        private void cmbKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadtenkh();
        }

        private void btnLuuChungTu_Click(object sender, EventArgs e)
        {

            // Lấy tất cả thông tin từ Form trước
            // 1. TÍNH TOÁN LẠI TỔNG TIỀN
            decimal tongTienHang = 0;
            decimal tienThue = 0;
            decimal tongTienThanhToan = 0;

            foreach (DataGridViewRow row in dgvChiTietBanHang.Rows)
            {
                if (row.IsNewRow) continue;
                int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                decimal dg = Convert.ToDecimal(row.Cells["DonGia"].Value);
                tongTienHang += sl * dg;
            }
            tienThue = tongTienHang * 0.2m; // Giả sử thuế 20%
            tongTienThanhToan = tongTienHang + tienThue;

            // 2. LẤY THÔNG TIN HEADER TỪ FORM
            string maChungTu = txtMaChungTu.Text;
            string maKhachHang = cmbKH.Text;
            string maNhanVien = cmbNV.Text;
            DateTime ngayChungTu = dtpNgayChungTu.Value;
            DateTime ngayHachToan = dtpNgayHachToan.Value;
            string dienGiai = txtDienGiai.Text;

            // 3. KIỂM TRA DỮ LIỆU ĐẦU VÀO
            if (string.IsNullOrWhiteSpace(maChungTu))
            {
                MessageBox.Show("Vui lòng nhập Mã chứng từ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaChungTu.Focus();
                return;
            }
            if (dgvChiTietBanHang.Rows.Count <= 1)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sản phẩm vào chi tiết!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // =================================================================
            // BÂY GIỜ MỚI KIỂM TRA ĐỂ BIẾT NÊN THÊM MỚI HAY CẬP NHẬT
            // =================================================================

            if (this.maChungTuDangSua == null)
            {
                // ---------- 1. CHẾ ĐỘ THÊM MỚI (DÙNG CODE INSERT) ----------
                #region Code Thêm Mới
                SqlConnection conn = data.getconnect();
                SqlTransaction transaction = null;

                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    transaction = conn.BeginTransaction();

                    // 5. LƯU HEADER (Bảng Cha: ChungTuBanHang)
                    string sqlHeader = @"INSERT INTO ChungTuBanHang 
                                (MaChungTuBanHang, MaKhachHang, MaNhanVien, NgayChungTu, NgayHachToan, TienHang, TienThueGTGT, DienGiai)
                               VALUES 
                                (@MaCT, @MaKH, @MaNV, @NgayCT, @NgayHT, @TienHang, @TienThue, @DienGiai)";

                    using (SqlCommand cmdHeader = new SqlCommand(sqlHeader, conn, transaction))
                    {
                        cmdHeader.Parameters.AddWithValue("@MaCT", maChungTu);
                        cmdHeader.Parameters.AddWithValue("@MaKH", maKhachHang);
                        cmdHeader.Parameters.AddWithValue("@MaNV", maNhanVien);
                        cmdHeader.Parameters.AddWithValue("@NgayCT", ngayChungTu);
                        cmdHeader.Parameters.AddWithValue("@NgayHT", ngayHachToan);
                        cmdHeader.Parameters.AddWithValue("@TienHang", tongTienHang);
                        cmdHeader.Parameters.AddWithValue("@TienThue", tienThue);
                      //  cmdHeader.Parameters.AddWithValue("@TongTien", tongTienThanhToan); // Thêm Tổng Tiền
                        cmdHeader.Parameters.AddWithValue("@DienGiai", dienGiai);
                        cmdHeader.ExecuteNonQuery();
                    }

                    // 6. LƯU DETAILS (Bảng Con: ChiTietChungTuBanHang)
                    string sqlDetail = @"INSERT INTO ChiTietChungTuBanHang 
                                (MaChungTuBanHang, MaSanPham, DonViTinh, SoLuong, DonGia, ThanhTien)
                               VALUES 
                                (@MaCT, @MaSP, @DVT, @SoLuong, @DonGia, @ThanhTien)";

                    foreach (DataGridViewRow row in dgvChiTietBanHang.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string maSP = row.Cells["MaSP"].Value.ToString();
                        string donViTinh = row.Cells["DonViTinh"].Value.ToString();
                        int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                        decimal thanhTien = soLuong * donGia;

                        using (SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, transaction))
                        {
                            cmdDetail.Parameters.AddWithValue("@MaCT", maChungTu);
                            cmdDetail.Parameters.AddWithValue("@MaSP", maSP);
                            cmdDetail.Parameters.AddWithValue("@DVT", donViTinh);
                            cmdDetail.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdDetail.Parameters.AddWithValue("@DonGia", donGia);
                            cmdDetail.Parameters.AddWithValue("@ThanhTien", thanhTien);
                            cmdDetail.ExecuteNonQuery();
                        }
                    }

                    // 7. COMMIT TRANSACTION
                    transaction.Commit();
                    MessageBox.Show("Lưu chứng từ (Thêm mới) thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form sau khi lưu
                }
                catch (Exception ex)
                {
                    // 8. ROLLBACK TRANSACTION
                    try { transaction?.Rollback(); } catch { }
                    MessageBox.Show("Đã xảy ra lỗi khi Thêm mới, toàn bộ giao dịch đã được hoàn tác. \nLỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
                #endregion
            }
            else
            {
                // ---------- 2. CHẾ ĐỘ CẬP NHẬT (DÙNG CODE UPDATE) ----------
                #region Code Cập Nhật
                SqlConnection conn = data.getconnect();
                SqlTransaction transaction = null;

                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    transaction = conn.BeginTransaction();

                    // BƯỚC 1: CẬP NHẬT BẢNG HEADER (ChungTuBanHang)
                    string sql_update_header = @"UPDATE ChungTuBanHang 
                                        SET MaKhachHang = @MaKH, 
                                            MaNhanVien = @MaNV, 
                                            NgayChungTu = @NgayCT, 
                                            NgayHachToan = @NgayHT, 
                                            TienHang = @TienHang, 
                                            TienThueGTGT = @TienThue, 
                                            
                                            DienGiai = @DienGiai
                                        WHERE MaChungTuBanHang = @MaCT";

                    using (SqlCommand cmdUpdate = new SqlCommand(sql_update_header, conn, transaction))
                    {
                        // Dùng this.maChungTuDangSua (hoặc maChungTu) cho @MaCT
                        cmdUpdate.Parameters.AddWithValue("@MaCT", this.maChungTuDangSua);
                        cmdUpdate.Parameters.AddWithValue("@MaKH", maKhachHang);
                        cmdUpdate.Parameters.AddWithValue("@MaNV", maNhanVien);
                        cmdUpdate.Parameters.AddWithValue("@NgayCT", ngayChungTu);
                        cmdUpdate.Parameters.AddWithValue("@NgayHT", ngayHachToan);
                        cmdUpdate.Parameters.AddWithValue("@TienHang", tongTienHang);
                        cmdUpdate.Parameters.AddWithValue("@TienThue", tienThue);
                       // cmdUpdate.Parameters.AddWithValue("@TongTien", tongTienThanhToan);
                        cmdUpdate.Parameters.AddWithValue("@DienGiai", dienGiai);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // BƯỚC 2: XÓA TẤT CẢ CHI TIẾT CŨ
                    string sql_delete_details = "DELETE FROM ChiTietChungTuBanHang WHERE MaChungTuBanHang = @MaCT";
                    using (SqlCommand cmdDelete = new SqlCommand(sql_delete_details, conn, transaction))
                    {
                        cmdDelete.Parameters.AddWithValue("@MaCT", this.maChungTuDangSua);
                        cmdDelete.ExecuteNonQuery();
                    }

                    // BƯỚC 3: INSERT LẠI TẤT CẢ CHI TIẾT MỚI (Giống hệt code Thêm Mới)
                    string sqlDetail = @"INSERT INTO ChiTietChungTuBanHang 
                                (MaChungTuBanHang, MaSanPham, DonViTinh, SoLuong, DonGia, ThanhTien)
                               VALUES 
                                (@MaCT, @MaSP, @DVT, @SoLuong, @DonGia, @ThanhTien)";

                    foreach (DataGridViewRow row in dgvChiTietBanHang.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string maSP = row.Cells["MaSP"].Value.ToString();
                        string donViTinh = row.Cells["DonViTinh"].Value.ToString();
                        int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                        decimal thanhTien = soLuong * donGia;

                        using (SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, transaction))
                        {
                            cmdDetail.Parameters.AddWithValue("@MaCT", this.maChungTuDangSua); // Dùng mã chứng từ cũ
                            cmdDetail.Parameters.AddWithValue("@MaSP", maSP);
                            cmdDetail.Parameters.AddWithValue("@DVT", donViTinh);
                            cmdDetail.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdDetail.Parameters.AddWithValue("@DonGia", donGia);
                            cmdDetail.Parameters.AddWithValue("@ThanhTien", thanhTien);
                            cmdDetail.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 4: COMMIT TRANSACTION
                    transaction.Commit();
                    MessageBox.Show("Cập nhật chứng từ '" + this.maChungTuDangSua + "' thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form sau khi cập nhật
                }
                catch (Exception ex)
                {
                    // BƯỚC 5: ROLLBACK TRANSACTION
                    try { transaction?.Rollback(); } catch { }
                    MessageBox.Show("Đã xảy ra lỗi khi Cập nhật, toàn bộ giao dịch đã được hoàn tác. \nLỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
                #endregion
            }
        }

        private void btnInChungTu_Click(object sender, EventArgs e)
        {

        }
    }
}
