namespace Cadastro_VTB
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCadastro = new Button();
            lblNome = new Label();
            txtNome = new TextBox();
            txtIdade = new TextBox();
            lblIdade = new Label();
            lblTitulo_cad = new Label();
            SuspendLayout();
            // 
            // btnCadastro
            // 
            btnCadastro.Font = new Font("Segoe UI", 16F);
            btnCadastro.Location = new Point(323, 311);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(206, 47);
            btnCadastro.TabIndex = 0;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += button1_Click;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.Transparent;
            lblNome.Font = new Font("Segoe UI", 12F);
            lblNome.Location = new Point(323, 83);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(56, 21);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(323, 123);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(206, 23);
            txtNome.TabIndex = 2;
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(323, 226);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(206, 23);
            txtIdade.TabIndex = 3;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.BackColor = Color.Transparent;
            lblIdade.Font = new Font("Segoe UI", 12F);
            lblIdade.Location = new Point(324, 193);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(51, 21);
            lblIdade.TabIndex = 4;
            lblIdade.Text = "Idade:";
            // 
            // lblTitulo_cad
            // 
            lblTitulo_cad.AutoSize = true;
            lblTitulo_cad.BackColor = Color.Transparent;
            lblTitulo_cad.Font = new Font("Segoe UI", 20F);
            lblTitulo_cad.Location = new Point(259, 9);
            lblTitulo_cad.Name = "lblTitulo_cad";
            lblTitulo_cad.Size = new Size(363, 37);
            lblTitulo_cad.TabIndex = 5;
            lblTitulo_cad.Text = "FORMULÁRIO DE CADASTRO";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(824, 512);
            Controls.Add(lblTitulo_cad);
            Controls.Add(lblIdade);
            Controls.Add(txtIdade);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(btnCadastro);
            Name = "frmLogin";
            Text = "-";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCadastro;
        private Label lblNome;
        private TextBox txtNome;
        private TextBox txtIdade;
        private Label lblIdade;
        private Label lblTitulo_cad;
    }
}
