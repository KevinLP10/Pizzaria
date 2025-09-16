using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzaria
{
    public partial class cadastroForm : Form
    {
        public cadastroForm()
        {
            InitializeComponent();
        }

        private void voltarButton_Click(object sender, EventArgs e)
        {
            this.Show();
            this.Hide();
            var c = new pizzariaForm();
            c.ShowDialog();
        }

        private void cadastrarButton_Click(object sender, EventArgs e)
        {
            
            try
            {
                MySqlConnection objetoConexao = new MySqlConnection(@"server=localhost;port=3306;User Id= root; database=bd_clientes; password=Pizzaria87@");
                objetoConexao.Open();

                    MySqlCommand ObjetoDeComando = new MySqlCommand("insert into dados_clientes (id, nome, email, endereco, senha) values (null, ?, ?, ?, ?)", objetoConexao);

                    if (nomeTextBox.Text != null && emailTextBox.Text != null && enderecoTextBox.Text != null && senhaTextBox.Text != null && senhaTextBox.Text == confirmarSenhaTextBox.Text && confirmarSenhaTextBox.Text != null)
                    {
                        ObjetoDeComando.Parameters.Add("@nome", MySqlDbType.VarChar, 60).Value = nomeTextBox.Text;
                        nomeTextBox.Text = string.Empty;
                        ObjetoDeComando.Parameters.Add("@email", MySqlDbType.VarChar, 60).Value = emailTextBox.Text;
                        emailTextBox.Text = string.Empty;
                        ObjetoDeComando.Parameters.Add("@endereco", MySqlDbType.VarChar, 100).Value = enderecoTextBox.Text;
                        enderecoTextBox.Text = string.Empty;
                        ObjetoDeComando.Parameters.Add("@senha", MySqlDbType.VarChar, 60).Value = senhaTextBox.Text;
                        senhaTextBox.Text = string.Empty;
                        confirmarSenhaTextBox.Text = string.Empty;
                        ObjetoDeComando.ExecuteNonQuery();

                    MessageBox.Show("Cadastro Criado com Sucesso");
                }
                    else
                    {
                        MessageBox.Show("Ainda existem campos vazios, ou as senhas não correspondem");
                    }
                

                objetoConexao.Close();
            } 
            catch {
                MessageBox.Show("Não foi possível conectar");
               
            }
        }
    }
}
