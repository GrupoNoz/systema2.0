namespace envio
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtNomePasta = new System.Windows.Forms.TextBox();
            this.BtnCriar = new System.Windows.Forms.Button();
            this.btnSelecionar = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtArquivo = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtNomePasta);
            this.groupBox2.Controls.Add(this.BtnCriar);
            this.groupBox2.Controls.Add(this.btnSelecionar);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.txtArquivo);
            this.groupBox2.Controls.Add(this.btnEnviar);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(810, 547);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "EnvioGoogle";
            // 
            // txtNomePasta
            // 
            this.txtNomePasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomePasta.Location = new System.Drawing.Point(15, 29);
            this.txtNomePasta.Name = "txtNomePasta";
            this.txtNomePasta.Size = new System.Drawing.Size(237, 28);
            this.txtNomePasta.TabIndex = 6;
            // 
            // BtnCriar
            // 
            this.BtnCriar.Location = new System.Drawing.Point(278, 21);
            this.BtnCriar.Name = "BtnCriar";
            this.BtnCriar.Size = new System.Drawing.Size(186, 49);
            this.BtnCriar.TabIndex = 5;
            this.BtnCriar.Text = "CriarPasta";
            this.BtnCriar.UseVisualStyleBackColor = true;
            // 
            // btnSelecionar
            // 
            this.btnSelecionar.Location = new System.Drawing.Point(278, 76);
            this.btnSelecionar.Name = "btnSelecionar";
            this.btnSelecionar.Size = new System.Drawing.Size(186, 53);
            this.btnSelecionar.TabIndex = 0;
            this.btnSelecionar.Text = "Selecionar";
            this.btnSelecionar.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(6, 335);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(289, 57);
            this.button2.TabIndex = 3;
            this.button2.Text = "AutenticarGoogleDrive";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // txtArquivo
            // 
            this.txtArquivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtArquivo.Location = new System.Drawing.Point(15, 86);
            this.txtArquivo.Name = "txtArquivo";
            this.txtArquivo.Size = new System.Drawing.Size(237, 28);
            this.txtArquivo.TabIndex = 2;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(142, 180);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(212, 58);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = true;
            // 
            // frmPrincipal
            // 
            this.ClientSize = new System.Drawing.Size(715, 537);
            this.Name = "frmPrincipal";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtNomePasta;
        private System.Windows.Forms.Button BtnCriar;
        private System.Windows.Forms.Button btnSelecionar;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtArquivo;
        private System.Windows.Forms.Button btnEnviar;
    }
}