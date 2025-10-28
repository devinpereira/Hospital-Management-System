namespace HospitalManagementSystem
{
    partial class Dashboard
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
            panel1 = new Panel();
            panel3 = new Panel();
            dctCount = new Label();
            label2 = new Label();
            panel4 = new Panel();
            ptcCount = new Label();
            label3 = new Label();
            panel5 = new Panel();
            aptCount = new Label();
            label4 = new Label();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(470, 20);
            label1.Name = "label1";
            label1.Size = new Size(199, 39);
            label1.TabIndex = 1;
            label1.Text = "Dashboard";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1162, 80);
            panel1.TabIndex = 30;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 0, 192);
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(dctCount);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(53, 38);
            panel3.Name = "panel3";
            panel3.Size = new Size(331, 207);
            panel3.TabIndex = 0;
            // 
            // dctCount
            // 
            dctCount.AutoSize = true;
            dctCount.Font = new Font("Arial", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dctCount.Location = new Point(146, 117);
            dctCount.Name = "dctCount";
            dctCount.Size = new Size(46, 50);
            dctCount.TabIndex = 17;
            dctCount.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(74, 29);
            label2.Name = "label2";
            label2.Size = new Size(210, 35);
            label2.TabIndex = 16;
            label2.Text = "Total Doctor's :";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 0, 192);
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(ptcCount);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(424, 38);
            panel4.Name = "panel4";
            panel4.Size = new Size(331, 207);
            panel4.TabIndex = 1;
            // 
            // ptcCount
            // 
            ptcCount.AutoSize = true;
            ptcCount.Font = new Font("Arial", 25.8000011F);
            ptcCount.Location = new Point(154, 117);
            ptcCount.Name = "ptcCount";
            ptcCount.Size = new Size(46, 50);
            ptcCount.TabIndex = 18;
            ptcCount.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(50, 29);
            label3.Name = "label3";
            label3.Size = new Size(215, 35);
            label3.TabIndex = 17;
            label3.Text = "Total Patient's :";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(0, 0, 192);
            panel5.BorderStyle = BorderStyle.Fixed3D;
            panel5.Controls.Add(aptCount);
            panel5.Controls.Add(label4);
            panel5.Location = new Point(785, 38);
            panel5.Name = "panel5";
            panel5.Size = new Size(331, 207);
            panel5.TabIndex = 1;
            // 
            // aptCount
            // 
            aptCount.AutoSize = true;
            aptCount.Font = new Font("Arial", 25.8000011F);
            aptCount.Location = new Point(148, 117);
            aptCount.Name = "aptCount";
            aptCount.Size = new Size(46, 50);
            aptCount.TabIndex = 19;
            aptCount.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 29);
            label4.Name = "label4";
            label4.Size = new Size(288, 35);
            label4.TabIndex = 18;
            label4.Text = "Total Appointment's :";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(1162, 613);
            panel2.TabIndex = 31;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.Navy;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 288);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1138, 325);
            dataGridView1.TabIndex = 46;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1162, 693);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += Dashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Panel panel1;
        private Panel panel3;
        private Label dctCount;
        private Label label2;
        private Panel panel4;
        private Label ptcCount;
        private Label label3;
        private Panel panel5;
        private Label aptCount;
        private Label label4;
        private Panel panel2;
        private DataGridView dataGridView1;
    }
}