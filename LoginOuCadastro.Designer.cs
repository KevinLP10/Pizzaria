namespace Pizzaria
{
    partial class pizzariaForm
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.temcadastroLabel = new System.Windows.Forms.Label();
            this.cadastroButton = new System.Windows.Forms.Button();
            this.loginButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // temcadastroLabel
            // 
            this.temcadastroLabel.AutoSize = true;
            this.temcadastroLabel.Font = new System.Drawing.Font("Kristen ITC", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.temcadastroLabel.Location = new System.Drawing.Point(40, 49);
            this.temcadastroLabel.Name = "temcadastroLabel";
            this.temcadastroLabel.Size = new System.Drawing.Size(353, 27);
            this.temcadastroLabel.TabIndex = 1;
            this.temcadastroLabel.Text = "Já possui cadastro na nossa Pizzaria?";
            // 
            // cadastroButton
            // 
            this.cadastroButton.BackColor = System.Drawing.Color.CornflowerBlue;
            this.cadastroButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cadastroButton.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.cadastroButton.Location = new System.Drawing.Point(77, 111);
            this.cadastroButton.Name = "cadastroButton";
            this.cadastroButton.Size = new System.Drawing.Size(88, 39);
            this.cadastroButton.TabIndex = 2;
            this.cadastroButton.Text = "Cadastrar";
            this.cadastroButton.UseVisualStyleBackColor = false;
            this.cadastroButton.Click += new System.EventHandler(this.cadastroButton_Click);
            // 
            // loginButton
            // 
            this.loginButton.BackColor = System.Drawing.Color.CornflowerBlue;
            this.loginButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginButton.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.loginButton.Location = new System.Drawing.Point(265, 111);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(88, 39);
            this.loginButton.TabIndex = 3;
            this.loginButton.Text = "Fazer Login";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // pizzariaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(431, 236);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.cadastroButton);
            this.Controls.Add(this.temcadastroLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "pizzariaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pizzaria Dredfy\'s";
            this.Load += new System.EventHandler(this.pizzariaForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label temcadastroLabel;
        private System.Windows.Forms.Button cadastroButton;
        private System.Windows.Forms.Button loginButton;
    }
}

