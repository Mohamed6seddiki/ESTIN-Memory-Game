using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ESTIN_Club
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            switch (trackBar1.Value)
            {
                case 1:
                    label3.Text = "  Easy  ";
                    label3.BackColor = Color.Lime;
                    break;
                case 2:
                    label3.Text = "Medium";
                    label3.BackColor = Color.Yellow;
                    break;
                case 3:
                    label3.Text = "  Hard  ";
                    label3.BackColor = Color.Red;
                    break;
            }
        }


    }
}
