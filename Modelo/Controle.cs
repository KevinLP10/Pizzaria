using Pizzaria.PizzariaDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Pizzaria.Modelo
{
    public class Controle
    {
        public bool existe;
        public string mensagem = string.Empty;
        public bool acessar(string login, string senha)
        {
            LoginDALComandos logindal = new LoginDALComandos();
            existe = logindal.verificarLogin(login, senha);
            if (!logindal.mensagem.Equals(""))
            {
                this.mensagem = logindal.mensagem;
            }
            return existe;
        }

    }
}
