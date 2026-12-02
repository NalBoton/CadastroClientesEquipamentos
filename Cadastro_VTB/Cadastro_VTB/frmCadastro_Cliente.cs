using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro_VTB
{
    public partial class frmCadastro_Cliente : Form
    {
        public frmCadastro_Cliente()
        {
            InitializeComponent();
        }

        private void lblIdade_Cliente_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastro_Cliente_Click(object sender, EventArgs e)
        {
            string nome = txtNome_Cliente.Text;
            string ramo = txtRamo_Cliente.Text;
            string telefone = txtTelefone_Cliente.Text;

            string mensagem = $"Cadastro concluído. Confira os dados abaixo:\n\n" +
                     $"Nome: {nome}\n" +
                     $"Ramo: {ramo}\n" +
                     $"Telefone: {telefone}";

            MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //limpar o campo
            txtNome_Cliente.Clear();
            txtRamo_Cliente.Clear();
            txtTelefone_Cliente.Clear();
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
