namespace HospitalManagementSystem
{
    partial class MedicalRecordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            txtNotes = new RichTextBox();
            txtDiagnosis = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtPrescription = new TextBox();
            label7 = new Label();
            txtTreatment = new TextBox();
            label8 = new Label();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnInsert = new Button();
            txtTestResults = new TextBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(73, 20);
            label1.Name = "label1";
            label1.Size = new Size(331, 39);
            label1.TabIndex = 1;
            label1.Text = "MEDICAL RECORD";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.Navy;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 368);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1400, 325);
            dataGridView1.TabIndex = 17;
            dataGridView1.SelectionChanged += dgvRecords_SelectionChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1400, 80);
            panel1.TabIndex = 16;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(1274, 29);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 27);
            btnSearch.TabIndex = 49;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(851, 29);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(398, 27);
            txtSearch.TabIndex = 33;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(230, 115);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(190, 28);
            comboBox1.TabIndex = 18;
            comboBox1.Text = "Patient";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(228, 159);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(192, 28);
            comboBox2.TabIndex = 19;
            comboBox2.Text = "Doctor";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "dd-MM-yyyy";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(230, 207);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(190, 27);
            dateTimePicker1.TabIndex = 20;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(867, 199);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(398, 82);
            txtNotes.TabIndex = 22;
            txtNotes.Text = "";
            // 
            // txtDiagnosis
            // 
            txtDiagnosis.Location = new Point(220, 254);
            txtDiagnosis.Name = "txtDiagnosis";
            txtDiagnosis.Size = new Size(398, 27);
            txtDiagnosis.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 12F);
            label2.Location = new Point(80, 115);
            label2.Name = "label2";
            label2.Size = new Size(144, 23);
            label2.TabIndex = 23;
            label2.Text = "Select Patient :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 12F);
            label3.Location = new Point(80, 164);
            label3.Name = "label3";
            label3.Size = new Size(142, 23);
            label3.TabIndex = 26;
            label3.Text = "Select Doctor :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F);
            label4.Location = new Point(80, 209);
            label4.Name = "label4";
            label4.Size = new Size(134, 23);
            label4.TabIndex = 27;
            label4.Text = "Record Date :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 12F);
            label5.Location = new Point(80, 254);
            label5.Name = "label5";
            label5.Size = new Size(107, 23);
            label5.TabIndex = 28;
            label5.Text = "Diagnosis :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 12F);
            label6.Location = new Point(80, 301);
            label6.Name = "label6";
            label6.Size = new Size(126, 23);
            label6.TabIndex = 29;
            label6.Text = "Prescription :";
            // 
            // txtPrescription
            // 
            txtPrescription.Location = new Point(220, 301);
            txtPrescription.Name = "txtPrescription";
            txtPrescription.Size = new Size(398, 27);
            txtPrescription.TabIndex = 30;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 12F);
            label7.Location = new Point(731, 120);
            label7.Name = "label7";
            label7.Size = new Size(111, 23);
            label7.TabIndex = 31;
            label7.Text = "Treatment :";
            // 
            // txtTreatment
            // 
            txtTreatment.Location = new Point(867, 120);
            txtTreatment.Name = "txtTreatment";
            txtTreatment.Size = new Size(398, 27);
            txtTreatment.TabIndex = 32;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial", 12F);
            label8.Location = new Point(731, 207);
            label8.Name = "label8";
            label8.Size = new Size(73, 23);
            label8.TabIndex = 33;
            label8.Text = "Notes :";
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Arial Rounded MT Bold", 13.8F);
            btnRefresh.Location = new Point(767, 305);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 41);
            btnRefresh.TabIndex = 50;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Arial Rounded MT Bold", 13.8F);
            btnDelete.Location = new Point(1145, 305);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 41);
            btnDelete.TabIndex = 49;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Arial Rounded MT Bold", 13.8F);
            btnUpdate.Location = new Point(1019, 305);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 41);
            btnUpdate.TabIndex = 48;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Arial Rounded MT Bold", 13.8F);
            btnInsert.Location = new Point(893, 305);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(120, 41);
            btnInsert.TabIndex = 47;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // txtTestResults
            // 
            txtTestResults.Location = new Point(867, 160);
            txtTestResults.Name = "txtTestResults";
            txtTestResults.Size = new Size(398, 27);
            txtTestResults.TabIndex = 52;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial", 12F);
            label9.Location = new Point(731, 159);
            label9.Name = "label9";
            label9.Size = new Size(130, 23);
            label9.TabIndex = 51;
            label9.Text = "Test Results :";
            // 
            // MedicalRecordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 693);
            Controls.Add(txtTestResults);
            Controls.Add(label9);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(label8);
            Controls.Add(txtTreatment);
            Controls.Add(label7);
            Controls.Add(txtPrescription);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtDiagnosis);
            Controls.Add(label2);
            Controls.Add(txtNotes);
            Controls.Add(dateTimePicker1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "MedicalRecordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MedicalRecordForm";
            Load += MedicalRecordForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private Panel panel1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private DateTimePicker dateTimePicker1;
        private RichTextBox txtNotes;
        private TextBox txtDiagnosis;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtPrescription;
        private Label label7;
        private TextBox txtTreatment;
        private Label label8;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnInsert;
        private TextBox txtTestResults;
        private Label label9;
        private Button btnSearch;
        private TextBox txtSearch;
    }
}