namespace Cadastro_VTB
{
    partial class frmMenu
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
            lblPainel = new Label();
            btnClientes = new Button();
            btnEstoque = new Button();
            btnSuporte = new Button();
            btnSair = new Button();
            lblSubTitulo = new Label();
            lblOla = new Label();
            menuStrip1 = new MenuStrip();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            trocaDeUsuárioToolStripMenuItem = new ToolStripMenuItem();
            sairDoSistemaToolStripMenuItem = new ToolStripMenuItem();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            equipamentosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblPainel
            // 
            lblPainel.AutoSize = true;
            lblPainel.BackColor = Color.Transparent;
            lblPainel.Font = new Font("Segoe UI", 18F);
            lblPainel.ForeColor = Color.Black;
            lblPainel.Location = new Point(304, 51);
            lblPainel.Name = "lblPainel";
            lblPainel.Size = new Size(248, 32);
            lblPainel.TabIndex = 0;
            lblPainel.Text = "PAINEL DE CONTROLE";
            // 
            // btnClientes
            // 
            btnClientes.Font = new Font("Segoe UI", 15F);
            btnClientes.Location = new Point(289, 244);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(260, 44);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "CLIENTES";
            btnClientes.UseVisualStyleBackColor = true;
            // 
            // btnEstoque
            // 
            btnEstoque.Font = new Font("Segoe UI", 15F);
            btnEstoque.Location = new Point(289, 294);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(260, 47);
            btnEstoque.TabIndex = 2;
            btnEstoque.Text = "ESTOQUE";
            btnEstoque.UseVisualStyleBackColor = true;
            // 
            // btnSuporte
            // 
            btnSuporte.Font = new Font("Segoe UI", 15F);
            btnSuporte.Location = new Point(289, 347);
            btnSuporte.Name = "btnSuporte";
            btnSuporte.Size = new Size(260, 40);
            btnSuporte.TabIndex = 3;
            btnSuporte.Text = "SUPORTE";
            btnSuporte.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Segoe UI", 15F);
            btnSair.Location = new Point(289, 393);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(260, 42);
            btnSair.TabIndex = 4;
            btnSair.Text = "SAIR";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // lblSubTitulo
            // 
            lblSubTitulo.AutoSize = true;
            lblSubTitulo.BackColor = Color.Transparent;
            lblSubTitulo.Font = new Font("Segoe UI", 18F);
            lblSubTitulo.ForeColor = Color.Black;
            lblSubTitulo.Location = new Point(271, 83);
            lblSubTitulo.Name = "lblSubTitulo";
            lblSubTitulo.Size = new Size(300, 32);
            lblSubTitulo.TabIndex = 5;
            lblSubTitulo.Text = "Escolha uma opção abaixo:";
            lblSubTitulo.Click += label1_Click;
            // 
            // lblOla
            // 
            lblOla.BackColor = Color.Transparent;
            lblOla.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOla.ForeColor = Color.Black;
            lblOla.Location = new Point(275, 176);
            lblOla.Name = "lblOla";
            lblOla.Size = new Size(300, 32);
            lblOla.TabIndex = 6;
            lblOla.Text = "texto temporário";
            lblOla.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { sistemaToolStripMenuItem, cadastroToolStripMenuItem, ajudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(836, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { trocaDeUsuárioToolStripMenuItem, sairDoSistemaToolStripMenuItem });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(60, 20);
            sistemaToolStripMenuItem.Text = "Sistema";
            sistemaToolStripMenuItem.Click += sistemaToolStripMenuItem_Click;
            // 
            // trocaDeUsuárioToolStripMenuItem
            // 
            trocaDeUsuárioToolStripMenuItem.Name = "trocaDeUsuárioToolStripMenuItem";
            trocaDeUsuárioToolStripMenuItem.Size = new Size(180, 22);
            trocaDeUsuárioToolStripMenuItem.Text = "Troca de Usuário";
            trocaDeUsuárioToolStripMenuItem.Click += trocaDeUsuárioToolStripMenuItem_Click;
            // 
            // sairDoSistemaToolStripMenuItem
            // 
            sairDoSistemaToolStripMenuItem.Name = "sairDoSistemaToolStripMenuItem";
            sairDoSistemaToolStripMenuItem.Size = new Size(180, 22);
            sairDoSistemaToolStripMenuItem.Text = "Sair do Sistema";
            sairDoSistemaToolStripMenuItem.Click += sairDoSistemaToolStripMenuItem_Click;
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { equipamentosToolStripMenuItem, clientesToolStripMenuItem });
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(66, 20);
            cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // equipamentosToolStripMenuItem
            // 
            equipamentosToolStripMenuItem.Name = "equipamentosToolStripMenuItem";
            equipamentosToolStripMenuItem.Size = new Size(180, 22);
            equipamentosToolStripMenuItem.Text = "Equipamentos";
            equipamentosToolStripMenuItem.Click += equipamentosToolStripMenuItem_Click;
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(180, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sobreToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(50, 20);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(180, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(836, 564);
            Controls.Add(lblOla);
            Controls.Add(lblSubTitulo);
            Controls.Add(btnSair);
            Controls.Add(btnSuporte);
            Controls.Add(btnEstoque);
            Controls.Add(btnClientes);
            Controls.Add(lblPainel);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmMenu";
            Text = "Form1";
            FormClosed += frmMenu_FormClosed;
            Load += frmMenu_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPainel;
        private Button btnClientes;
        private Button btnEstoque;
        private Button btnSuporte;
        private Button btnSair;
        private Label lblSubTitulo;
        private Label lblOla;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem trocaDeUsuárioToolStripMenuItem;
        private ToolStripMenuItem sairDoSistemaToolStripMenuItem;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem equipamentosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
    }
}