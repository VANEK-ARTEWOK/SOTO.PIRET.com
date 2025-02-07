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
        public string recall;
        public PictureBox picture;
        public Label label;

        public FILM(string _name, string _category, int _data, int _evaluation, int _time, string _recall )
        {
            name = _name;
            category = _category;
            data = _data;
            evaluation = _evaluation;
            time = _time;
            recall = _recall;
            picture = new PictureBox();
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
        FILM[] fILMs = new fILMs[chater]; 




           
        public startFORM()
        {
            InitializeComponent();

           static int chater = 12;

            fILMs[0] = new fILMs ("ОПЕРАЦЫЯ Ы И ДРУГИЕ ПРИКЛЮЧЕНИЯ ШУРИКА","советские",1965, 5 ,1.36,"ВЕЛИКОЛЕТНАЯ КАМЕДИЯ О ЖИЗНИ СОВЕТСКОГО СТУДЕНТАИ НЕ ТОЛЬКО" );
            fILMs[1] = new fILMs ("игра в кальмара", "сериалы ", 2021, 4, 1.03, "СЕРИАЛ О ИГРЕ СО СМЕРТЬЮ ПОЛУЧИТ ЛИ КИ ХУН ГЛАВНЫЙ ПРИЗ ИЛИ ПОГИБНЕТ В ОДНОЙ ИЗ ИГР УЗНАЙТЕ САМИ");
            fILMs[2] = new fILMs ("КРИК", "хорор", 1996, 4 ,1.51, "КАМЕДИЙНЫЙ ХОРОР О ЗАБАВНОМ УБИЙЦЕ СО СВОИМИ ТАРАКАНАМИ В ГОЛОВЕ");
            fILMs[3] = new fILMs ("АТАКА_МЕРТВЕЦОВОСОВЕЦ", "боевик", 2014, 3 ,0.23, "БОЕВИК ОСНОВАНЫЙ НА РЕАЛЬНЫХ СОБЫТИЯХ 1915 ГОДА");
            fILMs[4] = new fILMs ("НОВОБРАНЕЦ", "сериалы", 2018, 4, 0.43, "СЕРИАЛ О НОВЕНЬКОМ .НО НЕ МОЛОДОМ КОПЕ ");
            fILMs[5] = new fILMs ("КУХНЯ", "камедия ", 2012, 5, 0.25, "ВКУСНАЯ КАМЕДИЯ О РЕСТАРАНЕ (КЛОТ МАНЕ) И ЕГО РАБОТНИКАХ.......ДОСТУПО С ПОДПИСКИ Н_ТАЙМ");
            fILMs[6] = new fILMs ("ФНАФ", "хорор", 2024, 4, 1.50, "РАБОТА НАЧНЫМ ОХРАНИКОМ В ЗАБРОШЕНОЙ ПИЦЦЕРИИ ФАЗБЕРА РАЗВЕ НЕ ЛЕГКО .......ДОСТУПО С ПОДПИСКИ Н_ТАЙМ");
            fILMs[7] = new fILMs ("ТЕРМИНАТОР", "боевик", 1984, 5, 1.47, "БОЕВИК О ВАСТАНИИ МАШИН И ПУТИШЕСТВИЯХ ВО ВРЕМЕНИ ");
            fILMs[8] = new fILMs ("КЛИНОК РАССЕКАЮЩИЙ ДЕМОНОВ", "аниме", 2024, 4, 1.50, "ЗАХВАТЫВАЮЩАЯ САГА О ИСТРЕБИТЕЛЕ ДЕМОНОВ И ЕГО ДРУЗЬЯХ");
            fILMs[9] = new fILMs ("ТАКСИ", "боевик", 1998, 5, 1.30, "ИСТОРИЯ О НЕОБЫЧНОМ ТАКСИСТЕ КОТОРЫЙ СВЯЗАЛСЯ С ПРОБЛЕМАМИ");
            fILMs[10] = new fILMs ("СМЕШАРИКИ НАЧАЛО", "камедия", 2011, 5, 1.30, "ДЕТСКИЕ ПЕРСОНАЖИ ПОТЕРЯЛИСЬ В БОЛЬШОМ ГОРОДЕ ,ПРЕДЫСТОРИЯ ПИНА И КАПАТЫЧА ВСЕ ЖДЕТ ВАС ЗДЕСЬ.......ДОСТУПО С ПОДПИСКИ Н_ТАЙМ");
            fILMs[11] = new fILMs ("ЕРАЛАШ", "советские", 1972, 5, 0.12, "ВЕЛИКОЛЕТНЫЕ СМЕШНЫЕ И НЕ ТОЛЬКО ИСТОРИИ ПРО ДЕТЕЙ И ВЗРОСЛЫХ");
            fILMs[11] = new fILMs ("ДРАЙВ", "боевик", 2011, 5, 1.40, "БОЕВИК С РАЯНОМ ГОСЛИНГОМ И ТОННОЙ ФАНСЕРВИСА");
        } 

        private void startFORM_Load(object sender, EventArgs e)
        {
            int x = 37;
            int y = 25;
            for (int i = 0; i < chater; i++)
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
                if(x+250 > MainPanel.Width) { x = 30; y = 240; }
            
            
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
            for (int i=0; i< chater; i++) 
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

        private void button1_Click(object sender, EventArgs e)
        {
            int x = 30;
            int y = 25;
            for (int i = 0; i < chater; i++)
            {
                fILMs[i].picture.Visible = true;
                fILMs[i].label.Visible = true;
                if (NametextBox.Text != "" && !fILMs[i].name.Contains(NametextBox.Text))
                {
                    fILMs[i].picture.Visible = false;
                    fILMs[i].label.Visible = false;

                }
                if (CategoryComboBox.Text != "" && CategoryComboBox.Text != fILMs[i].category)
                {
                    fILMs[i].picture.Visible = false;
                    fILMs[i].label.Visible = false;

                }
                if (fILMs[i].picture.Visible)
                {
                    fILMs[i].picture.Location = new Point(x,y);
                    fILMs[i].label.Location = new Point(x,y,200);

                }
                x += 250;











            }
















        }

        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
   
        }
    }
}
