using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ogulcanozenTools
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e) // Form kapat
        {
            Application.ExitThread();
        }
        private void btnKucult_Click(object sender, EventArgs e) // Form küçült
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anasayfa1.BringToFront();
        }

        private void btnProgramlar_Click(object sender, EventArgs e)
        {
            programlar1.BringToFront();
        }
    }
}
