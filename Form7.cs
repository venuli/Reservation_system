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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            try
            {
                this.crystalReportViewer1.ReportSource = @"C:\Users\ASUS\source\repos\reservation_system\reservation_system\CrystalReport2.rpt";
                string cs = @"Data Source=LAPTOP-2H62SV71;Initial Catalog=reservation;Integrated Security=true";
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                string sql = "SELECT * FROM regi";
                SqlCommand com = new SqlCommand(sql, con); // Corrected the SqlCommand constructor
                SqlDataAdapter dop = new SqlDataAdapter(com);
                DataSet ds = new DataSet();
                dop.Fill(ds);
                CrystalReport2 rpt = new CrystalReport2();
                rpt.Load(@"C:\Users\ASUS\source\repos\reservation_system\reservation_system\CrystalReport2.rpt"); // Removed extra space
                rpt.SetDataSource(ds.Tables[0]);
                this.crystalReportViewer1.ReportSource = rpt; // Corrected the assignment
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
