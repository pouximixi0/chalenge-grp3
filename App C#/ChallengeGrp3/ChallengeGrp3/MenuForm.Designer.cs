namespace ChallengeGrp3
{
    partial class MenuForm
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
            this.imageLogo = new System.Windows.Forms.PictureBox();
            this.etiquetteBienvenue = new System.Windows.Forms.Label();
            this.panneauBoutons = new System.Windows.Forms.FlowLayoutPanel();
            this.boutonTableau = new System.Windows.Forms.Button();
            this.boutonFabrications = new System.Windows.Forms.Button();
            this.boutonStocks = new System.Windows.Forms.Button();
            this.boutonLettres = new System.Windows.Forms.Button();
            this.boutonCatalogue = new System.Windows.Forms.Button();
            this.boutonLutins = new System.Windows.Forms.Button();
            this.boutonDeconnexion = new System.Windows.Forms.Button();
            this.panneauBoutons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageLogo)).BeginInit();
            this.SuspendLayout();

            this.imageLogo.Location = new System.Drawing.Point(20, 12);
            this.imageLogo.Name = "imageLogo";
            this.imageLogo.Size = new System.Drawing.Size(50, 50);
            this.imageLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.etiquetteBienvenue.Location = new System.Drawing.Point(78, 22);
            this.etiquetteBienvenue.Size = new System.Drawing.Size(250, 30);
            this.etiquetteBienvenue.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.etiquetteBienvenue.Text = "Bonjour";

            this.panneauBoutons.Location = new System.Drawing.Point(20, 75);
            this.panneauBoutons.Size = new System.Drawing.Size(300, 330);
            this.panneauBoutons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panneauBoutons.Controls.Add(this.boutonTableau);
            this.panneauBoutons.Controls.Add(this.boutonFabrications);
            this.panneauBoutons.Controls.Add(this.boutonStocks);
            this.panneauBoutons.Controls.Add(this.boutonLettres);
            this.panneauBoutons.Controls.Add(this.boutonCatalogue);
            this.panneauBoutons.Controls.Add(this.boutonLutins);
            this.panneauBoutons.Controls.Add(this.boutonDeconnexion);

            this.boutonTableau.Size = new System.Drawing.Size(280, 38);
            this.boutonTableau.Text = "Tableau de bord";
            this.boutonTableau.Click += new System.EventHandler(this.boutonTableau_Click);

            this.boutonFabrications.Size = new System.Drawing.Size(280, 38);
            this.boutonFabrications.Text = "Fabrications";
            this.boutonFabrications.Click += new System.EventHandler(this.boutonFabrications_Click);

            this.boutonStocks.Size = new System.Drawing.Size(280, 38);
            this.boutonStocks.Text = "Stocks des matériaux";
            this.boutonStocks.Click += new System.EventHandler(this.boutonStocks_Click);

            this.boutonLettres.Size = new System.Drawing.Size(280, 38);
            this.boutonLettres.Text = "Lettres à traiter";
            this.boutonLettres.Click += new System.EventHandler(this.boutonLettres_Click);

            this.boutonCatalogue.Size = new System.Drawing.Size(280, 38);
            this.boutonCatalogue.Text = "Catalogue des jouets";
            this.boutonCatalogue.Click += new System.EventHandler(this.boutonCatalogue_Click);

            this.boutonLutins.Size = new System.Drawing.Size(280, 38);
            this.boutonLutins.Text = "Comptes des lutins";
            this.boutonLutins.Click += new System.EventHandler(this.boutonLutins_Click);

            this.boutonDeconnexion.Size = new System.Drawing.Size(280, 38);
            this.boutonDeconnexion.Text = "Se déconnecter";
            this.boutonDeconnexion.Click += new System.EventHandler(this.boutonDeconnexion_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 420);
            this.Controls.Add(this.imageLogo);
            this.Controls.Add(this.etiquetteBienvenue);
            this.Controls.Add(this.panneauBoutons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MenuForm";
            this.Text = "Poste de commandes des lutins";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panneauBoutons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imageLogo)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.PictureBox imageLogo;
        private System.Windows.Forms.Label etiquetteBienvenue;
        private System.Windows.Forms.FlowLayoutPanel panneauBoutons;
        private System.Windows.Forms.Button boutonTableau;
        private System.Windows.Forms.Button boutonFabrications;
        private System.Windows.Forms.Button boutonStocks;
        private System.Windows.Forms.Button boutonLettres;
        private System.Windows.Forms.Button boutonCatalogue;
        private System.Windows.Forms.Button boutonLutins;
        private System.Windows.Forms.Button boutonDeconnexion;
    }
}
