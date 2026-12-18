namespace ChallengeGrp3
{
    partial class LettresForm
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
            this.etiquetteLettres = new System.Windows.Forms.Label();
            this.tableauLettres = new System.Windows.Forms.DataGridView();
            this.boutonActualiser = new System.Windows.Forms.Button();
            this.etiquetteMessage = new System.Windows.Forms.Label();
            this.champMessage = new System.Windows.Forms.TextBox();
            this.etiquetteJouets = new System.Windows.Forms.Label();
            this.tableauJouets = new System.Windows.Forms.DataGridView();
            this.boutonAccepter = new System.Windows.Forms.Button();
            this.boutonRefuser = new System.Windows.Forms.Button();
            this.boutonToutAccepter = new System.Windows.Forms.Button();
            this.boutonToutRefuser = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tableauLettres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableauJouets)).BeginInit();
            this.SuspendLayout();

            this.etiquetteLettres.Location = new System.Drawing.Point(12, 12);
            this.etiquetteLettres.Size = new System.Drawing.Size(400, 22);
            this.etiquetteLettres.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.etiquetteLettres.Text = "Lettres à traiter";

            this.tableauLettres.Location = new System.Drawing.Point(12, 38);
            this.tableauLettres.Name = "tableauLettres";
            this.tableauLettres.Size = new System.Drawing.Size(440, 380);
            this.tableauLettres.ReadOnly = true;
            this.tableauLettres.AllowUserToAddRows = false;
            this.tableauLettres.AllowUserToDeleteRows = false;
            this.tableauLettres.MultiSelect = false;
            this.tableauLettres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauLettres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableauLettres.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableauLettres_CellClick);

            this.boutonActualiser.Location = new System.Drawing.Point(12, 428);
            this.boutonActualiser.Name = "boutonActualiser";
            this.boutonActualiser.Size = new System.Drawing.Size(180, 35);
            this.boutonActualiser.Text = "Actualiser la liste";
            this.boutonActualiser.Click += new System.EventHandler(this.boutonActualiser_Click);

            this.etiquetteMessage.Location = new System.Drawing.Point(470, 12);
            this.etiquetteMessage.Size = new System.Drawing.Size(300, 22);
            this.etiquetteMessage.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.etiquetteMessage.Text = "Message de l'enfant";

            this.champMessage.Location = new System.Drawing.Point(470, 38);
            this.champMessage.Name = "champMessage";
            this.champMessage.Size = new System.Drawing.Size(400, 110);
            this.champMessage.Multiline = true;
            this.champMessage.ReadOnly = true;
            this.champMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.etiquetteJouets.Location = new System.Drawing.Point(470, 160);
            this.etiquetteJouets.Size = new System.Drawing.Size(300, 22);
            this.etiquetteJouets.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold);
            this.etiquetteJouets.Text = "Jouets demandés";

            this.tableauJouets.Location = new System.Drawing.Point(470, 186);
            this.tableauJouets.Name = "tableauJouets";
            this.tableauJouets.Size = new System.Drawing.Size(400, 190);
            this.tableauJouets.ReadOnly = true;
            this.tableauJouets.AllowUserToAddRows = false;
            this.tableauJouets.AllowUserToDeleteRows = false;
            this.tableauJouets.MultiSelect = false;
            this.tableauJouets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauJouets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.boutonAccepter.Location = new System.Drawing.Point(470, 386);
            this.boutonAccepter.Name = "boutonAccepter";
            this.boutonAccepter.Size = new System.Drawing.Size(195, 35);
            this.boutonAccepter.Text = "Accepter le jouet";
            this.boutonAccepter.Click += new System.EventHandler(this.boutonAccepter_Click);

            this.boutonRefuser.Location = new System.Drawing.Point(675, 386);
            this.boutonRefuser.Name = "boutonRefuser";
            this.boutonRefuser.Size = new System.Drawing.Size(195, 35);
            this.boutonRefuser.Text = "Refuser le jouet";
            this.boutonRefuser.Click += new System.EventHandler(this.boutonRefuser_Click);

            this.boutonToutAccepter.Location = new System.Drawing.Point(470, 428);
            this.boutonToutAccepter.Name = "boutonToutAccepter";
            this.boutonToutAccepter.Size = new System.Drawing.Size(195, 35);
            this.boutonToutAccepter.Text = "Tout accepter";
            this.boutonToutAccepter.Click += new System.EventHandler(this.boutonToutAccepter_Click);

            this.boutonToutRefuser.Location = new System.Drawing.Point(675, 428);
            this.boutonToutRefuser.Name = "boutonToutRefuser";
            this.boutonToutRefuser.Size = new System.Drawing.Size(195, 35);
            this.boutonToutRefuser.Text = "Tout refuser";
            this.boutonToutRefuser.Click += new System.EventHandler(this.boutonToutRefuser_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 480);
            this.Controls.Add(this.etiquetteLettres);
            this.Controls.Add(this.tableauLettres);
            this.Controls.Add(this.boutonActualiser);
            this.Controls.Add(this.etiquetteMessage);
            this.Controls.Add(this.champMessage);
            this.Controls.Add(this.etiquetteJouets);
            this.Controls.Add(this.tableauJouets);
            this.Controls.Add(this.boutonAccepter);
            this.Controls.Add(this.boutonRefuser);
            this.Controls.Add(this.boutonToutAccepter);
            this.Controls.Add(this.boutonToutRefuser);
            this.Name = "LettresForm";
            this.Text = "Traitement des lettres";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LettresForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableauLettres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableauJouets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label etiquetteLettres;
        private System.Windows.Forms.DataGridView tableauLettres;
        private System.Windows.Forms.Button boutonActualiser;
        private System.Windows.Forms.Label etiquetteMessage;
        private System.Windows.Forms.TextBox champMessage;
        private System.Windows.Forms.Label etiquetteJouets;
        private System.Windows.Forms.DataGridView tableauJouets;
        private System.Windows.Forms.Button boutonAccepter;
        private System.Windows.Forms.Button boutonRefuser;
        private System.Windows.Forms.Button boutonToutAccepter;
        private System.Windows.Forms.Button boutonToutRefuser;
    }
}
