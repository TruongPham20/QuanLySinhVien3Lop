using QuanLySinhVien.BLL;
namespace QuanLySinhVien.UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _service = new StudentService();
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Đang tải dữ liệu...";
            await TaiDanhSachAsync();
        }

        private async Task TaiDanhSachAsync()
        {
            try
            {
                var ds = await _service.LayDanhSachAsync();
                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = ds;
                lblTrangThai.Text = $"Đã tải {ds.Count} sinh viên.";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnTaiLai_Click(object? sender, EventArgs e)
        {
            await TaiDanhSachAsync();
        }

        private void dgvSinhVien_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow != null)
            {
                txtHoTen.Text = dgvSinhVien.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
                txtDiem.Text = dgvSinhVien.CurrentRow.Cells["Grade"].Value?.ToString() ?? "";
            }
        }

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                await _service.ThemSinhVienAsync(txtHoTen.Text, diem);
                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSachAsync();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.Cells["Id"].Value is not int id)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                await _service.SuaSinhVienAsync(id, txtHoTen.Text, diemMoi);
                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                await TaiDanhSachAsync();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.Cells["Id"].Value is not int id)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }

            string hoTen = dgvSinhVien.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{hoTen}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes) return;

            try
            {
                await _service.XoaSinhVienAsync(id);
                lblTrangThai.Text = "Đã xóa sinh viên!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSachAsync();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnLocDat_Click(object? sender, EventArgs e)
        {
            try
            {
                var ketQua = await _service.LocSinhVienDatAsync();
                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = ketQua;
                lblTrangThai.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }
    }
}
