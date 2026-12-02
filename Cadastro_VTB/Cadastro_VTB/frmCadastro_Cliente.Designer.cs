namespace Cadastro_VTB
{
    partial class frmCadastro_Cliente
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
            lblTitulo_cad_Cliente = new Label();
            lblSubTitulo_cad_Cliente = new Label();
            lblRamo_Cliente = new Label();
            txtRamo_Cliente = new TextBox();
            txtNome_Cliente = new TextBox();
            lblNome_Cliente = new Label();
            btnCadastro_Cliente = new Button();
            lblTelefone_Cliente = new Label();
            cbbRamo = new ComboBox();
            SuspendLayout();
            // 
            // lblTitulo_cad_Cliente
            // 
            lblTitulo_cad_Cliente.AutoSize = true;
            lblTitulo_cad_Cliente.BackColor = Color.Transparent;
            lblTitulo_cad_Cliente.Font = new Font("Segoe UI", 20F);
            lblTitulo_cad_Cliente.Location = new Point(239, 23);
            lblTitulo_cad_Cliente.Name = "lblTitulo_cad_Cliente";
            lblTitulo_cad_Cliente.Size = new Size(310, 37);
            lblTitulo_cad_Cliente.TabIndex = 6;
            lblTitulo_cad_Cliente.Text = "CADASTRO DE CLIENTES";
            // 
            // lblSubTitulo_cad_Cliente
            // 
            lblSubTitulo_cad_Cliente.AutoSize = true;
            lblSubTitulo_cad_Cliente.BackColor = Color.Transparent;
            lblSubTitulo_cad_Cliente.Font = new Font("Segoe UI", 18F);
            lblSubTitulo_cad_Cliente.ForeColor = Color.Black;
            lblSubTitulo_cad_Cliente.Location = new Point(214, 60);
            lblSubTitulo_cad_Cliente.Name = "lblSubTitulo_cad_Cliente";
            lblSubTitulo_cad_Cliente.Size = new Size(360, 32);
            lblSubTitulo_cad_Cliente.TabIndex = 7;
            lblSubTitulo_cad_Cliente.Text = "Favor preencha os dados abaixo:";
            // 
            // lblRamo_Cliente
            // 
            lblRamo_Cliente.AutoSize = true;
            lblRamo_Cliente.BackColor = Color.Transparent;
            lblRamo_Cliente.Font = new Font("Segoe UI", 12F);
            lblRamo_Cliente.Location = new Point(297, 126);
            lblRamo_Cliente.Name = "lblRamo_Cliente";
            lblRamo_Cliente.Size = new Size(54, 21);
            lblRamo_Cliente.TabIndex = 12;
            lblRamo_Cliente.Text = "Ramo:";
            lblRamo_Cliente.Click += lblIdade_Cliente_Click;
            // 
            // txtRamo_Cliente
            // 
            txtRamo_Cliente.Location = new Point(298, 159);
            txtRamo_Cliente.Name = "txtRamo_Cliente";
            txtRamo_Cliente.Size = new Size(206, 23);
            txtRamo_Cliente.TabIndex = 11;
            // 
            // txtNome_Cliente
            // 
            txtNome_Cliente.Location = new Point(70, 159);
            txtNome_Cliente.Name = "txtNome_Cliente";
            txtNome_Cliente.Size = new Size(206, 23);
            txtNome_Cliente.TabIndex = 10;
            // 
            // lblNome_Cliente
            // 
            lblNome_Cliente.AutoSize = true;
            lblNome_Cliente.BackColor = Color.Transparent;
            lblNome_Cliente.Font = new Font("Segoe UI", 12F);
            lblNome_Cliente.Location = new Point(70, 125);
            lblNome_Cliente.Name = "lblNome_Cliente";
            lblNome_Cliente.Size = new Size(56, 21);
            lblNome_Cliente.TabIndex = 9;
            lblNome_Cliente.Text = "Nome:";
            // 
            // btnCadastro_Cliente
            // 
            btnCadastro_Cliente.Font = new Font("Segoe UI", 16F);
            btnCadastro_Cliente.Location = new Point(297, 316);
            btnCadastro_Cliente.Name = "btnCadastro_Cliente";
            btnCadastro_Cliente.Size = new Size(206, 47);
            btnCadastro_Cliente.TabIndex = 8;
            btnCadastro_Cliente.Text = "Cadastrar";
            btnCadastro_Cliente.UseVisualStyleBackColor = true;
            btnCadastro_Cliente.Click += btnCadastro_Cliente_Click;
            // 
            // lblTelefone_Cliente
            // 
            lblTelefone_Cliente.AutoSize = true;
            lblTelefone_Cliente.BackColor = Color.Transparent;
            lblTelefone_Cliente.Font = new Font("Segoe UI", 12F);
            lblTelefone_Cliente.Location = new Point(519, 126);
            lblTelefone_Cliente.Name = "lblTelefone_Cliente";
            lblTelefone_Cliente.Size = new Size(70, 21);
            lblTelefone_Cliente.TabIndex = 14;
            lblTelefone_Cliente.Text = "Telefone:";
            // 
            // cbbRamo
            // 
            cbbRamo.FormattingEnabled = true;
            cbbRamo.Items.AddRange(new object[] { "Tecnologia", "Alimentação", "Vestuário", "Saúde" });
            cbbRamo.Location = new Point(519, 159);
            cbbRamo.Name = "cbbRamo";
            cbbRamo.Size = new Size(206, 23);
            cbbRamo.TabIndex = 15;
            cbbRamo.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // frmCadastro_Cliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(cbbRamo);
            Controls.Add(lblTelefone_Cliente);
            Controls.Add(lblRamo_Cliente);
            Controls.Add(txtRamo_Cliente);
            Controls.Add(txtNome_Cliente);
            Controls.Add(lblNome_Cliente);
            Controls.Add(btnCadastro_Cliente);
            Controls.Add(lblSubTitulo_cad_Cliente);
            Controls.Add(lblTitulo_cad_Cliente);
            Name = "frmCadastro_Cliente";
            Text = "frmCadastro_Cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo_cad_Cliente;
        private Label lblSubTitulo_cad_Cliente;
        private Label lblRamo_Cliente;
        private TextBox txtRamo_Cliente;
        private TextBox txtNome_Cliente;
        private Label lblNome_Cliente;
        private Button btnCadastro_Cliente;
        private Label lblTelefone_Cliente;
        private TextBox txtTelefone_Cliente;
        private ComboBox cbbRamo;
    }
}