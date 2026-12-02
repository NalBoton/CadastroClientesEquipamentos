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
    public partial class frmCadastro_Equipamentos : Form
    {
        public frmCadastro_Equipamentos()
        {
            InitializeComponent();
        }

        private void btnCadastro_Cliente_Click(object sender, EventArgs e)
        {
            string nome = txtNome_Ferramenta.Text;
            string peco = txtPeco_Ferramenta.Text;
            string quant = txtQuant_Ferramenta.Text;
            string forne = txtFornecedor_Ferramenta.Text;

            string mensagem = $"Cadastro concluído. Confira os dados abaixo:\n\n" +
                     $"Nome: {nome}\n" +
                     $"Preço: {peco}\n" +
                     $"Quantidade: {quant}\n" +
                     $"Fornecedor: {forne}";

            MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //limpar o campo
            txtNome_Ferramenta.Clear();
            txtPeco_Ferramenta.Clear();
            txtQuant_Ferramenta.Clear();
            txtFornecedor_Ferramenta.Clear();
        }
    }
}
