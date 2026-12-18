namespace ChallengeGrp3
{
    partial class CompositionForm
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
            this.etiquetteJouet = new System.Windows.Forms.Label();
            this.tableauComposition = new System.Windows.Forms.DataGridView();
            this.etiquetteMateriau = new System.Windows.Forms.Label();
            this.listeMateriaux = new System.Windows.Forms.ComboBox();
            this.etiquetteQuantite = new System.Windows.Forms.Label();
            this.champQuantite = new System.Windows.Forms.NumericUpDown();
            this.boutonAjouter = new System.Windows.Forms.Button();
            this.boutonRetirer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tableauComposition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.champQuantite)).BeginInit();
            this.SuspendLayout();

            this.etiquetteJouet.Location = new System.Drawing.Point(12, 12);
            this.etiquetteJouet.Size = new System.Drawing.Size(500, 25);
            this.etiquetteJouet.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold);

            this.tableauComposition.Location = new System.Drawing.Point(12, 45);
            this.tableauComposition.Name = "tableauComposition";
            this.tableauComposition.Size = new System.Drawing.Size(400, 280);
            this.tableauComposition.ReadOnly = true;
            this.tableauComposition.AllowUserToAddRows = false;
            this.tableauComposition.AllowUserToDeleteRows = false;
            this.tableauComposition.MultiSelect = false;
            this.tableauComposition.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauComposition.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.etiquetteMateriau.Location = new System.Drawing.Point(430, 45);
            this.etiquetteMateriau.Size = new System.Drawing.Size(180, 20);
            this.etiquetteMateriau.Text = "Matériau";
            this.listeMateriaux.Location = new System.Drawing.Point(430, 67);
            this.listeMateriaux.Name = "listeMateriaux";
            this.listeMateriaux.Size = new System.Drawing.Size(180, 24);
            this.listeMateriaux.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.etiquetteQuantite.Location = new System.Drawing.Point(430, 100);
            this.etiquetteQuantite.Size = new System.Drawing.Size(180, 20);
            this.etiquetteQuantite.Text = "Quantité";
            this.champQuantite.Location = new System.Drawing.Point(430, 122);
            this.champQuantite.Name = "champQuantite";
            this.champQuantite.Size = new System.Drawing.Size(180, 22);
            this.champQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.champQuantite.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.champQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.boutonAjouter.Location = new System.Drawing.Point(430, 160);
            this.boutonAjouter.Name = "boutonAjouter";
            this.boutonAjouter.Size = new System.Drawing.Size(180, 35);
            this.boutonAjouter.Text = "Ajouter / modifier";
            this.boutonAjouter.Click += new System.EventHandler(this.boutonAjouter_Click);

            this.boutonRetirer.Location = new System.Drawing.Point(430, 205);
            this.boutonRetirer.Name = "boutonRetirer";
            this.boutonRetirer.Size = new System.Drawing.Size(180, 35);
            this.boutonRetirer.Text = "Retirer";
            this.boutonRetirer.Click += new System.EventHandler(this.boutonRetirer_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 340);
            this.Controls.Add(this.etiquetteJouet);
            this.Controls.Add(this.tableauComposition);
            this.Controls.Add(this.etiquetteMateriau);
            this.Controls.Add(this.listeMateriaux);
            this.Controls.Add(this.etiquetteQuantite);
            this.Controls.Add(this.champQuantite);
            this.Controls.Add(this.boutonAjouter);
            this.Controls.Add(this.boutonRetirer);
            this.Name = "CompositionForm";
            this.Text = "Composition du jouet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CompositionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableauComposition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.champQuantite)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label etiquetteJouet;
        private System.Windows.Forms.DataGridView tableauComposition;
        private System.Windows.Forms.Label etiquetteMateriau;
        private System.Windows.Forms.ComboBox listeMateriaux;
        private System.Windows.Forms.Label etiquetteQuantite;
        private System.Windows.Forms.NumericUpDown champQuantite;
        private System.Windows.Forms.Button boutonAjouter;
        private System.Windows.Forms.Button boutonRetirer;
    }
}
