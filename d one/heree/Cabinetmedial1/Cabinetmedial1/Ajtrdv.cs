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
    public partial class Ajtrdv : Form
    {
        cabinetEntities ent = new cabinetEntities();
        public Ajtrdv()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                RendezVous rdv = new RendezVous();
                rdv.IdRdv = int.Parse(textBox1.Text);
                rdv.Daterdv = dateTimePicker1.Value;
                rdv.numeroS = int.Parse(comboBox1.Text);
                ent.RendezVous.Add(rdv);
                ent.SaveChanges();
                MessageBox.Show("bien ajouter");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Rendezvous exist deja");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Listrdv rdv = new Listrdv();
            rdv.Show();
        }

        private void Ajtrdv_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = ent.Secretaire.Select(w => w.NumeroS).ToList();
            comboBox1.SelectedIndex = 0;
            ///
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var a = int.Parse(textBox2.Text);
            RendezVous rdv = ent.RendezVous.Where(w => w.IdRdv == a).SingleOrDefault();
            if (rdv == null)
            {
                MessageBox.Show("renvez-vous deja supprimer");
            }
            else
            {
                ent.RendezVous.Remove(rdv);
                MessageBox.Show("bien supprimer");
            }
            ent.SaveChanges();
        }
    }
}
