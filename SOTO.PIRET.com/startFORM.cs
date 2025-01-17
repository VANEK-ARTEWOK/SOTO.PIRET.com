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
    public struct FILM
    {
        public string name;
        public string category;
        public int data;
        public int evaluation;
        public float time;
        public int prise;
        public PictureBox picture;
        public Label label;

        public FILM(string _name, string _category, int _data, int _evaluation, int _time, int _prise)
        {
            name = _name;
            category = _category;
            data = _data;
            evaluation = _evaluation;
            time = _time;
            prise = _prise;
            picture = new PictureBox();
            picture.Load("../../pictures" + name + ".png");
            label = new Label();
            label.Text = name;


        }
   
    
    
    
    }           

    public partial class startFORMnotreg : Form
    {
        List<FILM> films = new<FILM>();




        public startFORMnotreg(string text_buttun)
        {
            InitializeComponent();

            films[0] = new FILM("операция ы и другие приключения шурика","советские",1965, 5 .1.36 );
            films[1] = new FILM("игра в кальмара", "сериалы ", 2021, 4, 1.03);
            films[2] = new FILM("крик", "хорор", 1996, 4 .1.51);
            films[3] = new FILM("атака мертвецов ОСОВЕЦ", "исторический боевик", 2014, 3 ,23);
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

        private void picFilm_Click(object sender, EventArgs e)
        {

            PictureBox pb = (PictureBox)sender;
            FILM frm = new FILM( Tag ToString);
            frm.Show();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        
                    
                    
                    
                    
        }

        private void Vxod_Click(object sender, EventArgs e)
        {

        }

        private void REGISTR_Click(object sender, EventArgs e)
        {
            RegistrForm registrForm = new RegistrForm();
            frm.ShowDiolog();
        }
    }
}
