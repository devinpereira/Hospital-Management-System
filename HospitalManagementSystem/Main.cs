using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class Main : Form
    {
        public Form activeForm = null; // Tracks the currently active form

        public void ShowForm(Form newForm)
        {
            // Hide the currently active form, if any
            if (activeForm != null)
            {
                activeForm.Hide();
            }

            // Set the new form as the active form
            activeForm = newForm;

            // Show the new form
            newForm.Show();
        }

        public Main()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e) // Logout button
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
                {
                    if (form != this) // Skip the Main form
                    {
                        form.Hide();
                    }
                }

                this.Hide();
                new login().Show();
            }
        }

        private void button5_Click_1(object sender, EventArgs e) // Medical Records button
        {
            MedicalRecordForm mdf = new MedicalRecordForm();
            ShowForm(mdf);
        }

        private void button1_Click(object sender, EventArgs e) // Patient button
        {
            Patient pt = new Patient();
            ShowForm(pt);
        }

        private void button3_Click(object sender, EventArgs e) // Dashboard button
        {
            Dashboard db = new Dashboard();
            ShowForm(db);
        }

        private void button7_Click(object sender, EventArgs e) // Doctor button
        {
            Doctor dt = new Doctor();
            ShowForm(dt);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Appointment ap = new Appointment();
            ShowForm(ap);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SearchForm searchForm = new SearchForm();
            ShowForm(searchForm);
        }

        private void button5_Click_2(object sender, EventArgs e)
        {
            AppointmentCalendarForm ac = new AppointmentCalendarForm();
            ShowForm(ac);
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            Bill b = new Bill();
            ShowForm(b);
        }
    }
}
