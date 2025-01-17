using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SOTO.PIRET.com
{
    public partial class FILM : Form
    {
        public FILM(string name)
        {
            InitializeComponent();
            Text = name;
            FILMlabel.Text = name;
            FILMPictureBux.Load("../../pictures" + name);

        }

        private void FILMlabel_Click(object sender, EventArgs e)
        {

        }
    }
}
