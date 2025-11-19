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
    public partial class attend : Form
    {
        cabinetEntities ent = new cabinetEntities();
        public attend()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Pat pes = new Pat();
            pes.idT = int.Parse(textBox7.Text);
            pes.NomPat = textBox1.Text;
            pes.PrenomPat = textBox2.Text;
            pes.Sexe = comboBox1.Text;
            pes.DateNais = dateTimePicker1.Value;
            pes.ville = textBox4.Text;
            pes.tel = textBox5.Text;
            pes.StuaTionFami = comboBox2.Text;
            pes.GroupeSanguin = comboBox3.Text;
            ent.Pat.Add(pes);
            ent.SaveChanges();
            dataGridView1.DataSource = ent.Pat.ToList();
        }

        private void attend_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'cabinetDataSet3.Pat'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.patTableAdapter.Fill(this.cabinetDataSet3.Pat);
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
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var a = int.Parse(textBox3.Text);
            Pat pes = ent.Pat.Where(w => w.idT == a).SingleOrDefault();
            if (pes == null)
            {
                MessageBox.Show("Wrond insert !");
            }
            else
            {
                ent.Pat.Remove(pes);
                ent.SaveChanges();
                dataGridView1.DataSource = ent.Pat.ToList();
            }
        }
    }
}
