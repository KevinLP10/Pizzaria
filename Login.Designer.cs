namespace Pizzaria
{
    partial class loginForm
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
            this.loginButton = new System.Windows.Forms.Button();
            this.voltarButton = new System.Windows.Forms.Button();
            this.usuarioEmailLabel = new System.Windows.Forms.Label();
            this.senhaLabel = new System.Windows.Forms.Label();
            this.usuarioEmailTextBox = new System.Windows.Forms.TextBox();
            this.senhaTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // loginButton
            // 
            this.loginButton.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.loginButton.Location = new System.Drawing.Point(88, 147);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(109, 49);
            this.loginButton.TabIndex = 0;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = true;
            this.loginButton.Click += new System.EventHandler(this.login_Click);
            // 
            // voltarButton
            // 
            this.voltarButton.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.voltarButton.Location = new System.Drawing.Point(274, 147);
            this.voltarButton.Name = "voltarButton";
            this.voltarButton.Size = new System.Drawing.Size(109, 49);
            this.voltarButton.TabIndex = 1;
            this.voltarButton.Text = "Voltar";
            this.voltarButton.UseVisualStyleBackColor = true;
            this.voltarButton.Click += new System.EventHandler(this.voltar_Click);
            // 
            // usuarioEmailLabel
            // 
            this.usuarioEmailLabel.AutoSize = true;
            this.usuarioEmailLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.usuarioEmailLabel.Location = new System.Drawing.Point(20, 68);
            this.usuarioEmailLabel.Name = "usuarioEmailLabel";
            this.usuarioEmailLabel.Size = new System.Drawing.Size(96, 16);
            this.usuarioEmailLabel.TabIndex = 2;
            this.usuarioEmailLabel.Text = "Digite seu Email:";
            // 
            // senhaLabel
            // 
            this.senhaLabel.AutoSize = true;
            this.senhaLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.senhaLabel.Location = new System.Drawing.Point(30, 98);
            this.senhaLabel.Name = "senhaLabel";
            this.senhaLabel.Size = new System.Drawing.Size(86, 16);
            this.senhaLabel.TabIndex = 3;
            this.senhaLabel.Text = "Digite a senha:";
            // 
            // usuarioEmailTextBox
            // 
            this.usuarioEmailTextBox.Location = new System.Drawing.Point(122, 66);
            this.usuarioEmailTextBox.Name = "usuarioEmailTextBox";
            this.usuarioEmailTextBox.Size = new System.Drawing.Size(299, 20);
            this.usuarioEmailTextBox.TabIndex = 4;
            // 
            // senhaTextBox
            // 
            this.senhaTextBox.Location = new System.Drawing.Point(122, 98);
            this.senhaTextBox.Name = "senhaTextBox";
            this.senhaTextBox.Size = new System.Drawing.Size(299, 20);
            this.senhaTextBox.TabIndex = 5;
            this.senhaTextBox.UseSystemPasswordChar = true;
            // 
            // loginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(445, 224);
            this.Controls.Add(this.senhaTextBox);
            this.Controls.Add(this.usuarioEmailTextBox);
            this.Controls.Add(this.senhaLabel);
            this.Controls.Add(this.usuarioEmailLabel);
            this.Controls.Add(this.voltarButton);
            this.Controls.Add(this.loginButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "loginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button voltarButton;
        private System.Windows.Forms.Label usuarioEmailLabel;
        private System.Windows.Forms.Label senhaLabel;
        private System.Windows.Forms.TextBox usuarioEmailTextBox;
        private System.Windows.Forms.TextBox senhaTextBox;
    }
}