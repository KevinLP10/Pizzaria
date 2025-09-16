using MySql.Data.MySqlClient;
using Pizzaria.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaria
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, EventArgs e)
        {
            Controle controle = new Controle();
            controle.acessar(usuarioEmailTextBox.Text, senhaTextBox.Text);
            if (controle.mensagem.Equals("")) 
            { 
                if (controle.existe)
                {
                    MessageBox.Show("Logado com sucesso", "Entrando" ,MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cardapioForm card = new cardapioForm();
                    card.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Login ou senha não encontrados", "ERRO!", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }

        }

        private void voltar_Click(object sender, EventArgs e)
        { 
            this.Hide();
            var c = new pizzariaForm();
            c.ShowDialog();
        }
    }
}
