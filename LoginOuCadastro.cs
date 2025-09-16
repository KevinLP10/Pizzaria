using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pizzaria
{
    public partial class pizzariaForm : Form
    {
        public pizzariaForm()
        {
            InitializeComponent();
        }

        private void cadastroButton_Click(object sender, EventArgs e)
        {
            this.Show();
            this.Hide();
            cadastroForm c = new cadastroForm();
            c.ShowDialog();

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            var c = new loginForm();
            c.ShowDialog();
        }

        private void pizzariaForm_Load(object sender, EventArgs e)
        {

        }
    }
}
