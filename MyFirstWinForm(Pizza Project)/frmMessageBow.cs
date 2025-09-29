using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirstWinForm
{
    public partial class frmMessageBow: Form
    {
        public frmMessageBow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hani Arabiat");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hani Arabiat","Fuck You");
        }

        private void button3_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("Are u Sure ? ", "Confirm",MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //Do Something
                MessageBox.Show("User Pressed Ok");
            }
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are u Sure ? ", "Confirm", MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
            {
                //Do Something
                MessageBox.Show("User Pressed Ok");
            }
        }

   
    }
}