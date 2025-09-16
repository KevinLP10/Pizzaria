namespace Pizzaria
{
    partial class cardapioForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cardapioLabel1 = new System.Windows.Forms.Label();
            this.cardapioLabel2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cardapioLabel1
            // 
            this.cardapioLabel1.AutoSize = true;
            this.cardapioLabel1.Font = new System.Drawing.Font("Kristen ITC", 18.25F);
            this.cardapioLabel1.Location = new System.Drawing.Point(8, 99);
            this.cardapioLabel1.Name = "cardapioLabel1";
            this.cardapioLabel1.Size = new System.Drawing.Size(797, 35);
            this.cardapioLabel1.TabIndex = 0;
            this.cardapioLabel1.Text = "Parabéns, você está logado, agora você tem acesso ao cardápio.";
            // 
            // cardapioLabel2
            // 
            this.cardapioLabel2.AutoSize = true;
            this.cardapioLabel2.Font = new System.Drawing.Font("Kristen ITC", 18.25F);
            this.cardapioLabel2.Location = new System.Drawing.Point(178, 173);
            this.cardapioLabel2.Name = "cardapioLabel2";
            this.cardapioLabel2.Size = new System.Drawing.Size(447, 35);
            this.cardapioLabel2.TabIndex = 1;
            this.cardapioLabel2.Text = "Mais atualizações na próxima Ac...";
            // 
            // cardapioForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 335);
            this.Controls.Add(this.cardapioLabel2);
            this.Controls.Add(this.cardapioLabel1);
            this.Name = "cardapioForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cardápio";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label cardapioLabel1;
        private System.Windows.Forms.Label cardapioLabel2;
    }
}