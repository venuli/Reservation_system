using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reservation_system
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void regb_Click(object sender, EventArgs e)
        {
            registation subform = new registation();
            subform.Show();
        }

        private void bookb_Click(object sender, EventArgs e)
        {
            booking subform = new booking();
            subform.Show();

        }

        private void roob_Click(object sender, EventArgs e)
        {
            manage subform = new manage();
            subform.Show();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
