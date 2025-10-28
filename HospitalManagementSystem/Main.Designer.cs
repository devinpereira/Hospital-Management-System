namespace HospitalManagementSystem
{
    partial class Main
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
            panel1 = new Panel();
            Logo = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            btnMedicalRecords = new Button();
            btnLogout = new Button();
            btnBill = new Button();
            button2 = new Button();
            button7 = new Button();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(Logo);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1352, 80);
            panel1.TabIndex = 0;
            // 
            // Logo
            // 
            Logo.BackgroundImage = Properties.Resources.logonoborder;
            Logo.BackgroundImageLayout = ImageLayout.Stretch;
            Logo.Location = new Point(3, 3);
            Logo.Name = "Logo";
            Logo.Size = new Size(99, 74);
            Logo.TabIndex = 3;
            Logo.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bauhaus 93", 40.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(108, 1);
            label2.Name = "label2";
            label2.Size = new Size(151, 76);
            label2.TabIndex = 2;
            label2.Text = "DEV";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(867, 19);
            label1.Name = "label1";
            label1.Size = new Size(505, 39);
            label1.TabIndex = 1;
            label1.Text = "Hospital Management System";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 0, 192);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(btnMedicalRecords);
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(btnBill);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(button1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 884);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // button5
            // 
            button5.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(12, 667);
            button5.Name = "button5";
            button5.Size = new Size(220, 57);
            button5.TabIndex = 14;
            button5.Text = "Calendar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_2;
            // 
            // button4
            // 
            button4.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(12, 730);
            button4.Name = "button4";
            button4.Size = new Size(220, 57);
            button4.TabIndex = 13;
            button4.Text = "Search";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(12, 27);
            button3.Name = "button3";
            button3.Size = new Size(220, 57);
            button3.TabIndex = 12;
            button3.Text = "Dashboard";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnMedicalRecords
            // 
            btnMedicalRecords.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMedicalRecords.Location = new Point(12, 315);
            btnMedicalRecords.Name = "btnMedicalRecords";
            btnMedicalRecords.Size = new Size(220, 57);
            btnMedicalRecords.TabIndex = 11;
            btnMedicalRecords.Text = "Medical Record";
            btnMedicalRecords.UseVisualStyleBackColor = true;
            btnMedicalRecords.Click += button5_Click_1;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ImageAlign = ContentAlignment.BottomLeft;
            btnLogout.Location = new Point(12, 821);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(220, 57);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += button5_Click;
            // 
            // btnBill
            // 
            btnBill.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBill.Location = new Point(12, 385);
            btnBill.Name = "btnBill";
            btnBill.Size = new Size(220, 57);
            btnBill.TabIndex = 8;
            btnBill.Text = "Bill";
            btnBill.UseVisualStyleBackColor = true;
            btnBill.Click += btnBill_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(12, 242);
            button2.Name = "button2";
            button2.Size = new Size(220, 57);
            button2.TabIndex = 7;
            button2.Text = "Appointment";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(12, 170);
            button7.Name = "button7";
            button7.Size = new Size(220, 57);
            button7.TabIndex = 6;
            button7.Text = "Doctor";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 98);
            button1.Name = "button1";
            button1.Size = new Size(220, 57);
            button1.TabIndex = 0;
            button1.Text = "Patient";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._930a4325c39d0675c25224ddfcb1a314;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(250, 80);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1102, 884);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1352, 964);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private PictureBox Logo;
        private Button button1;
        private Button button2;
        private Button button7;
        private Button btnLogout;
        private Button btnBill;
        private Button button3;
        private Button btnMedicalRecords;
        private Button button4;
        private Button button5;
    }
}