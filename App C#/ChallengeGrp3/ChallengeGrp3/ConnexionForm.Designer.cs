namespace ChallengeGrp3
{
    partial class ConnexionForm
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
            this.etiquetteTitre = new System.Windows.Forms.Label();
            this.etiquetteLogin = new System.Windows.Forms.Label();
            this.champLogin = new System.Windows.Forms.TextBox();
            this.etiquetteMotDePasse = new System.Windows.Forms.Label();
            this.champMotDePasse = new System.Windows.Forms.TextBox();
            this.boutonConnexion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.imageLogo)).BeginInit();
            this.SuspendLayout();

            this.imageLogo.Location = new System.Drawing.Point(120, 15);
            this.imageLogo.Name = "imageLogo";
            this.imageLogo.Size = new System.Drawing.Size(80, 80);
            this.imageLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.etiquetteTitre.Location = new System.Drawing.Point(20, 100);
            this.etiquetteTitre.Size = new System.Drawing.Size(280, 30);
            this.etiquetteTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.etiquetteTitre.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.etiquetteTitre.Text = "Poste des lutins";

            this.etiquetteLogin.Location = new System.Drawing.Point(20, 145);
            this.etiquetteLogin.Size = new System.Drawing.Size(250, 20);
            this.etiquetteLogin.Text = "Identifiant";
            this.champLogin.Location = new System.Drawing.Point(20, 167);
            this.champLogin.Name = "champLogin";
            this.champLogin.Size = new System.Drawing.Size(280, 22);

            this.etiquetteMotDePasse.Location = new System.Drawing.Point(20, 200);
            this.etiquetteMotDePasse.Size = new System.Drawing.Size(250, 20);
            this.etiquetteMotDePasse.Text = "Mot de passe";
            this.champMotDePasse.Location = new System.Drawing.Point(20, 222);
            this.champMotDePasse.Name = "champMotDePasse";
            this.champMotDePasse.Size = new System.Drawing.Size(280, 22);
            this.champMotDePasse.UseSystemPasswordChar = true;

            this.boutonConnexion.Location = new System.Drawing.Point(20, 265);
            this.boutonConnexion.Name = "boutonConnexion";
            this.boutonConnexion.Size = new System.Drawing.Size(280, 35);
            this.boutonConnexion.Text = "Se connecter";
            this.boutonConnexion.Click += new System.EventHandler(this.boutonConnexion_Click);

            this.AcceptButton = this.boutonConnexion;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 320);
            this.Controls.Add(this.imageLogo);
            this.Controls.Add(this.etiquetteTitre);
            this.Controls.Add(this.etiquetteLogin);
            this.Controls.Add(this.champLogin);
            this.Controls.Add(this.etiquetteMotDePasse);
            this.Controls.Add(this.champMotDePasse);
            this.Controls.Add(this.boutonConnexion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ConnexionForm";
            this.Text = "Connexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.imageLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox imageLogo;
        private System.Windows.Forms.Label etiquetteTitre;
        private System.Windows.Forms.Label etiquetteLogin;
        private System.Windows.Forms.TextBox champLogin;
        private System.Windows.Forms.Label etiquetteMotDePasse;
        private System.Windows.Forms.TextBox champMotDePasse;
        private System.Windows.Forms.Button boutonConnexion;
    }
}
