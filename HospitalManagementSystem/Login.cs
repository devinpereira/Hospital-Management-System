namespace HospitalManagementSystem
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "user" && txtPassword.Text == "user@123")
            {
                this.Hide();
                new Main().Show();
                new Dashboard().Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }

  
    }
}
