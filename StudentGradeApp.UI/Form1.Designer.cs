namespace StudentGradeApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbStudents = new System.Windows.Forms.ComboBox();
            this.cmbSubjects = new System.Windows.Forms.ComboBox();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvGrades = new System.Windows.Forms.DataGridView();
            this.lblStudent = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            this.SuspendLayout();

            // lblStudent
            this.lblStudent.AutoSize = true;
            this.lblStudent.Location = new System.Drawing.Point(20, 15);
            this.lblStudent.Text = "Tələbə:";

            // cmbStudents
            this.cmbStudents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudents.Location = new System.Drawing.Point(20, 35);
            this.cmbStudents.Size = new System.Drawing.Size(180, 21);
            this.cmbStudents.SelectedIndexChanged += new System.EventHandler(this.cmbStudents_SelectedIndexChanged);

            // lblSubject
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(215, 15);
            this.lblSubject.Text = "Fənn:";

            // cmbSubjects
            this.cmbSubjects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubjects.Location = new System.Drawing.Point(215, 35);
            this.cmbSubjects.Size = new System.Drawing.Size(180, 21);

            // lblScore
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(410, 15);
            this.lblScore.Text = "Qiymət (0-100):";

            // txtScore
            this.txtScore.Location = new System.Drawing.Point(410, 35);
            this.txtScore.Size = new System.Drawing.Size(90, 20);

            // lblAverage
            this.lblAverage.AutoSize = true;
            this.lblAverage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverage.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblAverage.Location = new System.Drawing.Point(520, 35);
            this.lblAverage.Text = "Orta bal: 0.00";

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(20, 75);
            this.btnAdd.Size = new System.Drawing.Size(110, 28);
            this.btnAdd.Text = "Əlavə et";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Location = new System.Drawing.Point(145, 75);
            this.btnUpdate.Size = new System.Drawing.Size(110, 28);
            this.btnUpdate.Text = "Yenilə";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(270, 75);
            this.btnDelete.Size = new System.Drawing.Size(110, 28);
            this.btnDelete.Text = "Sil";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // dgvGrades
            this.dgvGrades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrades.Location = new System.Drawing.Point(20, 120);
            this.dgvGrades.ReadOnly = true;
            this.dgvGrades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrades.Size = new System.Drawing.Size(680, 250);
            this.dgvGrades.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrades_CellClick);

            // Form1
            this.ClientSize = new System.Drawing.Size(720, 390);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.cmbStudents);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.cmbSubjects);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.txtScore);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvGrades);
            this.Name = "Form1";
            this.Text = "Tələbə Qiymət İdarəetməsi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbStudents;
        private System.Windows.Forms.ComboBox cmbSubjects;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvGrades;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblAverage;
    }
}