namespace Cabinetmedial1
{
    partial class Patients
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idPatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomPatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prenomPatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sexeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateNaisDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.villeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stuaTionFamiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupeSanguinDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prixAPayerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idOrdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idAnaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idRdvDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numeroMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cabinetDataSet2 = new Cabinetmedial1.cabinetDataSet2();
            this.patientTableAdapter = new Cabinetmedial1.cabinetDataSet2TableAdapters.PatientTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.patientBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Cambria", 17.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(463, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(172, 27);
            this.label4.TabIndex = 23;
            this.label4.Text = "List des patients";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idPatDataGridViewTextBoxColumn,
            this.nomPatDataGridViewTextBoxColumn,
            this.prenomPatDataGridViewTextBoxColumn,
            this.sexeDataGridViewTextBoxColumn,
            this.dateNaisDataGridViewTextBoxColumn,
            this.villeDataGridViewTextBoxColumn,
            this.telDataGridViewTextBoxColumn,
            this.stuaTionFamiDataGridViewTextBoxColumn,
            this.groupeSanguinDataGridViewTextBoxColumn,
            this.prixAPayerDataGridViewTextBoxColumn,
            this.idOrdDataGridViewTextBoxColumn,
            this.idAnaDataGridViewTextBoxColumn,
            this.idRdvDataGridViewTextBoxColumn,
            this.numeroMDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.patientBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 76);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1012, 276);
            this.dataGridView1.TabIndex = 24;
            // 
            // idPatDataGridViewTextBoxColumn
            // 
            this.idPatDataGridViewTextBoxColumn.DataPropertyName = "idPat";
            this.idPatDataGridViewTextBoxColumn.HeaderText = "idPat";
            this.idPatDataGridViewTextBoxColumn.Name = "idPatDataGridViewTextBoxColumn";
            // 
            // nomPatDataGridViewTextBoxColumn
            // 
            this.nomPatDataGridViewTextBoxColumn.DataPropertyName = "NomPat";
            this.nomPatDataGridViewTextBoxColumn.HeaderText = "NomPat";
            this.nomPatDataGridViewTextBoxColumn.Name = "nomPatDataGridViewTextBoxColumn";
            // 
            // prenomPatDataGridViewTextBoxColumn
            // 
            this.prenomPatDataGridViewTextBoxColumn.DataPropertyName = "PrenomPat";
            this.prenomPatDataGridViewTextBoxColumn.HeaderText = "PrenomPat";
            this.prenomPatDataGridViewTextBoxColumn.Name = "prenomPatDataGridViewTextBoxColumn";
            // 
            // sexeDataGridViewTextBoxColumn
            // 
            this.sexeDataGridViewTextBoxColumn.DataPropertyName = "Sexe";
            this.sexeDataGridViewTextBoxColumn.HeaderText = "Sexe";
            this.sexeDataGridViewTextBoxColumn.Name = "sexeDataGridViewTextBoxColumn";
            // 
            // dateNaisDataGridViewTextBoxColumn
            // 
            this.dateNaisDataGridViewTextBoxColumn.DataPropertyName = "DateNais";
            this.dateNaisDataGridViewTextBoxColumn.HeaderText = "DateNais";
            this.dateNaisDataGridViewTextBoxColumn.Name = "dateNaisDataGridViewTextBoxColumn";
            // 
            // villeDataGridViewTextBoxColumn
            // 
            this.villeDataGridViewTextBoxColumn.DataPropertyName = "ville";
            this.villeDataGridViewTextBoxColumn.HeaderText = "ville";
            this.villeDataGridViewTextBoxColumn.Name = "villeDataGridViewTextBoxColumn";
            // 
            // telDataGridViewTextBoxColumn
            // 
            this.telDataGridViewTextBoxColumn.DataPropertyName = "tel";
            this.telDataGridViewTextBoxColumn.HeaderText = "tel";
            this.telDataGridViewTextBoxColumn.Name = "telDataGridViewTextBoxColumn";
            // 
            // stuaTionFamiDataGridViewTextBoxColumn
            // 
            this.stuaTionFamiDataGridViewTextBoxColumn.DataPropertyName = "StuaTionFami";
            this.stuaTionFamiDataGridViewTextBoxColumn.HeaderText = "StuaTionFami";
            this.stuaTionFamiDataGridViewTextBoxColumn.Name = "stuaTionFamiDataGridViewTextBoxColumn";
            // 
            // groupeSanguinDataGridViewTextBoxColumn
            // 
            this.groupeSanguinDataGridViewTextBoxColumn.DataPropertyName = "GroupeSanguin";
            this.groupeSanguinDataGridViewTextBoxColumn.HeaderText = "GroupeSanguin";
            this.groupeSanguinDataGridViewTextBoxColumn.Name = "groupeSanguinDataGridViewTextBoxColumn";
            // 
            // prixAPayerDataGridViewTextBoxColumn
            // 
            this.prixAPayerDataGridViewTextBoxColumn.DataPropertyName = "PrixAPayer";
            this.prixAPayerDataGridViewTextBoxColumn.HeaderText = "PrixAPayer";
            this.prixAPayerDataGridViewTextBoxColumn.Name = "prixAPayerDataGridViewTextBoxColumn";
            // 
            // idOrdDataGridViewTextBoxColumn
            // 
            this.idOrdDataGridViewTextBoxColumn.DataPropertyName = "IdOrd";
            this.idOrdDataGridViewTextBoxColumn.HeaderText = "IdOrd";
            this.idOrdDataGridViewTextBoxColumn.Name = "idOrdDataGridViewTextBoxColumn";
            // 
            // idAnaDataGridViewTextBoxColumn
            // 
            this.idAnaDataGridViewTextBoxColumn.DataPropertyName = "IdAna";
            this.idAnaDataGridViewTextBoxColumn.HeaderText = "IdAna";
            this.idAnaDataGridViewTextBoxColumn.Name = "idAnaDataGridViewTextBoxColumn";
            // 
            // idRdvDataGridViewTextBoxColumn
            // 
            this.idRdvDataGridViewTextBoxColumn.DataPropertyName = "IdRdv";
            this.idRdvDataGridViewTextBoxColumn.HeaderText = "IdRdv";
            this.idRdvDataGridViewTextBoxColumn.Name = "idRdvDataGridViewTextBoxColumn";
            // 
            // numeroMDataGridViewTextBoxColumn
            // 
            this.numeroMDataGridViewTextBoxColumn.DataPropertyName = "NumeroM";
            this.numeroMDataGridViewTextBoxColumn.HeaderText = "NumeroM";
            this.numeroMDataGridViewTextBoxColumn.Name = "numeroMDataGridViewTextBoxColumn";
            // 
            // patientBindingSource
            // 
            this.patientBindingSource.DataMember = "Patient";
            this.patientBindingSource.DataSource = this.cabinetDataSet2;
            // 
            // cabinetDataSet2
            // 
            this.cabinetDataSet2.DataSetName = "cabinetDataSet2";
            this.cabinetDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // patientTableAdapter
            // 
            this.patientTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Cambria", 17.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(215, 436);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(319, 27);
            this.label1.TabIndex = 25;
            this.label1.Text = "Ajouter/supprimer un patient :";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(674, 419);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(94, 69);
            this.button1.TabIndex = 26;
            this.button1.Text = "Click here ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Patients
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Cabinetmedial1.Properties.Resources._65765946_practitioner_doctor_man_and_young_woman_patient_in_hospital_consultation_and_medical_diagnosis_;
            this.ClientSize = new System.Drawing.Size(1036, 704);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label4);
            this.Name = "Patients";
            this.Text = "Patients";
            this.Load += new System.EventHandler(this.Patients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.patientBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private cabinetDataSet2 cabinetDataSet2;
        private System.Windows.Forms.BindingSource patientBindingSource;
        private cabinetDataSet2TableAdapters.PatientTableAdapter patientTableAdapter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idPatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomPatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prenomPatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sexeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateNaisDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn villeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stuaTionFamiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn groupeSanguinDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prixAPayerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idOrdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idAnaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idRdvDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numeroMDataGridViewTextBoxColumn;
    }
}