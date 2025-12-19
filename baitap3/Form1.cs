using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace baitap3
{
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSachSinhVien = new List<SinhVien>();
        private List<SinhVien> danhSachHienThi = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            danhSachSinhVien.Add(new SinhVien("SV001", "Nguyễn Văn Bảo", "Công nghệ thông tin", 5.6f));
            danhSachSinhVien.Add(new SinhVien("SH030343", "Phạm Chí Bình", "Công nghệ thông tin", 8.9f));
            
            danhSachHienThi = new List<SinhVien>(danhSachSinhVien);
            HienThiDanhSach();
        }

        private void ThemMoi_Click(object sender, EventArgs e)
        {
            FormThemSinhVien form = new FormThemSinhVien();
            form.OnAddStudent = (sinhVien) =>
            {
                if (danhSachSinhVien.Any(sv => sv.MaSinhVien == sinhVien.MaSinhVien))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                danhSachSinhVien.Add(sinhVien);

                if (string.IsNullOrEmpty(txtTimKiem.Text) ||
                    sinhVien.TenSinhVien.ToLower().Contains(txtTimKiem.Text.ToLower()))
                {
                    danhSachHienThi.Add(sinhVien);
                }

                HienThiDanhSach();
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            form.ShowDialog();
        }

        private void Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string timKiem = txtTimKiem.Text.ToLower();
            if (string.IsNullOrEmpty(timKiem))
            {
                danhSachHienThi = new List<SinhVien>(danhSachSinhVien);
            }
            else
            {
                danhSachHienThi = danhSachSinhVien.Where(sv => 
                    sv.TenSinhVien.ToLower().Contains(timKiem)).ToList();
            }
            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i < danhSachHienThi.Count; i++)
            {
                SinhVien sv = danhSachHienThi[i];
                dataGridView1.Rows.Add(i + 1, sv.MaSinhVien, sv.TenSinhVien, sv.Khoa, sv.DiemTB);
            }
        }
    }

    public class SinhVien
    {
        public string MaSinhVien { get; set; }
        public string TenSinhVien { get; set; }
        public string Khoa { get; set; }
        public float DiemTB { get; set; }

        public SinhVien(string maSV, string tenSV, string khoa, float diemTB)
        {
            MaSinhVien = maSV;
            TenSinhVien = tenSV;
            Khoa = khoa;
            DiemTB = diemTB;
        }
    }
}
