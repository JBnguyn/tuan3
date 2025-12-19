using System;
using System.Windows.Forms;

namespace baitap3
{
    public delegate void AddStudentDelegate(SinhVien sinhVien);

    public partial class FormThemSinhVien : Form
    {
        public AddStudentDelegate OnAddStudent;
        
        public string MaSinhVien { get; private set; }
        public string TenSinhVien { get; private set; }
        public string Khoa { get; private set; }
        public float DiemTB { get; private set; }

        public FormThemSinhVien()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || 
                string.IsNullOrWhiteSpace(txtTenSV.Text) ||
                cmbKhoa.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(txtDiemTB.Text, out float diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MaSinhVien = txtMaSV.Text.Trim();
            TenSinhVien = txtTenSV.Text.Trim();
            Khoa = cmbKhoa.Text;
            DiemTB = diem;

            SinhVien sinhVien = new SinhVien(MaSinhVien, TenSinhVien, Khoa, DiemTB);
            OnAddStudent?.Invoke(sinhVien);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}