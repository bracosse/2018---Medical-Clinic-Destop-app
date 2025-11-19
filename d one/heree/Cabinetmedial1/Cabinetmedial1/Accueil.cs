using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cabinetmedial1
{
    public partial class Accueil : Form
    {
        cabinetEntities ent = new cabinetEntities();
        public Accueil()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Listrdv lrv = new Listrdv();
            lrv.Show();
        }

        private void Accueil_Load(object sender, EventArgs e)
        {
            var s1 = ent.Secretaire.Select(w => w.nomS).First();
            label1.Text = s1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Patients pte = new Patients();
            pte.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            attend atd = new attend();
            atd.Show();
        }
    }
}
