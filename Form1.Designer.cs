namespace PizzaDesktopApp
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnAcceuil = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAcceuil
            // 
            this.btnAcceuil.AutoEllipsis = true;
            this.btnAcceuil.BackColor = System.Drawing.Color.Olive;
            this.btnAcceuil.Location = new System.Drawing.Point(774, 374);
            this.btnAcceuil.Name = "btnAcceuil";
            this.btnAcceuil.Size = new System.Drawing.Size(87, 52);
            this.btnAcceuil.TabIndex = 0;
            this.btnAcceuil.Text = "let\'s order";
            this.btnAcceuil.UseVisualStyleBackColor = false;
            this.btnAcceuil.Click += new System.EventHandler(this.btnAcceuil_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Olive;
            this.label1.Font = new System.Drawing.Font("Monotype Corsiva", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(175, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(543, 72);
            this.label1.TabIndex = 1;
            this.label1.Text = "SOSO RESTAURANT";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(959, 495);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAcceuil);
            this.Name = "Form1";
            this.Text = "Home Page";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAcceuil;
        private System.Windows.Forms.Label label1;
    }
}

