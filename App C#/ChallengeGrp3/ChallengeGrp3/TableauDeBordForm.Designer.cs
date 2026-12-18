namespace ChallengeGrp3
{
    partial class TableauDeBordForm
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
            this.etiquetteLettresRecues = new System.Windows.Forms.Label();
            this.etiquetteLettresATraiter = new System.Windows.Forms.Label();
            this.etiquetteAFabriquer = new System.Windows.Forms.Label();
            this.etiquetteAEmballer = new System.Windows.Forms.Label();
            this.etiquettePrets = new System.Windows.Forms.Label();
            this.etiquetteMateriaux = new System.Windows.Forms.Label();
            this.tableauMateriaux = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.tableauMateriaux)).BeginInit();
            this.SuspendLayout();

            this.etiquetteLettresRecues.Location = new System.Drawing.Point(20, 20);
            this.etiquetteLettresRecues.Size = new System.Drawing.Size(300, 25);
            this.etiquetteLettresRecues.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.etiquetteLettresATraiter.Location = new System.Drawing.Point(20, 50);
            this.etiquetteLettresATraiter.Size = new System.Drawing.Size(300, 25);
            this.etiquetteLettresATraiter.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.etiquetteAFabriquer.Location = new System.Drawing.Point(20, 80);
            this.etiquetteAFabriquer.Size = new System.Drawing.Size(300, 25);
            this.etiquetteAFabriquer.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.etiquetteAEmballer.Location = new System.Drawing.Point(20, 110);
            this.etiquetteAEmballer.Size = new System.Drawing.Size(300, 25);
            this.etiquetteAEmballer.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.etiquettePrets.Location = new System.Drawing.Point(20, 140);
            this.etiquettePrets.Size = new System.Drawing.Size(300, 25);
            this.etiquettePrets.Font = new System.Drawing.Font("Segoe UI", 11F);

            this.etiquetteMateriaux.Location = new System.Drawing.Point(20, 180);
            this.etiquetteMateriaux.Size = new System.Drawing.Size(300, 25);
            this.etiquetteMateriaux.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold);
            this.etiquetteMateriaux.Text = "État des matériaux";

            this.tableauMateriaux.Location = new System.Drawing.Point(20, 210);
            this.tableauMateriaux.Name = "tableauMateriaux";
            this.tableauMateriaux.Size = new System.Drawing.Size(560, 260);
            this.tableauMateriaux.ReadOnly = true;
            this.tableauMateriaux.AllowUserToAddRows = false;
            this.tableauMateriaux.AllowUserToDeleteRows = false;
            this.tableauMateriaux.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableauMateriaux.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.tableauMateriaux_DataBindingComplete);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 490);
            this.Controls.Add(this.etiquetteLettresRecues);
            this.Controls.Add(this.etiquetteLettresATraiter);
            this.Controls.Add(this.etiquetteAFabriquer);
            this.Controls.Add(this.etiquetteAEmballer);
            this.Controls.Add(this.etiquettePrets);
            this.Controls.Add(this.etiquetteMateriaux);
            this.Controls.Add(this.tableauMateriaux);
            this.Name = "TableauDeBordForm";
            this.Text = "Tableau de bord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.TableauDeBordForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableauMateriaux)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label etiquetteLettresRecues;
        private System.Windows.Forms.Label etiquetteLettresATraiter;
        private System.Windows.Forms.Label etiquetteAFabriquer;
        private System.Windows.Forms.Label etiquetteAEmballer;
        private System.Windows.Forms.Label etiquettePrets;
        private System.Windows.Forms.Label etiquetteMateriaux;
        private System.Windows.Forms.DataGridView tableauMateriaux;
    }
}
