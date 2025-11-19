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
    public partial class Conexion : Form
    {
        cabinetEntities ent = new cabinetEntities();
        public Conexion()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var a = int.Parse(textBox2.Text);
            Secretaire s1 = ent.Secretaire.Where(w => w.nomS == textBox1.Text && w.passs == a).SingleOrDefault();
            if (s1 == null)
            {
                label3.Visible = true;
            }
            else
            {
                Accueil acu = new Accueil();
                acu.Show();
                this.Hide();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }

        }
    }
}
