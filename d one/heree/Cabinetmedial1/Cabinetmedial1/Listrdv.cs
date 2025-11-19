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
    public partial class Listrdv : Form
    {
        cabinetEntities ent = new cabinetEntities();
        public Listrdv()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ajtrdv ajt = new Ajtrdv();
            ajt.Show();
            this.Hide();
        }

        private void Listrdv_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'cabinetDataSet1.RendezVous'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.rendezVousTableAdapter.Fill(this.cabinetDataSet1.RendezVous);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }
    }
}
