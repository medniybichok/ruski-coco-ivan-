using ruski_coco__ivan_.folderformodel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ruski_coco__ivan_
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        public void Fill(motorbikes_ivan Motorbike)
        {
            iDLabel1.Text = Motorbike.ID.ToString();
            modelLabel1.Text = Motorbike.Model;
            brandLabel1.Text = Motorbike.Brand;
            priceLabel1.Text = Motorbike.Price.ToString();
            horsepowerLabel1.Text = Motorbike.Horsepower.ToString();
            mileageLabel1.Text = Motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");
        }

        private void mileageLabel_Click(object sender, EventArgs e)
        {

        }

        private void horsepowerLabel_Click(object sender, EventArgs e)
        {

        }

        private void brandLabel_Click(object sender, EventArgs e)
        {

        }

        private void iDLabel_Click(object sender, EventArgs e)
        {

        }

        private void brandLabel_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
