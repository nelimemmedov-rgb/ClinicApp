using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repository;

        public Form1()
        {
            InitializeComponent();
            _repository = LicenseManager.UsageMode == LicenseUsageMode.Designtime
                ? null
                : new DoctorRepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (_repository == null)
                return;

            try
            {
                List<Specialty> specialties = _repository.GetSpecialties();
                cmbSpecialty.DataSource = specialties;
                cmbSpecialty.DisplayMember = "Name";
                cmbSpecialty.ValueMember = "SpecialtyId";
                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ClinicDB bazasına qoşulmaq mümkün olmadı. " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDoctors()
        {
            try
            {
                gridDoctors.DataSource = null;
                gridDoctors.DataSource = _repository.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Həkim siyahısı yüklənmədi. " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridDoctors_SelectionChanged(object sender, EventArgs e)
        {
            if (gridDoctors.CurrentRow == null)
                return;

            Doctor doctor = gridDoctors.CurrentRow.DataBoundItem as Doctor;
            if (doctor == null)
                return;

            txtFullName.Text = doctor.FullName;
            txtFee.Text = doctor.Fee.ToString("0.00");
            txtExperience.Text = doctor.Experience.ToString();
            cmbSpecialty.SelectedValue = doctor.SpecialtyId;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Doctor doctor;
            if (!TryReadDoctor(out doctor))
                return;

            try
            {
                _repository.Add(doctor);
                LoadDoctors();
                MessageBox.Show("Həkim əlavə edildi.", "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Həkimi əlavə etmək mümkün olmadı. " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Doctor selectedDoctor = GetSelectedDoctor();
            if (selectedDoctor == null)
            {
                MessageBox.Show("Yeniləmək üçün siyahıdan həkim seçin.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Doctor updatedDoctor;
            if (!TryReadDoctor(out updatedDoctor))
                return;

            updatedDoctor.DoctorId = selectedDoctor.DoctorId;

            try
            {
                _repository.Update(updatedDoctor);
                LoadDoctors();
                MessageBox.Show("Həkim məlumatları yeniləndi.", "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Həkim məlumatlarını yeniləmək mümkün olmadı. " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Doctor doctor = GetSelectedDoctor();
            if (doctor == null)
            {
                MessageBox.Show("Silmək üçün siyahıdan həkim seçin.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show("Seçilmiş həkim silinsin?", "Təsdiq",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                _repository.Delete(doctor.DoctorId);
                LoadDoctors();
                MessageBox.Show("Həkim silindi.", "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Həkimi silmək mümkün olmadı. " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryReadDoctor(out Doctor doctor)
        {
            doctor = null;

            string fullName = txtFullName.Text.Trim();
            string feeText = txtFee.Text.Trim();
            string experienceText = txtExperience.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(feeText) ||
                string.IsNullOrWhiteSpace(experienceText))
            {
                MessageBox.Show("Bütün sahələri doldurun.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            decimal fee;
            if (!decimal.TryParse(feeText, out fee))
            {
                MessageBox.Show("Qonorar ədəd olmalıdır.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (fee <= 0)
            {
                MessageBox.Show("Qonorar sıfırdan böyük olmalıdır.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int experience;
            if (!int.TryParse(experienceText, out experience) || experience < 0)
            {
                MessageBox.Show("Təcrübə 0 və ya daha böyük tam ədəd olmalıdır.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbSpecialty.SelectedValue == null)
            {
                MessageBox.Show("İxtisas seçin.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            doctor = new Doctor
            {
                FullName = fullName,
                Fee = fee,
                Experience = experience,
                SpecialtyId = Convert.ToInt32(cmbSpecialty.SelectedValue)
            };
            return true;
        }

        private Doctor GetSelectedDoctor()
        {
            if (gridDoctors.CurrentRow == null)
                return null;

            return gridDoctors.CurrentRow.DataBoundItem as Doctor;
        }

        private void gridDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
