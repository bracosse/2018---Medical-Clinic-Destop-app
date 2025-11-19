namespace Cabinetmedial1
{
    partial class Listrdv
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
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idRdvDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.daterdvDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numeroSDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rendezVousBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cabinetDataSet1 = new Cabinetmedial1.cabinetDataSet1();
            this.idRdvDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.daterdvDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numeroSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.cabinetDataSet = new Cabinetmedial1.cabinetDataSet();
            this.cabinetDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rendezVousTableAdapter = new Cabinetmedial1.cabinetDataSet1TableAdapters.RendezVousTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rendezVousBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Cambria", 17.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(12, 308);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(373, 27);
            this.label1.TabIndex = 21;
            this.label1.Text = "Ajouter/Supprimer un rendez-vous :";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idRdvDataGridViewTextBoxColumn1,
            this.daterdvDataGridViewTextBoxColumn1,
            this.numeroSDataGridViewTextBoxColumn1});
            this.dataGridView1.DataSource = this.rendezVousBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(67, 50);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(345, 233);
            this.dataGridView1.TabIndex = 23;
            // 
            // idRdvDataGridViewTextBoxColumn1
            // 
            this.idRdvDataGridViewTextBoxColumn1.DataPropertyName = "IdRdv";
            this.idRdvDataGridViewTextBoxColumn1.HeaderText = "IdRdv";
            this.idRdvDataGridViewTextBoxColumn1.Name = "idRdvDataGridViewTextBoxColumn1";
            // 
            // daterdvDataGridViewTextBoxColumn1
            // 
            this.daterdvDataGridViewTextBoxColumn1.DataPropertyName = "Daterdv";
            this.daterdvDataGridViewTextBoxColumn1.HeaderText = "Daterdv";
            this.daterdvDataGridViewTextBoxColumn1.Name = "daterdvDataGridViewTextBoxColumn1";
            // 
            // numeroSDataGridViewTextBoxColumn1
            // 
            this.numeroSDataGridViewTextBoxColumn1.DataPropertyName = "numeroS";
            this.numeroSDataGridViewTextBoxColumn1.HeaderText = "numeroS";
            this.numeroSDataGridViewTextBoxColumn1.Name = "numeroSDataGridViewTextBoxColumn1";
            // 
            // rendezVousBindingSource
            // 
            this.rendezVousBindingSource.DataMember = "RendezVous";
            this.rendezVousBindingSource.DataSource = this.cabinetDataSet1;
            // 
            // cabinetDataSet1
            // 
            this.cabinetDataSet1.DataSetName = "cabinetDataSet1";
            this.cabinetDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // idRdvDataGridViewTextBoxColumn
            // 
            this.idRdvDataGridViewTextBoxColumn.DataPropertyName = "IdRdv";
            this.idRdvDataGridViewTextBoxColumn.HeaderText = "IdRdv";
            this.idRdvDataGridViewTextBoxColumn.Name = "idRdvDataGridViewTextBoxColumn";
            // 
            // daterdvDataGridViewTextBoxColumn
            // 
            this.daterdvDataGridViewTextBoxColumn.DataPropertyName = "Daterdv";
            this.daterdvDataGridViewTextBoxColumn.HeaderText = "Daterdv";
            this.daterdvDataGridViewTextBoxColumn.Name = "daterdvDataGridViewTextBoxColumn";
            // 
            // numeroSDataGridViewTextBoxColumn
            // 
            this.numeroSDataGridViewTextBoxColumn.DataPropertyName = "numeroS";
            this.numeroSDataGridViewTextBoxColumn.HeaderText = "numeroS";
            this.numeroSDataGridViewTextBoxColumn.Name = "numeroSDataGridViewTextBoxColumn";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Cambria", 24.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(81, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(321, 38);
            this.label2.TabIndex = 20;
            this.label2.Text = "Liste des rendez-vous";
            // 
            // cabinetDataSet
            // 
            this.cabinetDataSet.DataSetName = "cabinetDataSet";
            this.cabinetDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cabinetDataSetBindingSource
            // 
            this.cabinetDataSetBindingSource.DataSource = this.cabinetDataSet;
            this.cabinetDataSetBindingSource.Position = 0;
            // 
            // rendezVousTableAdapter
            // 
            this.rendezVousTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Cyan;
            this.button1.Location = new System.Drawing.Point(407, 302);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(101, 46);
            this.button1.TabIndex = 22;
            this.button1.Text = "Click here !";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Listrdv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Cabinetmedial1.Properties.Resources.IMG_Women_5;
            this.ClientSize = new System.Drawing.Size(520, 396);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Name = "Listrdv";
            this.Text = "Listrdv";
            this.Load += new System.EventHandler(this.Listrdv_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rendezVousBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cabinetDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idRdvDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn daterdvDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numeroSDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.BindingSource cabinetDataSetBindingSource;
        private cabinetDataSet cabinetDataSet;
        private cabinetDataSet1 cabinetDataSet1;
        private System.Windows.Forms.BindingSource rendezVousBindingSource;
        private cabinetDataSet1TableAdapters.RendezVousTableAdapter rendezVousTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idRdvDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn daterdvDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn numeroSDataGridViewTextBoxColumn1;
        private System.Windows.Forms.Button button1;
    }
}