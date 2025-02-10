using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace SOTO.PIRET.com
{
    public struct FILM
    {
        public string name;
        public string category;
        public int data;
        public int evaluation;
        public string time;

        public PictureBox picture;
        public Label label;

        public FILM(string _name, string _category, int _data, int _evaluation, string _time)
        {
            name = _name;
            category = _category;
            data = _data;
            evaluation = _evaluation;
            time = _time;
            PictureBox pictureBox = new PictureBox();
            picture = pictureBox;
            label = new Label();
            try
            {
                picture.Load("../../pictures" + name + ".png");
            }
            catch (Exception)
            {





            }






        }
    }

    public partial class startFORMnotreg : Form
    {

        public static List<FILM> films = new List<FILM>();




        public startFORM()
        {
            InitializeComponent();

            int count = 12;

            FILM[] films = new films[count];

            films.Clear();
            string[] strs = System.IO.File.ReadAllLines("../../../films.txt");
            
            foreach (string str in strs)
            {
                string parts = str.Split.(new string[] { ", " }, StringSplitOptions.None);
                FILM films = new FILM(parts[0], parts[1]
                                     , Convert.ToInt32(parts[2])
                                     , Convert.ToInt32(parts[3])
                                     , parts[4] );
            }

                films.Add(films);
        }

            void startFORM_Load(object sender, EventArgs e)
            {
                int x = 37;
                int y = 25;
                for (int i = 0; i < count; i++)
                {

                    films[i].picture.Location = new Point(x, 149);
                    films[i].picture.Size = new Size(185, 274);
                    films[i].picture.SizeMode = PictureBoxSizeMode.Zoom;
                    films[i].picture.Click += new EventHandler(this.picFilm_Click);
                    MainPanel.Controls.Add(films[i].picture);

                    films[i].label.Location = new Point(x, 437);
                    films[i].label.Size = new Size(289, y);
                    MainPanel.Controls.Add(films[i].label);
                    x += 290;
                    if (x + 250 > MainPanel.Width) { x = 30; y = 240; }


                }


            }

            void label1_Click(object sender, EventArgs e)
            {

            }

            void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
            {

            }

            void picFilm_Click(object sender, EventArgs e)
            {

                PictureBox pb = (PictureBox)sender;
                for (int i = 0; i < ; i++)
                { if (pb.Tag == films[i].name)
                    {
                        FILM frm = new films(Tag.ToString());
                        frm.ShowDialog[];
                    }
                }


            }

            void label1_Click_1(object sender, EventArgs e)
            {

            }

            void button2_Click(object sender, EventArgs e)
            {






            }

            void Vxod_Click(object sender, EventArgs e)
            {

            }

            void REGISTR_Click(object sender, EventArgs e)
            {
                RegistrForm registrForm = new RegistrForm();

            }

            void panel1_Paint(object sender, PaintEventArgs e)
            {

            }

            void button1_Click(object sender, EventArgs e)
            {
                int x = 30;
                int y = 25;
                for (int i = 0; i < count; i++)
                {
                    films[i].picture.Visible = true;
                    films[i].label.Visible = true;
                    if (NametextBox.Text != "" && !films[i].name.Contains(NametextBox.Text))
                    {
                        films[i].picture.Visible = false;
                        films[i].label.Visible = false;

                    }
                    if (CategoryComboBox.Text != "" && CategoryComboBox.Text != films[i].category)
                    {
                        films[i].picture.Visible = false;
                        films[i].label.Visible = false;

                    }
                    if (films[i].picture.Visible)
                    {
                        films[i].picture.Location = new Point(x, y);
                        films[i].label.Location = new Point(x, y, 200);

                    }
                    x += 250;











                }
















            }

            void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            void MainPanel_Paint(object sender, PaintEventArgs e)
            {

            }

            void button1_Resize(object sender, EventArgs e)
            {

            }

            void MainPanel_Resize(object sender, EventArgs e)
            {
                button1_Click(null, null);
            }
        }
    } 
