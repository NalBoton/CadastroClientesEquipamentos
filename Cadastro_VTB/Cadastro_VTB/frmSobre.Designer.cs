namespace Cadastro_VTB
{
    partial class frmSobre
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
            btnOK = new Button();
            lblSobre = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.Transparent;
            btnOK.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(323, 316);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(151, 61);
            btnOK.TabIndex = 1;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // lblSobre
            // 
            lblSobre.AutoSize = true;
            lblSobre.BackColor = Color.Transparent;
            lblSobre.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSobre.Location = new Point(213, 82);
            lblSobre.Name = "lblSobre";
            lblSobre.Size = new Size(386, 60);
            lblSobre.TabIndex = 0;
            lblSobre.Text = "                      Criado por:\r\nNaor Boton Lopes de Queiroz da Silva";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(273, 181);
            label1.Name = "label1";
            label1.Size = new Size(266, 60);
            label1.TabIndex = 1;
            label1.Text = "Orientado pelo professor:\r\n       Matheus Nardes";
            // 
            // frmSobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(lblSobre);
            Controls.Add(btnOK);
            Name = "frmSobre";
            Text = "frmSobre";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnOK;
        private Label lblSobre;
        private Label label1;
    }
}