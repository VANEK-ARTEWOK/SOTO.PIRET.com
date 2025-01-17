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
    public partial class startFORMnotreg : Form
    {
        public startFORMnotreg(string text_buttun)
        {
            InitializeComponent();

            label1.Text = "зачем ты нажал"+ text_buttun + "?";
        }

        private void startFORM_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
