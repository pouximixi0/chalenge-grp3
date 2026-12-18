namespace ChallengeGrp3
{
    partial class StocksForm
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
            this.tableauStocks = new System.Windows.Forms.DataGridView();
            this.etiquetteQuantite = new System.Windows.Forms.Label();
            this.champQuantite = new System.Windows.Forms.NumericUpDown();
            this.boutonReapprovisionner = new System.Windows.Forms.Button();
            this.etiquetteAlerte = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tableauStocks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.champQuantite)).BeginInit();
            this.SuspendLayout();

            this.tableauStocks.Location = new System.Drawing.Point(12, 12);
            this.tableauStocks.Name = "tableauStocks";
            this.tableauStocks.Size = new System.Drawing.Size(500, 330);
            this.tableauStocks.ReadOnly = true;
            this.tableauStocks.AllowUserToAddRows = false;
            this.tableauStocks.AllowUserToDeleteRows = false;
            this.tableauStocks.MultiSelect = false;
            this.tableauStocks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableauStocks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableauStocks.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.tableauStocks_DataBindingComplete);

            this.etiquetteQuantite.Location = new System.Drawing.Point(530, 12);
            this.etiquetteQuantite.Size = new System.Drawing.Size(180, 20);
            this.etiquetteQuantite.Text = "Quantité reçue";
            this.champQuantite.Location = new System.Drawing.Point(530, 34);
            this.champQuantite.Name = "champQuantite";
            this.champQuantite.Size = new System.Drawing.Size(180, 22);
            this.champQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.champQuantite.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.champQuantite.Value = new decimal(new int[] { 10, 0, 0, 0 });

            this.boutonReapprovisionner.Location = new System.Drawing.Point(530, 70);
            this.boutonReapprovisionner.Name = "boutonReapprovisionner";
            this.boutonReapprovisionner.Size = new System.Drawing.Size(180, 35);
            this.boutonReapprovisionner.Text = "Réapprovisionner";
            this.boutonReapprovisionner.Click += new System.EventHandler(this.boutonReapprovisionner_Click);

            this.etiquetteAlerte.Location = new System.Drawing.Point(530, 120);
            this.etiquetteAlerte.Size = new System.Drawing.Size(180, 60);
            this.etiquetteAlerte.Text = "En rouge : stock sous le seuil minimum.";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 355);
            this.Controls.Add(this.tableauStocks);
            this.Controls.Add(this.etiquetteQuantite);
            this.Controls.Add(this.champQuantite);
            this.Controls.Add(this.boutonReapprovisionner);
            this.Controls.Add(this.etiquetteAlerte);
            this.Name = "StocksForm";
            this.Text = "Stocks des matériaux";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.StocksForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableauStocks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.champQuantite)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView tableauStocks;
        private System.Windows.Forms.Label etiquetteQuantite;
        private System.Windows.Forms.NumericUpDown champQuantite;
        private System.Windows.Forms.Button boutonReapprovisionner;
        private System.Windows.Forms.Label etiquetteAlerte;
    }
}
