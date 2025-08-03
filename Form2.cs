using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace reservation_system
{
    public partial class booking : Form
    {
        public booking()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            string sql = "SELECT price FROM combor WHERE roomty=@roomty";
            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@roomty", this.rtypcom.Text);
            SqlDataReader dr = com.ExecuteReader();
            dr.Read();
            this.pricetxt.Text = dr.GetValue(0).ToString();
            con.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        

        private void booking_Load(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            string sql = "SELECT roomid FROM room";
            SqlCommand com = new SqlCommand(sql, con);
            SqlDataReader dr = com.ExecuteReader();
            while (dr.Read())
            {
                this.cb2.Items.Add(dr.GetValue(0));
            }
            con.Close();
            string cs1 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con1 = new SqlConnection(cs1);
            con1.Open();
            string sql1 = "SELECT custid FROM regi";
            SqlCommand com1 = new SqlCommand(sql1, con1);
            SqlDataReader dr1 = com1.ExecuteReader();
            while (dr1.Read())
            {
                this.cb3.Items.Add(dr1.GetValue(0)); // Corrected here
            }
            con1.Close();

            string cs3 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con3 = new SqlConnection(cs3);
            con1.Open();
            //string sql1 = "SELECT custid FROM regi";
            string sql4 = "SELECT * FROM regi";
            using (SqlCommand com4 = new SqlCommand(sql4, con))
            {
                SqlDataAdapter dap = new SqlDataAdapter(com4);
                DataSet ds = new DataSet();
                dap.Fill(ds);
                this.dataGridView1.DataSource = ds.Tables[0];
            }
            string cs5 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con5 = new SqlConnection(cs5);
            con5.Open();
            string sql5 = "SELECT * FROM room WHERE status=@status";

            using (SqlCommand com5 = new SqlCommand(sql5, con5))
            {
                // Set the parameter value to "not occupied"
                com5.Parameters.AddWithValue("@status", "not occupied");

                SqlDataAdapter dap = new SqlDataAdapter(com5);
                DataSet ds = new DataSet();
                dap.Fill(ds);
                this.dataGridView3.DataSource = ds.Tables[0];
            }
            string cs4 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con4 = new SqlConnection(cs4);
            con4.Open();
            string sql6 = "SELECT * FROM bookd";

            using (SqlCommand com4 = new SqlCommand(sql6, con3))
            {
                // Set the parameter value to "not occupied"
                //com4.Parameters.AddWithValue("@status", "Occupied");

                SqlDataAdapter dap = new SqlDataAdapter(com4);
                DataSet ds = new DataSet();
                dap.Fill(ds);
                this.dataGridView2.DataSource = ds.Tables[0];
            }
            con4.Close();
            string cs7 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            try
            {
                using (SqlConnection con7 = new SqlConnection(cs7))
                {
                    con7.Open();
                    string sql7 = "SELECT MAX(bid) AS maxBid FROM bookd"; // Retrieve the maximum bid value
                    using (SqlCommand com7 = new SqlCommand(sql7, con7))
                    {
                        using (SqlDataReader dr7 = com7.ExecuteReader())
                        {
                            if (dr7.Read())
                            {
                                // Get the maximum bid and increment it by one
                                int nextBid = dr7["maxBid"] != DBNull.Value ? Convert.ToInt32(dr7["maxBid"]) + 1 : 1;
                                // Load the next bid into textBox2
                                textBox2.Text = nextBid.ToString();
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
        private void updatebtn_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string sql = "UPDATE bookd SET totbill=@totbill, checkoutdate=@checkoutdate, status=@status,roomid=@roomid WHERE bid=@bid";
                    using (SqlCommand com = new SqlCommand(sql, con))
                    {
                        // Validate Book ID
                        if (!int.TryParse(textBox2.Text, out int bid))
                        {
                            errorProvider1.SetError(textBox2, "Valid book ID is required.");
                            return;
                        }
                        else
                        {
                            errorProvider1.SetError(textBox2, "");
                        }
                        //validate room id
                        if (!int.TryParse(cb2.Text, out int roomid))
                        {
                            errorProvider1.SetError(cb2, "Valid room ID is required.");
                            return;
                        }
                        else
                        {
                            errorProvider1.SetError(cb2, "");
                        }

                        // Validate Total Bill
                        if (!double.TryParse(textBox1.Text, out double totbill))
                        {
                            errorProvider1.SetError(textBox1, "Valid total bill is required.");
                            return;
                        }
                        else
                        {
                            errorProvider1.SetError(textBox1, "");
                        }
                        //validate status
                        if (string.IsNullOrWhiteSpace(comboBox1.Text))
                        {
                            errorProvider1.SetError(comboBox1, "status is required.");
                            return;
                        }
                        else
                        {
                            errorProvider1.SetError(comboBox1, "");
                        }
                        // Validate Customer ID
                        if (!int.TryParse(cb3.Text, out int customerId))
                        {
                            errorProvider1.SetError(cb3, "Valid customer ID is required.");
                            return;
                        }
                        else
                        {
                            errorProvider1.SetError(cb3, "");
                        }

                        // Add parameters to the SQL command
                        com.Parameters.AddWithValue("@bid", bid);
                        com.Parameters.AddWithValue("@roomid", roomid);
                        com.Parameters.AddWithValue("@status", comboBox1.Text);
                        com.Parameters.AddWithValue("@totbill", totbill); // Corrected to use totbill
                        com.Parameters.AddWithValue("@checkoutdate", outpicker.Value);

                        // Execute the SQL command
                        int ret = com.ExecuteNonQuery();
                        if (ret == 1)
                        {
                            MessageBox.Show("Updated successfully");

                            // Refresh the data grid view
                            string sql1 = "SELECT * FROM bookd";
                            using (SqlCommand com1 = new SqlCommand(sql1, con))
                            {
                                SqlDataAdapter dap = new SqlDataAdapter(com1);
                                DataSet ds = new DataSet();
                                dap.Fill(ds);
                                dataGridView2.DataSource = ds.Tables[0];
                            }
                        }
                    }

                    // Clear input fields
                    rtypcom.Text = "";
                    inpicker.Value = DateTime.Now;
                    outpicker.Value = DateTime.Now;
                    textBox1.Text = "";
                    comboBox1.Text = "";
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

            private void bookbtn_Click(object sender, EventArgs e)
        {
            
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            using (SqlConnection con = new SqlConnection(cs))
            {
                //validate room type
                
                if (string.IsNullOrWhiteSpace(rtypcom.Text))
                {
                    errorProvider1.SetError(rtypcom, "Room type is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(rtypcom, "");
                }
                //validate status
                if (string.IsNullOrWhiteSpace(comboBox1.Text))
                {
                    errorProvider1.SetError(comboBox1, "status is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(comboBox1, "");
                }
                



                // Validate Total Bill
                if (!double.TryParse(textBox1.Text, out double totbill))
                {
                    errorProvider1.SetError(textBox1, "Valid total bill is required.click calculate button to fill it.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(textBox1, "");
                }
                // Validate Customer ID
                if (!int.TryParse(cb3.Text, out int customerId))
                {
                    errorProvider1.SetError(cb3, "Valid customer ID is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(cb3, "");
                }
                // Validate Room ID
                if (!int.TryParse(cb2.Text, out int roomId))
                {
                    errorProvider1.SetError(cb2, "Valid room ID is required.");
                    return;
                }
                else
                {
                    errorProvider1.SetError(cb2, "");
                }





                con.Open();
                string sql = "INSERT INTO bookd(custid,roomid,roomtype,checkindate,checkoutdate,price,totbill) VALUES (@custid,@roomid,@roomtype, @checkindate, @checkoutdate,@price, @totbill)";
                using (SqlCommand com = new SqlCommand(sql, con))
                {
                    com.Parameters.AddWithValue("@custid", this.cb3.Text);
                    com.Parameters.AddWithValue("@roomid", this.cb2.Text);
                    com.Parameters.AddWithValue("@roomtype", this.rtypcom.Text);
                    com.Parameters.AddWithValue("@status", this.comboBox1.Text);
                    com.Parameters.AddWithValue("@price", this.pricetxt.Text);

                    DateTime dateValue;
                    if (DateTime.TryParse(this.inpicker.Text, out dateValue))
                    {
                        com.Parameters.AddWithValue("@checkindate", dateValue);
                    }
                    else
                    {
                        MessageBox.Show("Invalid check-in date");
                        return;
                    }
                    {
                        errorProvider1.SetError(inpicker, "");
                    }


                    DateTime dateValue1;
                    if (DateTime.TryParse(this.outpicker.Text, out dateValue1))
                    {
                        com.Parameters.AddWithValue("@checkoutdate", dateValue1);
                    }
                    else
                    {
                        MessageBox.Show("Invalid check-out date");
                        return;
                    }
                    {
                        errorProvider1.SetError(outpicker, "");
                    }


                    /* if (!string.IsNullOrWhiteSpace(this.rnumtxt.Text) && int.TryParse(this.rnumtxt.Text, out int numofRooms))
                     {
                         com.Parameters.AddWithValue("@numofroom", numofRooms);
                     }
                     else
                     {
                         MessageBox.Show("Invalid number of rooms");
                         return;
                     }*/
                    //com.Parameters.AddWithValue("@numofroom", Convert.ToInt32(this.rnumtxt.Text));

                    if (decimal.TryParse(this.textBox1.Text, out decimal totalBill))
                    {
                        com.Parameters.AddWithValue("@totbill", totalBill);
                    }
                    else
                    {
                        MessageBox.Show("Invalid total bill");
                        return;
                    }

                    int ret = com.ExecuteNonQuery();
                    if (ret == 1)
                    {
                        MessageBox.Show("Booking successful");

                        // Populate DataGridView
                        string sql1 = "SELECT * FROM bookd";
                        using (SqlCommand com1 = new SqlCommand(sql1, con))
                        {
                            SqlDataAdapter dap = new SqlDataAdapter(com1);
                            DataSet ds = new DataSet();
                            dap.Fill(ds);
                            this.dataGridView2.DataSource = ds.Tables[0];
                        }
                    }
                }

            }
            string cs1 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            try
            {
                using (SqlConnection con1 = new SqlConnection(cs1))
                {
                    con1.Open();
                    string sql1 = "UPDATE room SET status = @status WHERE roomid = @roomid";
                    using (SqlCommand com = new SqlCommand(sql1, con1))
                    {
                        // Validate Room ID
                        if (!int.TryParse(cb2.Text, out int roomid))
                        {
                            errorProvider1.SetError(cb2, "Valid room ID is required.");
                            return;
                        }
                        else
                        {
                            errorProvider1.SetError(cb2, "");
                        }

                        // Set the parameters for the SQL command
                        com.Parameters.AddWithValue("@roomid", roomid);
                        com.Parameters.AddWithValue("@status", comboBox1.Text); // Correctly retrieve the status value

                        int ret = com.ExecuteNonQuery();
                        if (ret == 1)
                        {
                            MessageBox.Show("Updated successfully");

                            // Refresh the data grid view
                            /*string sql2 = "SELECT * FROM room";
                            using (SqlCommand com1 = new SqlCommand(sql2, con1))
                            {
                                SqlDataAdapter dap = new SqlDataAdapter(com1);
                                DataSet ds = new DataSet();
                                dap.Fill(ds);
                                dataGridView1.DataSource = ds.Tables[0];
                            }*/
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }



            // Clear the input fields
            rtypcom.Text = "";
            inpicker.Text = "";
            outpicker.Text = "";
           // rnumtxt.Text = "";
            textBox1.Text = "";
            comboBox1.Text = "";

            string cs5 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con5 = new SqlConnection(cs5);
            con5.Open();
            string sql5 = "SELECT * FROM room WHERE status=@status";

            using (SqlCommand com5 = new SqlCommand(sql5, con5))
            {
                // Set the parameter value to "not occupied"
                com5.Parameters.AddWithValue("@status", "not occupied");

                SqlDataAdapter dap = new SqlDataAdapter(com5);
                DataSet ds = new DataSet();
                dap.Fill(ds);
                this.dataGridView3.DataSource = ds.Tables[0];
            }
            string cs3 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con3 = new SqlConnection(cs3);
            con3.Open();
            string sql3 = "SELECT * FROM bookd";

            using (SqlCommand com3 = new SqlCommand(sql3, con3))
            {
                // Set the parameter value to "not occupied"
               // com3.Parameters.AddWithValue("@status", "Occupied");

                SqlDataAdapter dap = new SqlDataAdapter(com3);
                DataSet ds = new DataSet();
                dap.Fill(ds);
                this.dataGridView2.DataSource = ds.Tables[0];
            }
            con3.Close();

        }


        private void button4_Click(object sender, EventArgs e)
        {
            //validate fields
            // Parse input values
            if (!decimal.TryParse(pricetxt.Text, out decimal price) ||
               // !int.TryParse(rnumtxt.Text, out int rooms) ||
                !DateTime.TryParse(inpicker.Text, out DateTime checkIn) ||
                !DateTime.TryParse(outpicker.Text, out DateTime checkOut))
            {
                MessageBox.Show("Invalid input check the all fields");
                return;
            }

            // Validate that check-out date is after check-in date
            if (checkOut <= checkIn)
            {
                MessageBox.Show("Check-out date must be after check-in date.");
                return;
            }

            // Calculate total bill
            TimeSpan duration = checkOut - checkIn;
            decimal totalBill = price * (decimal)duration.TotalDays;

            // Display the result
            textBox1.Text = $"{totalBill}";
            
        
    }

        private void pricetxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            try { 
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string sql = "DELETE FROM bookd WHERE cusid = @cusid";
                using (SqlCommand com = new SqlCommand(sql, con))
                {
                    if (int.TryParse(this.cb2.Text, out int cusid))
                    {
                        com.Parameters.AddWithValue("@cusid", cusid);
                    }
                    else
                    {
                        MessageBox.Show("Enter a valid customer ID");
                        return;
                    }
                    //validate and set error provider
                    if (string.IsNullOrWhiteSpace(cb2.Text))
                    {
                        errorProvider1.SetError(cb2, "Customer  ID is required.");
                        return;
                    }
                    //validate correct formate of customer id
                    if (!Regex.IsMatch(cb2.Text, @"^\d+$"))
                    {
                        errorProvider1.SetError(cb2, "Customer ID must be numeric.");
                        return;


                    }

                    com.ExecuteNonQuery();
                    MessageBox.Show("Cancel Successful", "Information");
                }

                // Load data to grid view
                string sql1 = "SELECT * FROM bookd";
                using (SqlCommand com1 = new SqlCommand(sql1, con))
                {
                    SqlDataAdapter dap = new SqlDataAdapter(com1);
                    DataSet ds = new DataSet();
                    dap.Fill(ds);
                    this.dataGridView1.DataSource = ds.Tables[0];
                }

                con.Close();

                // Clear the input fields
                cb2.Text = "";
                rtypcom.Text = "";
                outpicker.Text = "";
                //rnumtxt.Text = "";
                textBox1.Text = "";
                comboBox1.Text = "";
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

        private void cutxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rtypcom_TextChanged(object sender, EventArgs e)
        {

        }

        private void cb2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cs6 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con2 = new SqlConnection(cs6);
            con2.Open();
            string sql2 = "SELECT roomtype FROM room WHERE roomid=@roomid";
            using (SqlCommand com2 = new SqlCommand(sql2, con2))
            {

                int roomId = Convert.ToInt32(cb2.SelectedItem);

                // Set the parameter value for @roomid
                com2.Parameters.AddWithValue("@roomid", roomId);

                using (SqlDataReader dr2 = com2.ExecuteReader())
                {
                    if (dr2.Read())
                    {
                        // Load the roomtype into rtypcom textbox
                        this.rtypcom.Text = dr2.GetValue(0).ToString();
                    }
                }
            }
            con2.Close();
            string cs7 = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
            SqlConnection con7 = new SqlConnection(cs7);
            con7.Open();
            string sql7 = "SELECT price FROM room WHERE roomid=@roomid";
            using (SqlCommand com7 = new SqlCommand(sql7, con7))
            {

                int roomId = Convert.ToInt32(cb2.SelectedItem);

                // Set the parameter value for @roomid
                com7.Parameters.AddWithValue("@roomid", roomId);

                using (SqlDataReader dr7 = com7.ExecuteReader())
                {
                    if (dr7.Read())
                    {
                        // Load the roomtype into rtypcom textbox
                        this.pricetxt.Text = dr7.GetValue(0).ToString();
                    }
                }
            }
            con7.Close();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form8 rept = new Form8();
            rept.Show();
        }
    }
}
