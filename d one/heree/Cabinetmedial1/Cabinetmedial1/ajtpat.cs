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
    public partial class ajtpat : Form
    {
        cabinetEntities ent = new cabinetEntities();
        public ajtpat()
        {
            InitializeComponent();
        }

        private void ajtpat_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("masculin");
            comboBox1.Items.Add("Feminin");
            comboBox2.Items.Add("Celibataire");
            comboBox2.Items.Add("Mariée");
            comboBox3.Items.Add("A");
            comboBox3.Items.Add("A-");
            comboBox3.Items.Add("O");
            comboBox3.Items.Add("O-");
            comboBox3.Items.Add("B");
            comboBox3.Items.Add("B-");
            comboBox4.DataSource = ent.Ordonnance.Select(w => w.IdOrd).ToList();
            comboBox5.DataSource = ent.Analyse.Select(w => w.IdAna).ToList();
            comboBox6.DataSource = ent.RendezVous.Select(w => w.IdRdv).ToList();
            comboBox7.DataSource = ent.Medecin.Select(w => w.NumeroM).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Patient pas = new Patient();
                pas.idPat = int.Parse(textBox7.Text);
                pas.NomPat = textBox1.Text;
                pas.PrenomPat = textBox2.Text;
                pas.Sexe = comboBox1.Text;
                pas.DateNais = dateTimePicker1.Value;
                pas.StuaTionFami = comboBox2.Text;
                pas.GroupeSanguin = comboBox3.Text;
                pas.ville = textBox4.Text;
                pas.tel = textBox5.Text;
                pas.PrixAPayer = textBox6.Text;
                pas.IdOrd = int.Parse(comboBox4.Text);
                pas.IdAna = int.Parse(comboBox5.Text);
                pas.IdRdv = int.Parse(comboBox6.Text);
                pas.NumeroM = int.Parse(comboBox7.Text);
                ent.Patient.Add(pas);
                ent.SaveChanges();
                MessageBox.Show("bien ajouté !");
            }
            catch(Exception ex)
            {
                MessageBox.Show("invalid sasie !");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var a = int.Parse(textBox3.Text);
                Patient pas = ent.Patient.Where(w => w.idPat == a).SingleOrDefault();
                if (pas == null)
                {
                    MessageBox.Show("invalide inserssion !");
                }
                else
                {
                    ent.Patient.Remove(pas);
                    MessageBox.Show("bien supprimer !");
                    ent.SaveChanges();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("invalide insertion !");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Patients pat = new Patients();
            pat.Show();
            this.Close();
        }
    }
}
