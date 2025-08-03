using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace reservation_system
{
    public partial class manage : Form
    {
        public manage()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            string sql1 = "SELECT * FROM room";

            SqlCommand com1 = new SqlCommand(sql1, con);

            SqlDataAdapter dap = new SqlDataAdapter(com1);
            DataSet ds = new DataSet();
            dap.Fill(ds);
            this.dataGridView1.DataSource = ds.Tables[0];

            string cs7 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            try
            {
                using (SqlConnection con7 = new SqlConnection(cs7))
                {
                    con7.Open();
                    string sql7 = "SELECT MAX(roomid) AS maxBid FROM room"; // Retrieve the maximum bid value
                    using (SqlCommand com7 = new SqlCommand(sql7, con7))
                    {
                        using (SqlDataReader dr7 = com7.ExecuteReader())
                        {
                            if (dr7.Read())
                            {
                                // Get the maximum bid and increment it by one
                                int nextBid = dr7["maxBid"] != DBNull.Value ? Convert.ToInt32(dr7["maxBid"]) + 1 : 1;
                                // Load the next bid into textBox2
                                ridtxt.Text = nextBid.ToString();
                            }
                            else
                            {
                                MessageBox.Show("No records found in the bookd table.");
                            }
                        }
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

            //add

            private void button1_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            
            SqlConnection con = new SqlConnection(cs);
            try { 
            //validate auto increment part
            /*if
                (!string.IsNullOrWhiteSpace(ridtxt.Text))
            {
                errorProvider1.SetError(ridtxt, "Room  ID will auto-increment. Please do not fill it in.");
                MessageBox.Show("Room ID will auto-increment. Please do not fill it in.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }*/
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                errorProvider1.SetError(textBox2, "Room type is required.");
                return;
            }
            else
            {
                errorProvider1.SetError(textBox2, "");
            }

            if (string.IsNullOrWhiteSpace(pricetxt.Text) || !decimal.TryParse(pricetxt.Text, out decimal price))
            {
                errorProvider1.SetError(pricetxt, "Valid price is required.");
                return;
            }
            else
            {
                errorProvider1.SetError(pricetxt, "");
            }



            con.Open();

            
            
                string sql = "INSERT INTO room(roomtype,price,status)VALUES(@roomtype,@price,@status)";
                SqlCommand com = new SqlCommand(sql, con);

                com.Parameters.AddWithValue("@roomtype", this.textBox2.Text);
                com.Parameters.AddWithValue("@status", this.comboBox1.Text);
                com.Parameters.AddWithValue("@price", price);
            int ret = com.ExecuteNonQuery();
                if (ret == 1)
                {
                    MessageBox.Show("Added sucessfully");
                    string sql1 = "SELECT * FROM room";
                    SqlCommand com1 = new SqlCommand(sql1, con);

                    SqlDataAdapter dap = new SqlDataAdapter(com1);
                    DataSet ds = new DataSet();
                    dap.Fill(ds);
                    this.dataGridView1.DataSource = ds.Tables[0];
                }
                con.Close();
                ridtxt.Text = "";
                textBox2.Text = "";
                pricetxt.Text = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        //update


        private void upbtn_Click(object sender, EventArgs e)
        {
            // Connection string to connect to the SQL Server database
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            try
            {

                // Validate Room ID
                if (string.IsNullOrWhiteSpace(ridtxt.Text))
                {
                    errorProvider1.SetError(ridtxt, "Room ID is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(ridtxt, "");
                }

                // Check if Room ID is numeric
                if (!Regex.IsMatch(ridtxt.Text, @"^\d+$"))
                {
                    errorProvider1.SetError(ridtxt, "Room ID must be numeric.");
                    return;
                }

                // Validate Room Type
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    errorProvider1.SetError(textBox2, "Room type is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(textBox2, "");
                }

                // Validate Price and check if it's a valid decimal
                if (string.IsNullOrWhiteSpace(pricetxt.Text) || !decimal.TryParse(pricetxt.Text, out decimal price))
                {
                    errorProvider1.SetError(pricetxt, "Valid price is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(pricetxt, "");
                }

                // Open the database connection
                con.Open();

                // Correct SQL UPDATE statement
                string sql = "UPDATE room SET roomtype = @roomtype, price = @price ,status=@status WHERE roomid = @roomid";
                SqlCommand com = new SqlCommand(sql, con);

                // Add parameters to the SQL command
                com.Parameters.AddWithValue("@roomid", this.ridtxt.Text);
                com.Parameters.AddWithValue("@roomtype", this.textBox2.Text);
                com.Parameters.AddWithValue("@status", this.comboBox1.Text);

                com.Parameters.AddWithValue("@price", price);

                // Execute the SQL command
                int ret = com.ExecuteNonQuery();
                if (ret == 1)
                {
                    // Show success message
                    MessageBox.Show("Updated successfully");

                    // Refresh the data grid view
                    string sql1 = "SELECT * FROM room";
                    SqlCommand com1 = new SqlCommand(sql1, con);
                    SqlDataAdapter dap = new SqlDataAdapter(com1);
                    DataSet ds = new DataSet();
                    dap.Fill(ds);
                    this.dataGridView1.DataSource = ds.Tables[0];
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {

                    // Close the database connection
                    con.Close();
                }
            }

            // Clear the input fields
            ridtxt.Text = "";
            textBox2.Text = "";
            pricetxt.Text = "";
        }

        

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void delebtn_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            
            if (string.IsNullOrWhiteSpace(ridtxt.Text))
            {
                errorProvider1.SetError(ridtxt, "Room ID is required.");
                return;
            }
            if (!Regex.IsMatch(ridtxt.Text, @"^\d+$"))
            {
                errorProvider1.SetError(ridtxt, "Room ID must be numeric.");
                return;


            }
            con.Open();

            string sql = "DELETE FROM room WHERE roomid = @roomid";
            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@roomid", this.ridtxt.Text);

            com.ExecuteNonQuery();
            MessageBox.Show("Delete Successful", "Information");

            // Load data to grid view
            string sql1 = "SELECT * FROM room";
            SqlCommand com1 = new SqlCommand(sql1, con);

            SqlDataAdapter dap = new SqlDataAdapter(com1);
            DataSet ds = new DataSet();
            dap.Fill(ds);
            this.dataGridView1.DataSource = ds.Tables[0];
            con.Close();

            ridtxt.Text = "";
            textBox2.Text = "";
            pricetxt.Text = "";
            comboBox1.Text = "";
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void canbtn_Click(object sender, EventArgs e)
        {
            /*ridtxt.Clear();
            comboBox1.SelectedItem = null;
            textBox2.SelectedItem = null;

            pricetxt.Clear();*/
            // Connection string to connect to the SQL Server database
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            try
            {

                // Validate Room ID
                if (string.IsNullOrWhiteSpace(ridtxt.Text))
                {
                    errorProvider1.SetError(ridtxt, "Room ID is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(ridtxt, "");
                }

                // Check if Room ID is numeric
                if (!Regex.IsMatch(ridtxt.Text, @"^\d+$"))
                {
                    errorProvider1.SetError(ridtxt, "Room ID must be numeric.");
                    return;
                }

                // Validate Room Type
               /* if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    errorProvider1.SetError(textBox2, "Room type is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(textBox2, "");
                }*/

                // Validate Price and check if it's a valid decimal
               /* if (string.IsNullOrWhiteSpace(pricetxt.Text) || !decimal.TryParse(pricetxt.Text, out decimal price))
                {
                    errorProvider1.SetError(pricetxt, "Valid price is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(pricetxt, "");
                }*/

                // Open the database connection
                con.Open();

                // Correct SQL UPDATE statement
                string sql = "UPDATE room SET status=@status WHERE roomid = @roomid";
                SqlCommand com = new SqlCommand(sql, con);

                // Add parameters to the SQL command
                com.Parameters.AddWithValue("@roomid", this.ridtxt.Text);
                //com.Parameters.AddWithValue("@roomtype", this.textBox2.Text);
                com.Parameters.AddWithValue("@status", this.comboBox1.Text);

                //om.Parameters.AddWithValue("@price", price);

                // Execute the SQL command
                int ret = com.ExecuteNonQuery();
                if (ret == 1)
                {
                    // Show success message
                    MessageBox.Show("Updated successfully");

                    // Refresh the data grid view
                    string sql1 = "SELECT * FROM room";
                    SqlCommand com1 = new SqlCommand(sql1, con);
                    SqlDataAdapter dap = new SqlDataAdapter(com1);
                    DataSet ds = new DataSet();
                    dap.Fill(ds);
                    this.dataGridView1.DataSource = ds.Tables[0];
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {

                    // Close the database connection
                    con.Close();
                }
            }



        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
