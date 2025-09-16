namespace Pizzaria
{
    partial class cadastroForm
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
            this.senhaLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.endereçoLabel = new System.Windows.Forms.Label();
            this.confirmarSenhaLabel = new System.Windows.Forms.Label();
            this.usuarioLabel = new System.Windows.Forms.Label();
            this.nomeTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.senhaTextBox = new System.Windows.Forms.TextBox();
            this.confirmarSenhaTextBox = new System.Windows.Forms.TextBox();
            this.enderecoTextBox = new System.Windows.Forms.TextBox();
            this.voltarButton = new System.Windows.Forms.Button();
            this.cadastrarButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // senhaLabel
            // 
            this.senhaLabel.AutoSize = true;
            this.senhaLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.senhaLabel.Location = new System.Drawing.Point(37, 102);
            this.senhaLabel.Name = "senhaLabel";
            this.senhaLabel.Size = new System.Drawing.Size(88, 16);
            this.senhaLabel.TabIndex = 0;
            this.senhaLabel.Text = "Digite a Senha:";
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.emailLabel.Location = new System.Drawing.Point(40, 69);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(85, 16);
            this.emailLabel.TabIndex = 1;
            this.emailLabel.Text = "Digite o Email:";
            // 
            // endereçoLabel
            // 
            this.endereçoLabel.AutoSize = true;
            this.endereçoLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.endereçoLabel.Location = new System.Drawing.Point(62, 160);
            this.endereçoLabel.Name = "endereçoLabel";
            this.endereçoLabel.Size = new System.Drawing.Size(63, 16);
            this.endereçoLabel.TabIndex = 2;
            this.endereçoLabel.Text = "Endereço:";
            // 
            // confirmarSenhaLabel
            // 
            this.confirmarSenhaLabel.AutoSize = true;
            this.confirmarSenhaLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.confirmarSenhaLabel.Location = new System.Drawing.Point(21, 129);
            this.confirmarSenhaLabel.Name = "confirmarSenhaLabel";
            this.confirmarSenhaLabel.Size = new System.Drawing.Size(104, 16);
            this.confirmarSenhaLabel.TabIndex = 3;
            this.confirmarSenhaLabel.Text = "Confirme a senha:";
            // 
            // usuarioLabel
            // 
            this.usuarioLabel.AutoSize = true;
            this.usuarioLabel.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.usuarioLabel.Location = new System.Drawing.Point(24, 39);
            this.usuarioLabel.Name = "usuarioLabel";
            this.usuarioLabel.Size = new System.Drawing.Size(101, 16);
            this.usuarioLabel.TabIndex = 4;
            this.usuarioLabel.Text = "Nome de usuário:";
            // 
            // nomeTextBox
            // 
            this.nomeTextBox.Location = new System.Drawing.Point(131, 39);
            this.nomeTextBox.Name = "nomeTextBox";
            this.nomeTextBox.Size = new System.Drawing.Size(284, 20);
            this.nomeTextBox.TabIndex = 5;
            // 
            // emailTextBox
            // 
            this.emailTextBox.Location = new System.Drawing.Point(131, 69);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(284, 20);
            this.emailTextBox.TabIndex = 6;
            // 
            // senhaTextBox
            // 
            this.senhaTextBox.Location = new System.Drawing.Point(131, 100);
            this.senhaTextBox.Name = "senhaTextBox";
            this.senhaTextBox.Size = new System.Drawing.Size(284, 20);
            this.senhaTextBox.TabIndex = 7;
            this.senhaTextBox.UseSystemPasswordChar = true;
            // 
            // confirmarSenhaTextBox
            // 
            this.confirmarSenhaTextBox.Location = new System.Drawing.Point(131, 127);
            this.confirmarSenhaTextBox.Name = "confirmarSenhaTextBox";
            this.confirmarSenhaTextBox.Size = new System.Drawing.Size(284, 20);
            this.confirmarSenhaTextBox.TabIndex = 8;
            this.confirmarSenhaTextBox.UseSystemPasswordChar = true;
            // 
            // enderecoTextBox
            // 
            this.enderecoTextBox.Location = new System.Drawing.Point(131, 158);
            this.enderecoTextBox.Name = "enderecoTextBox";
            this.enderecoTextBox.Size = new System.Drawing.Size(284, 20);
            this.enderecoTextBox.TabIndex = 9;
            // 
            // voltarButton
            // 
            this.voltarButton.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.voltarButton.Location = new System.Drawing.Point(287, 213);
            this.voltarButton.Name = "voltarButton";
            this.voltarButton.Size = new System.Drawing.Size(103, 48);
            this.voltarButton.TabIndex = 11;
            this.voltarButton.Text = "Voltar";
            this.voltarButton.UseVisualStyleBackColor = true;
            this.voltarButton.Click += new System.EventHandler(this.voltarButton_Click);
            // 
            // cadastrarButton
            // 
            this.cadastrarButton.Font = new System.Drawing.Font("Kristen ITC", 8.25F);
            this.cadastrarButton.Location = new System.Drawing.Point(87, 213);
            this.cadastrarButton.Name = "cadastrarButton";
            this.cadastrarButton.Size = new System.Drawing.Size(103, 48);
            this.cadastrarButton.TabIndex = 12;
            this.cadastrarButton.Text = "Cadastrar";
            this.cadastrarButton.UseVisualStyleBackColor = true;
            this.cadastrarButton.Click += new System.EventHandler(this.cadastrarButton_Click);
            // 
            // cadastroForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(446, 285);
            this.Controls.Add(this.cadastrarButton);
            this.Controls.Add(this.voltarButton);
            this.Controls.Add(this.enderecoTextBox);
            this.Controls.Add(this.confirmarSenhaTextBox);
            this.Controls.Add(this.senhaTextBox);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.nomeTextBox);
            this.Controls.Add(this.usuarioLabel);
            this.Controls.Add(this.confirmarSenhaLabel);
            this.Controls.Add(this.endereçoLabel);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.senhaLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "cadastroForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label senhaLabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label endereçoLabel;
        private System.Windows.Forms.Label confirmarSenhaLabel;
        private System.Windows.Forms.Label usuarioLabel;
        private System.Windows.Forms.TextBox nomeTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox senhaTextBox;
        private System.Windows.Forms.TextBox confirmarSenhaTextBox;
        private System.Windows.Forms.TextBox enderecoTextBox;
        private System.Windows.Forms.Button voltarButton;
        private System.Windows.Forms.Button cadastrarButton;
    }
}