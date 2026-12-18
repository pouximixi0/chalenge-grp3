namespace ChallengeGrp3
{
    partial class LutinsForm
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
            this.tableauComptes = new System.Windows.Forms.DataGridView();
            this.etiquetteLogin = new System.Windows.Forms.Label();
            this.champLogin = new System.Windows.Forms.TextBox();
            this.etiquetteNom = new System.Windows.Forms.Label();
            this.champNom = new System.Windows.Forms.TextBox();
            this.etiquetteMotDePasse = new System.Windows.Forms.Label();
            this.champMotDePasse = new System.Windows.Forms.TextBox();
            this.etiquetteRole = new System.Windows.Forms.Label();
            this.listeRoles = new System.Windows.Forms.ComboBox();
            this.etiquetteAtelier = new System.Windows.Forms.Label();
            this.listeAteliers = new System.Windows.Forms.ComboBox();
            this.boutonAjouter = new System.Windows.Forms.Button();
            this.boutonModifier = new System.Windows.Forms.Button();
            this.boutonSupprimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tableauComptes)).BeginInit();
            this.SuspendLayout();

            this.tableauComptes.Location = new System.Drawing.Point(12, 12);
            this.tableauComptes.Name = "tableauComptes";
            this.tableauComptes.Size = new System.Drawing.Size(520, 400);
            this.tableauComptes.ReadOnly = true;
            this.tableauComptes.AllowUserToAddRows = false;
            this.tableauComptes.AllowUserToDeleteRows = false;
            this.tableauComptes.MultiSelect = false;
            this.tableauComptes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauComptes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableauComptes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableauComptes_CellClick);

            this.etiquetteLogin.Location = new System.Drawing.Point(550, 12);
            this.etiquetteLogin.Size = new System.Drawing.Size(250, 20);
            this.etiquetteLogin.Text = "Identifiant";
            this.champLogin.Location = new System.Drawing.Point(550, 34);
            this.champLogin.Name = "champLogin";
            this.champLogin.Size = new System.Drawing.Size(260, 22);

            this.etiquetteNom.Location = new System.Drawing.Point(550, 66);
            this.etiquetteNom.Size = new System.Drawing.Size(250, 20);
            this.etiquetteNom.Text = "Nom";
            this.champNom.Location = new System.Drawing.Point(550, 88);
            this.champNom.Name = "champNom";
            this.champNom.Size = new System.Drawing.Size(260, 22);

            this.etiquetteMotDePasse.Location = new System.Drawing.Point(550, 120);
            this.etiquetteMotDePasse.Size = new System.Drawing.Size(260, 20);
            this.etiquetteMotDePasse.Text = "Mot de passe (vide = inchangé)";
            this.champMotDePasse.Location = new System.Drawing.Point(550, 142);
            this.champMotDePasse.Name = "champMotDePasse";
            this.champMotDePasse.Size = new System.Drawing.Size(260, 22);
            this.champMotDePasse.UseSystemPasswordChar = true;

            this.etiquetteRole.Location = new System.Drawing.Point(550, 174);
            this.etiquetteRole.Size = new System.Drawing.Size(250, 20);
            this.etiquetteRole.Text = "Rôle";
            this.listeRoles.Location = new System.Drawing.Point(550, 196);
            this.listeRoles.Name = "listeRoles";
            this.listeRoles.Size = new System.Drawing.Size(260, 24);
            this.listeRoles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.etiquetteAtelier.Location = new System.Drawing.Point(550, 230);
            this.etiquetteAtelier.Size = new System.Drawing.Size(250, 20);
            this.etiquetteAtelier.Text = "Atelier (pour un lutin)";
            this.listeAteliers.Location = new System.Drawing.Point(550, 252);
            this.listeAteliers.Name = "listeAteliers";
            this.listeAteliers.Size = new System.Drawing.Size(260, 24);
            this.listeAteliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.boutonAjouter.Location = new System.Drawing.Point(550, 300);
            this.boutonAjouter.Name = "boutonAjouter";
            this.boutonAjouter.Size = new System.Drawing.Size(82, 35);
            this.boutonAjouter.Text = "Ajouter";
            this.boutonAjouter.Click += new System.EventHandler(this.boutonAjouter_Click);

            this.boutonModifier.Location = new System.Drawing.Point(639, 300);
            this.boutonModifier.Name = "boutonModifier";
            this.boutonModifier.Size = new System.Drawing.Size(82, 35);
            this.boutonModifier.Text = "Modifier";
            this.boutonModifier.Click += new System.EventHandler(this.boutonModifier_Click);

            this.boutonSupprimer.Location = new System.Drawing.Point(728, 300);
            this.boutonSupprimer.Name = "boutonSupprimer";
            this.boutonSupprimer.Size = new System.Drawing.Size(82, 35);
            this.boutonSupprimer.Text = "Supprimer";
            this.boutonSupprimer.Click += new System.EventHandler(this.boutonSupprimer_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 425);
            this.Controls.Add(this.tableauComptes);
            this.Controls.Add(this.etiquetteLogin);
            this.Controls.Add(this.champLogin);
            this.Controls.Add(this.etiquetteNom);
            this.Controls.Add(this.champNom);
            this.Controls.Add(this.etiquetteMotDePasse);
            this.Controls.Add(this.champMotDePasse);
            this.Controls.Add(this.etiquetteRole);
            this.Controls.Add(this.listeRoles);
            this.Controls.Add(this.etiquetteAtelier);
            this.Controls.Add(this.listeAteliers);
            this.Controls.Add(this.boutonAjouter);
            this.Controls.Add(this.boutonModifier);
            this.Controls.Add(this.boutonSupprimer);
            this.Name = "LutinsForm";
            this.Text = "Comptes des lutins";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LutinsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableauComptes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView tableauComptes;
        private System.Windows.Forms.Label etiquetteLogin;
        private System.Windows.Forms.TextBox champLogin;
        private System.Windows.Forms.Label etiquetteNom;
        private System.Windows.Forms.TextBox champNom;
        private System.Windows.Forms.Label etiquetteMotDePasse;
        private System.Windows.Forms.TextBox champMotDePasse;
        private System.Windows.Forms.Label etiquetteRole;
        private System.Windows.Forms.ComboBox listeRoles;
        private System.Windows.Forms.Label etiquetteAtelier;
        private System.Windows.Forms.ComboBox listeAteliers;
        private System.Windows.Forms.Button boutonAjouter;
        private System.Windows.Forms.Button boutonModifier;
        private System.Windows.Forms.Button boutonSupprimer;
    }
}
