namespace Cadastro_VTB
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) {
                MessageBox.Show(" Por favor insira seu nome completo", "ERRO",  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //limpar o campo
                txtNome.Clear();

                //focar no erro do animal
                txtNome.Focus();

                //parar a execução
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                MessageBox.Show("Por favor insira a sua idade", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtIdade.Clear();

                txtIdade.Focus();

                return;
            }

            //esconder a tela de login

            //exibir a tela do menu
            frmMenu dashboard = new frmMenu(txtNome.Text);
            this.Hide();
            dashboard.ShowDialog();
        }

    }
}
