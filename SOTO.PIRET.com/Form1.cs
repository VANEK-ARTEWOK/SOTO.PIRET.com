using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOTO.PIRET.com
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void START_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            startFORMnotreg startFORM = new startFORMnotreg(btn.Text);
         startFORM.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
          
        }

        private void ADMIN_Click(object sender, EventArgs e)
        {
          AdminForm adminForm = new AdminForm();
          adminForm.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
