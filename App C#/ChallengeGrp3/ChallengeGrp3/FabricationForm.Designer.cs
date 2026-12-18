namespace ChallengeGrp3
{
    partial class FabricationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupeEnCours = new System.Windows.Forms.GroupBox();
            this.tableauEnCours = new System.Windows.Forms.DataGridView();
            this.boutonSuivant = new System.Windows.Forms.Button();
            this.groupeLancer = new System.Windows.Forms.GroupBox();
            this.tableauALancer = new System.Windows.Forms.DataGridView();
            this.etiquetteLutin = new System.Windows.Forms.Label();
            this.listeLutins = new System.Windows.Forms.ComboBox();
            this.boutonLancer = new System.Windows.Forms.Button();
            this.groupeEnCours.SuspendLayout();
            this.groupeLancer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableauEnCours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableauALancer)).BeginInit();
            this.SuspendLayout();

            this.groupeEnCours.Location = new System.Drawing.Point(12, 12);
            this.groupeEnCours.Size = new System.Drawing.Size(760, 270);
            this.groupeEnCours.Text = "Fabrications en cours";
            this.groupeEnCours.Controls.Add(this.tableauEnCours);
            this.groupeEnCours.Controls.Add(this.boutonSuivant);

            this.tableauEnCours.Location = new System.Drawing.Point(12, 25);
            this.tableauEnCours.Name = "tableauEnCours";
            this.tableauEnCours.Size = new System.Drawing.Size(540, 230);
            this.tableauEnCours.ReadOnly = true;
            this.tableauEnCours.AllowUserToAddRows = false;
            this.tableauEnCours.AllowUserToDeleteRows = false;
            this.tableauEnCours.MultiSelect = false;
            this.tableauEnCours.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauEnCours.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.boutonSuivant.Location = new System.Drawing.Point(570, 25);
            this.boutonSuivant.Name = "boutonSuivant";
            this.boutonSuivant.Size = new System.Drawing.Size(175, 50);
            this.boutonSuivant.Text = "Passer à l'étape suivante";
            this.boutonSuivant.Click += new System.EventHandler(this.boutonSuivant_Click);

            this.groupeLancer.Location = new System.Drawing.Point(12, 295);
            this.groupeLancer.Size = new System.Drawing.Size(760, 270);
            this.groupeLancer.Text = "Jouets validés à lancer en fabrication";
            this.groupeLancer.Controls.Add(this.tableauALancer);
            this.groupeLancer.Controls.Add(this.etiquetteLutin);
            this.groupeLancer.Controls.Add(this.listeLutins);
            this.groupeLancer.Controls.Add(this.boutonLancer);

            this.tableauALancer.Location = new System.Drawing.Point(12, 25);
            this.tableauALancer.Name = "tableauALancer";
            this.tableauALancer.Size = new System.Drawing.Size(540, 230);
            this.tableauALancer.ReadOnly = true;
            this.tableauALancer.AllowUserToAddRows = false;
            this.tableauALancer.AllowUserToDeleteRows = false;
            this.tableauALancer.MultiSelect = false;
            this.tableauALancer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauALancer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableauALancer.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableauALancer_CellClick);

            this.etiquetteLutin.Location = new System.Drawing.Point(570, 25);
            this.etiquetteLutin.Size = new System.Drawing.Size(175, 20);
            this.etiquetteLutin.Text = "Lutin de l'atelier";
            this.listeLutins.Location = new System.Drawing.Point(570, 47);
            this.listeLutins.Name = "listeLutins";
            this.listeLutins.Size = new System.Drawing.Size(175, 24);
            this.listeLutins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.boutonLancer.Location = new System.Drawing.Point(570, 85);
            this.boutonLancer.Name = "boutonLancer";
            this.boutonLancer.Size = new System.Drawing.Size(175, 40);
            this.boutonLancer.Text = "Lancer la fabrication";
            this.boutonLancer.Click += new System.EventHandler(this.boutonLancer_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 580);
            this.Controls.Add(this.groupeEnCours);
            this.Controls.Add(this.groupeLancer);
            this.Name = "FabricationForm";
            this.Text = "Fabrications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FabricationForm_Load);
            this.groupeEnCours.ResumeLayout(false);
            this.groupeLancer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tableauEnCours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableauALancer)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupeEnCours;
        private System.Windows.Forms.DataGridView tableauEnCours;
        private System.Windows.Forms.Button boutonSuivant;
        private System.Windows.Forms.GroupBox groupeLancer;
        private System.Windows.Forms.DataGridView tableauALancer;
        private System.Windows.Forms.Label etiquetteLutin;
        private System.Windows.Forms.ComboBox listeLutins;
        private System.Windows.Forms.Button boutonLancer;
    }
}
