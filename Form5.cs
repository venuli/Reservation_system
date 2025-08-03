using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reservation_system
{
    public partial class log : Form
    {
        public log()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            // Validate input fields
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                errorProvider1.SetError(textBox1, "Username is required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                errorProvider1.SetError(textBox2, "Password is required.");
                return;
            }

            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            try
            {
                con.Open();
                string query = "SELECT COUNT(1) FROM log WHERE username=@username AND password=@password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", textBox1.Text);
                cmd.Parameters.AddWithValue("@password", textBox2.Text);
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    MessageBox.Show("Login Successful!");
                    Form4 dashboard = new Form4();
                    this.Hide();
                    dashboard.Show();
                }
                else
                {
                    errorProvider1.SetError(textBox1, "Invalid username or password.");
                    errorProvider1.SetError(textBox2, "Invalid username or password.");
                    MessageBox.Show("Login Failed. Check your username and password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        
    }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();


            textBox1.Focus();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void log_Load(object sender, EventArgs e)
        {

        }
    }
}

