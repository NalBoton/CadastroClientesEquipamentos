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
    public partial class frmMenu : Form
    {
        //construtor customizado q exige o nome do usuário
        public frmMenu(string nomeusuario)
        {
            InitializeComponent();

            //atualização da label com o nome
            lblOla.Text = "Bem vindo(a), " + nomeusuario + "!";
        }
        public frmMenu()
        {
            InitializeComponent();
        }


        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            //encerrar compilamento
            Application.Exit();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void sistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void trocaDeUsuárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sairDoSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSobre sobre = new frmSobre();
            sobre.ShowDialog();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastro_Cliente sobre = new frmCadastro_Cliente();
            sobre.ShowDialog();
        }

        private void equipamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastro_Equipamentos sobre = new frmCadastro_Equipamentos();
            sobre.ShowDialog();
        }
    }
}
