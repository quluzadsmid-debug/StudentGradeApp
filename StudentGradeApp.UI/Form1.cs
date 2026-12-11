using System;
using System.Windows.Forms;
using StudentGradeApp.Business;
using StudentGradeApp.Entities;

namespace StudentGradeApp.UI
{
    public partial class Form1 : Form
    {
        private readonly GradeService _gradeService = new GradeService();
        private int _selectedGradeId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbStudents.DataSource = _gradeService.GetAllStudents();
            cmbStudents.DisplayMember = "FullName";
            cmbStudents.ValueMember = "Id";

            cmbSubjects.DataSource = _gradeService.GetAllSubjects();
            cmbSubjects.DisplayMember = "Name";
            cmbSubjects.ValueMember = "Id";

            LoadGrades();
            UpdateAverage();
        }

        private void LoadGrades()
        {
            dgvGrades.DataSource = _gradeService.GetAllGradesWithDetails();
            if (dgvGrades.Columns["StudentId"] != null) dgvGrades.Columns["StudentId"].Visible = false;
            if (dgvGrades.Columns["SubjectId"] != null) dgvGrades.Columns["SubjectId"].Visible = false;
        }

        private void UpdateAverage()
        {
            if (cmbStudents.SelectedValue is int studentId)
            {
                double avg = _gradeService.GetStudentAverage(studentId);
                lblAverage.Text = $"Orta bal: {avg:0.00}";
            }
        }

        private void cmbStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAverage();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtScore.Text, out int score))
                {
                    MessageBox.Show("Zəhmət olmasa düzgün rəqəm daxil edin.");
                    return;
                }

                _gradeService.AddGrade(new Grade
                {
                    StudentId = (int)cmbStudents.SelectedValue,
                    SubjectId = (int)cmbSubjects.SelectedValue,
                    Score = score
                });

                MessageBox.Show("Qiymət əlavə edildi!");
                txtScore.Clear();
                LoadGrades();
                UpdateAverage();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvGrades.CurrentRow == null) return;
            _selectedGradeId = (int)dgvGrades.CurrentRow.Cells["Id"].Value;
            cmbStudents.SelectedValue = (int)dgvGrades.CurrentRow.Cells["StudentId"].Value;
            cmbSubjects.SelectedValue = (int)dgvGrades.CurrentRow.Cells["SubjectId"].Value;
            txtScore.Text = dgvGrades.CurrentRow.Cells["Score"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedGradeId == 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən sətir seçin.");
                return;
            }

            try
            {
                if (!int.TryParse(txtScore.Text, out int score))
                {
                    MessageBox.Show("Zəhmət olmasa düzgün rəqəm daxil edin.");
                    return;
                }

                _gradeService.UpdateGrade(new Grade
                {
                    Id = _selectedGradeId,
                    StudentId = (int)cmbStudents.SelectedValue,
                    SubjectId = (int)cmbSubjects.SelectedValue,
                    Score = score
                });

                MessageBox.Show("Qiymət yeniləndi!");
                _selectedGradeId = 0;
                txtScore.Clear();
                LoadGrades();
                UpdateAverage();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedGradeId == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən sətir seçin.");
                return;
            }

            _gradeService.DeleteGrade(_selectedGradeId);
            MessageBox.Show("Qiymət silindi!");
            _selectedGradeId = 0;
            txtScore.Clear();
            LoadGrades();
            UpdateAverage();
        }
    }
}