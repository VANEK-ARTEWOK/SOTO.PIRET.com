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
    public partial class Film : Form
    {
        public Film(string name)
        {
            InitializeComponent();
            Text = name;
            Filmlabel.Text = name;
            FilmPictureBox.Load("../../pictures" + name);
            cotegory.Text = "Категория фильма" + films.category;


        }

        private void FILMlabel_Click(object sender, EventArgs e)
        {

        }
    }
}
