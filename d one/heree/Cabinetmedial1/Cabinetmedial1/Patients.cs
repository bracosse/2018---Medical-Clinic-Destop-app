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
    public partial class Patients : Form
    {
        public Patients()
        {
            InitializeComponent();
        }

        private void Patients_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'cabinetDataSet2.Patient'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.patientTableAdapter.Fill(this.cabinetDataSet2.Patient);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ajtpat ajp = new ajtpat();
            ajp.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //supat sut = new supat();
            //sut.Show();
        }
    }
}
