using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace reservation_system
{
    public partial class registation : Form
    {
        public registation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            try { 
            SqlConnection con = new SqlConnection(cs);
            con.Open();

                //validate auto increment part
               /* if
                (!string.IsNullOrWhiteSpace(custxt.Text))
                {
                    errorProvider1.SetError(custxt, "Customer ID will auto-increment. Please do not fill it in.");
                    MessageBox.Show("Customer ID will auto-increment. Please do not fill it in.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                errorProvider1.Clear();*/

                // Validate input fields
                if (string.IsNullOrWhiteSpace(nametxt.Text))
                {
                    errorProvider1.SetError(nametxt, "Name is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(adresstxt.Text))
                {
                    errorProvider1.SetError(adresstxt, "Address is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(phonetxt.Text))
                {
                    errorProvider1.SetError(phonetxt, "Phone number is required.");
                    return;
                }
                    if (!Regex.IsMatch(phonetxt.Text, @"^\d+$"))
                    {
                        errorProvider1.SetError(phonetxt, "Phone number must be numeric.");
                        return;


                    }
                if (string.IsNullOrWhiteSpace(emailtxt.Text))
                {
                    errorProvider1.SetError(emailtxt, "Email is required.");
                    return;
                }
                    if (!Regex.IsMatch(emailtxt.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    {
                        errorProvider1.SetError(emailtxt, "Invalid email format.");
                        return;
                    }

                    if (nametxt.Text == "" || adresstxt.Text == "" || phonetxt.Text == ""||emailtxt.Text=="")
            {
                MessageBox.Show("Invalid input. Please fill in all required fields.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            
            else
            {
                string sql = "INSERT INTO regi(name,adress,phone,email)VALUES(@name,@adress,@phone,@email)";
                SqlCommand com = new SqlCommand(sql, con);

                com.Parameters.AddWithValue("@name", this.nametxt.Text);
                com.Parameters.AddWithValue("@adress", this.adresstxt.Text);
                com.Parameters.AddWithValue("@phone", this.phonetxt.Text);
                com.Parameters.AddWithValue("@email", this.emailtxt.Text);


                int ret = com.ExecuteNonQuery();
                if (ret == 1)
                {
                    MessageBox.Show("Added sucessfully");
                    string sql1 = "SELECT * FROM regi";
                    SqlCommand com1 = new SqlCommand(sql1, con);

                    SqlDataAdapter dap = new SqlDataAdapter(com1);
                    DataSet ds = new DataSet();
                    dap.Fill(ds);
                    this.grid.DataSource = ds.Tables[0];
                }
                con.Close();
                nametxt.Text = "";
                adresstxt.Text = "";
                phonetxt.Text = "";
                emailtxt.Text = "";
            }
        }
            catch (Exception ex)
            {
                
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void registation_Load(object sender, EventArgs e)
        {



            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            using (SqlConnection con = new SqlConnection(cs))
            {
                // Open the database connection
                con.Open();

                // SQL query to select all records from the 'regi' table
                string sql1 = "SELECT * FROM regi";
                SqlCommand com1 = new SqlCommand(sql1, con);

                // Fill the DataSet with the results of the SQL query
                SqlDataAdapter dap = new SqlDataAdapter(com1);
                DataSet ds = new DataSet();
                dap.Fill(ds);

                // Bind the DataSet to the DataGridView
                this.grid.DataSource = ds.Tables[0];

            }
            string cs2 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con2 = new SqlConnection(cs2);
            con2.Open();
            string sql2 = "SELECT (MAX(custid)) + 1 FROM regi";
            using (SqlCommand com2 = new SqlCommand(sql2, con2))
            {
                using (SqlDataReader dr2 = com2.ExecuteReader())
                {
                    if (dr2.Read())
                    {
                        this.custxt.Text = dr2.GetValue(0).ToString();
                    }
                }
            }
            con2.Close();

        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            { 
                nametxt.Clear();
                adresstxt.Clear();
                phonetxt.Clear();
                emailtxt.Clear();
                custxt.Clear();
            }
        }

        private void phonetxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            

            
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                // Validate input fields
                if (string.IsNullOrWhiteSpace(custxt.Text))
                {
                    errorProvider1.SetError(custxt, "Customer ID is required.");
                    return;
                }
                if (!Regex.IsMatch(custxt.Text, @"^\d+$"))
                {
                    errorProvider1.SetError(custxt, "Customer ID ID must be numeric.");
                    return;


                }
                if (string.IsNullOrWhiteSpace(nametxt.Text))
                {
                    errorProvider1.SetError(nametxt, "Name is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(adresstxt.Text))
                {
                    errorProvider1.SetError(adresstxt, "Address is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(phonetxt.Text))
                {
                    errorProvider1.SetError(phonetxt, "Phone number is required.");
                    return;
                }
                //check correct formate
                if (!Regex.IsMatch(phonetxt.Text, @"^\d+$"))
                {
                    errorProvider1.SetError(phonetxt, "Phone number must be numeric.");
                    return;


                }
                if (string.IsNullOrWhiteSpace(emailtxt.Text))
                {
                    errorProvider1.SetError(emailtxt, "Email is required.");
                    return;
                }
                //check correct formate
                if (!Regex.IsMatch(emailtxt.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    errorProvider1.SetError(emailtxt, "Invalid email format.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(nametxt.Text) || string.IsNullOrWhiteSpace(adresstxt.Text) ||
                string.IsNullOrWhiteSpace(phonetxt.Text) || string.IsNullOrWhiteSpace(emailtxt.Text) ||
                string.IsNullOrWhiteSpace(custxt.Text))
                {
                    // Error Provider: Show error message if any required fields are empty
                    MessageBox.Show("Invalid input. Please fill in all required fields.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                    string sql = "UPDATE regi SET  name=@name, adress=@adress, phone=@phone, email=@email WHERE custid=@custid";
                using (SqlCommand com = new SqlCommand(sql, con))
                {
                    com.Parameters.AddWithValue("@name", this.nametxt.Text);
                    com.Parameters.AddWithValue("@adress", this.adresstxt.Text);
                    com.Parameters.AddWithValue("@phone", this.phonetxt.Text);
                    com.Parameters.AddWithValue("@email", this.emailtxt.Text);
                    com.Parameters.AddWithValue("@custid", this.custxt.Text);


                    int ret = com.ExecuteNonQuery();
                    if (ret == 1)
                    {
                        MessageBox.Show("Updated successfully");
                        
                        string sql1 = "SELECT * FROM regi";
                        SqlCommand com1 = new SqlCommand(sql1, con);

                        SqlDataAdapter dap = new SqlDataAdapter(com1);
                        DataSet ds = new DataSet();
                        dap.Fill(ds);
                        this.grid.DataSource = ds.Tables[0];
                    }
                    con.Close();
                    nametxt.Text = "";
                    adresstxt.Text = "";
                    phonetxt.Text = "";
                    emailtxt.Text = "";
                }
            }
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rpt1_Click(object sender, EventArgs e)
        {
           // Form7 report = new Form7();
            //report.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form7 report = new Form7();
            report.Show();

        }
    }
        
}
    
