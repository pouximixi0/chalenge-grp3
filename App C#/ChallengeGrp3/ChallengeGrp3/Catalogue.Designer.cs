namespace ChallengeGrp3
{
    partial class Catalogue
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
            this.tableauJouets = new System.Windows.Forms.DataGridView();
            this.etiquetteNom = new System.Windows.Forms.Label();
            this.champNom = new System.Windows.Forms.TextBox();
            this.etiquetteDescription = new System.Windows.Forms.Label();
            this.champDescription = new System.Windows.Forms.TextBox();
            this.etiquetteImage = new System.Windows.Forms.Label();
            this.champImage = new System.Windows.Forms.TextBox();
            this.etiquetteCategorie = new System.Windows.Forms.Label();
            this.listeCategories = new System.Windows.Forms.ComboBox();
            this.etiquetteTranche = new System.Windows.Forms.Label();
            this.listeTranches = new System.Windows.Forms.ComboBox();
            this.boutonAjouter = new System.Windows.Forms.Button();
            this.boutonModifier = new System.Windows.Forms.Button();
            this.boutonSupprimer = new System.Windows.Forms.Button();
            this.boutonComposition = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tableauJouets)).BeginInit();
            this.SuspendLayout();

            this.tableauJouets.Location = new System.Drawing.Point(12, 12);
            this.tableauJouets.Name = "tableauJouets";
            this.tableauJouets.Size = new System.Drawing.Size(560, 440);
            this.tableauJouets.ReadOnly = true;
            this.tableauJouets.AllowUserToAddRows = false;
            this.tableauJouets.AllowUserToDeleteRows = false;
            this.tableauJouets.MultiSelect = false;
            this.tableauJouets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauJouets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableauJouets.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableauJouets_CellClick);

            this.etiquetteNom.Location = new System.Drawing.Point(590, 12);
            this.etiquetteNom.Size = new System.Drawing.Size(250, 20);
            this.etiquetteNom.Text = "Nom";
            this.champNom.Location = new System.Drawing.Point(590, 34);
            this.champNom.Name = "champNom";
            this.champNom.Size = new System.Drawing.Size(280, 22);

            this.etiquetteDescription.Location = new System.Drawing.Point(590, 66);
            this.etiquetteDescription.Size = new System.Drawing.Size(250, 20);
            this.etiquetteDescription.Text = "Description";
            this.champDescription.Location = new System.Drawing.Point(590, 88);
            this.champDescription.Name = "champDescription";
            this.champDescription.Size = new System.Drawing.Size(280, 80);
            this.champDescription.Multiline = true;
            this.champDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.etiquetteImage.Location = new System.Drawing.Point(590, 178);
            this.etiquetteImage.Size = new System.Drawing.Size(250, 20);
            this.etiquetteImage.Text = "Image (ex : img/jouets/jenga.jpg)";
            this.champImage.Location = new System.Drawing.Point(590, 200);
            this.champImage.Name = "champImage";
            this.champImage.Size = new System.Drawing.Size(280, 22);

            this.etiquetteCategorie.Location = new System.Drawing.Point(590, 232);
            this.etiquetteCategorie.Size = new System.Drawing.Size(250, 20);
            this.etiquetteCategorie.Text = "Catégorie";
            this.listeCategories.Location = new System.Drawing.Point(590, 254);
            this.listeCategories.Name = "listeCategories";
            this.listeCategories.Size = new System.Drawing.Size(280, 24);
            this.listeCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.etiquetteTranche.Location = new System.Drawing.Point(590, 288);
            this.etiquetteTranche.Size = new System.Drawing.Size(250, 20);
            this.etiquetteTranche.Text = "Tranche d'âge";
            this.listeTranches.Location = new System.Drawing.Point(590, 310);
            this.listeTranches.Name = "listeTranches";
            this.listeTranches.Size = new System.Drawing.Size(280, 24);
            this.listeTranches.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.boutonAjouter.Location = new System.Drawing.Point(590, 360);
            this.boutonAjouter.Name = "boutonAjouter";
            this.boutonAjouter.Size = new System.Drawing.Size(88, 35);
            this.boutonAjouter.Text = "Ajouter";
            this.boutonAjouter.Click += new System.EventHandler(this.boutonAjouter_Click);

            this.boutonModifier.Location = new System.Drawing.Point(686, 360);
            this.boutonModifier.Name = "boutonModifier";
            this.boutonModifier.Size = new System.Drawing.Size(88, 35);
            this.boutonModifier.Text = "Modifier";
            this.boutonModifier.Click += new System.EventHandler(this.boutonModifier_Click);

            this.boutonSupprimer.Location = new System.Drawing.Point(782, 360);
            this.boutonSupprimer.Name = "boutonSupprimer";
            this.boutonSupprimer.Size = new System.Drawing.Size(88, 35);
            this.boutonSupprimer.Text = "Supprimer";
            this.boutonSupprimer.Click += new System.EventHandler(this.boutonSupprimer_Click);

            this.boutonComposition.Location = new System.Drawing.Point(590, 405);
            this.boutonComposition.Name = "boutonComposition";
            this.boutonComposition.Size = new System.Drawing.Size(280, 35);
            this.boutonComposition.Text = "Composition du jouet";
            this.boutonComposition.Click += new System.EventHandler(this.boutonComposition_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 465);
            this.Controls.Add(this.tableauJouets);
            this.Controls.Add(this.etiquetteNom);
            this.Controls.Add(this.champNom);
            this.Controls.Add(this.etiquetteDescription);
            this.Controls.Add(this.champDescription);
            this.Controls.Add(this.etiquetteImage);
            this.Controls.Add(this.champImage);
            this.Controls.Add(this.etiquetteCategorie);
            this.Controls.Add(this.listeCategories);
            this.Controls.Add(this.etiquetteTranche);
            this.Controls.Add(this.listeTranches);
            this.Controls.Add(this.boutonAjouter);
            this.Controls.Add(this.boutonModifier);
            this.Controls.Add(this.boutonSupprimer);
            this.Controls.Add(this.boutonComposition);
            this.Name = "Catalogue";
            this.Text = "Catalogue des jouets";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Catalogue_Load);

            ((System.ComponentModel.ISupportInitialize)(this.tableauJouets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView tableauJouets;
        private System.Windows.Forms.Label etiquetteNom;
        private System.Windows.Forms.TextBox champNom;
        private System.Windows.Forms.Label etiquetteDescription;
        private System.Windows.Forms.TextBox champDescription;
        private System.Windows.Forms.Label etiquetteImage;
        private System.Windows.Forms.TextBox champImage;
        private System.Windows.Forms.Label etiquetteCategorie;
        private System.Windows.Forms.ComboBox listeCategories;
        private System.Windows.Forms.Label etiquetteTranche;
        private System.Windows.Forms.ComboBox listeTranches;
        private System.Windows.Forms.Button boutonAjouter;
        private System.Windows.Forms.Button boutonModifier;
        private System.Windows.Forms.Button boutonSupprimer;
        private System.Windows.Forms.Button boutonComposition;
    }
}