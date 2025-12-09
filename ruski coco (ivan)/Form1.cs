using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ruski_coco__ivan_.folderformodel;

namespace ruski_coco__ivan_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static Model1 Model1 = new Model1();

        List<motorbikes_ivan> Motorbikes = Model1.motorbikes_ivan.ToList();
        int accnumber = 0;

        private void loading()
        {
            userControl11.Fill(Motorbikes[accnumber]);
            userControl12.Fill(Motorbikes[accnumber + 1]);
        }

        private void loading(bool Incr)
        {
            if (Incr == true && Motorbikes.Count > accnumber + 2)
                accnumber++;
            else if (Incr == false && 0 <= accnumber - 1)
                accnumber--;
            else
                return;

            loading();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            loading(false);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loading(true);
        }

        private void mainform_load(object sender, EventArgs e)
        {
            loading();
        }
    }
}
