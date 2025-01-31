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
            try
            {
                picture.Load("../../pictures" + name + ".png");
            }
            catch (Exception) 
            {
                

                 


            } 
            
            
             
             label = new Label();
            label.Text = name;


        }
   
    
    
    
    }           

    public partial class startFORMnotreg : Form
    {
        FILM[] fILMs = new FILM[8]; 




           
        public startFORMnotreg()
        {
            InitializeComponent();
            
            fILMs[0] = new FILM("ОПЕРАЦЫЯ Ы И ДРУГИЕ ПРИКЛЮЧЕНИЯ ШУРИКА","советские",1965, 5 ,1.36 );
            fILMs[1] = new FILM("игра в кальмара", "сериалы ", 2021, 4, 1.03);
            fILMs[2] = new FILM("КРИК", "хорор", 1996, 4 ,1.51);
            fILMs[3] = new FILM("АТАКА_МЕРТВЕЦОВОСОВЕЦ", "исторический боевик", 2014, 3 ,0.23);
            fILMs[4] = new FILM("НОВОБРАНЕЦ", "сериалы", 2018, 4, 0.43);
            fILMs[5] = new FILM("КУХНЯ", "камедия ", 2012, 5, 0.25);
            fILMs[6] = new FILM("ФНАФ", "хорор", 2024, 4, 1.50);
            fILMs[7] = new FILM("ТЕРМИНАТОР", "боевик", 1984, 5, 1.47);
        
        } 

        private void startFORM_Load(object sender, EventArgs e)
        {
            int x = 37;
            int y = 25;
            for (int i = 0; i < 5; i++)
            {

                fILMs[i].picture.Location = new Point(x, 149);
                fILMs[i].picture.Size = new Size(185, 274);
                fILMs[i].picture.SizeMode = PictureBoxSizeMode.Zoom ;
                fILMs[i].picture.Click += new EventHandler(this.picFilm_Click);
                MainPanel.Controls.Add(fILMs[i].picture);

                fILMs[i].label.Location = new Point(x, 437);
                fILMs[i].label.Size = new Size(289, y);
                MainPanel.Controls.Add(fILMs[i].label);
                x += 290;
                if(x+250 > MainPanel.Width) { x = 30; y = 240 }
            
            
            }
                    
                    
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
            for (int i=0; i<8; i++) 
            { if (pb.Tag == fILMs[i].name) 
                {
                    FILM frm = new FILM(Tag.ToString());
                    frm.Show();
                } 
            }

            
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
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
