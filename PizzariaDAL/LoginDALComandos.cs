using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pizzaria.PizzariaDAL
{
    public class LoginDALComandos
    {
        public string mensagem = "";
        public bool existe = false;
        SqlCommand comando = new SqlCommand();
        Conexao con = new Conexao();
        SqlDataReader dr;
        public bool verificarLogin(string login, string senha)
        {
            comando.CommandText = "select * from dados_clientes where email = @login and senha = @senha";
            comando.Parameters.AddWithValue("@login", login);
            comando.Parameters.AddWithValue("@senha", senha);
            try
            {
                comando.Connection = con.conectar();
                dr = comando.ExecuteReader();
                if (dr.HasRows)
                {
                    existe = true;
                }
            }
            catch
            {
                MessageBox.Show("Erro no Banco de dados");
            }
            return existe;
        }
    }
}
