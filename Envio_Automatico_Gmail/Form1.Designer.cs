namespace Envio_Automatico_Gmail
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textArquivo = new System.Windows.Forms.TextBox();
            this.BtnAnexo = new System.Windows.Forms.Button();
            this.txtAssunto = new System.Windows.Forms.TextBox();
            this.txtPara = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCorpo = new System.Windows.Forms.TextBox();
            this.EnviarMenssagem = new System.Windows.Forms.Button();
            this.Autenticar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textArquivo);
            this.groupBox1.Controls.Add(this.BtnAnexo);
            this.groupBox1.Controls.Add(this.txtAssunto);
            this.groupBox1.Controls.Add(this.txtPara);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtCorpo);
            this.groupBox1.Controls.Add(this.EnviarMenssagem);
            this.groupBox1.Controls.Add(this.Autenticar);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(866, 785);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Email Automatico";
            // 
            // textArquivo
            // 
            this.textArquivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textArquivo.Location = new System.Drawing.Point(151, 472);
            this.textArquivo.Name = "textArquivo";
            this.textArquivo.Size = new System.Drawing.Size(209, 38);
            this.textArquivo.TabIndex = 10;
            // 
            // BtnAnexo
            // 
            this.BtnAnexo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAnexo.Location = new System.Drawing.Point(12, 468);
            this.BtnAnexo.Name = "BtnAnexo";
            this.BtnAnexo.Size = new System.Drawing.Size(123, 44);
            this.BtnAnexo.TabIndex = 9;
            this.BtnAnexo.Text = "Anexo";
            this.BtnAnexo.UseVisualStyleBackColor = true;
            this.BtnAnexo.Click += new System.EventHandler(this.BtnAnexo_Click);
            // 
            // txtAssunto
            // 
            this.txtAssunto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssunto.Location = new System.Drawing.Point(151, 97);
            this.txtAssunto.Name = "txtAssunto";
            this.txtAssunto.Size = new System.Drawing.Size(463, 35);
            this.txtAssunto.TabIndex = 8;
            // 
            // txtPara
            // 
            this.txtPara.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPara.Location = new System.Drawing.Point(151, 45);
            this.txtPara.Multiline = true;
            this.txtPara.Name = "txtPara";
            this.txtPara.Size = new System.Drawing.Size(463, 35);
            this.txtPara.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(54, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 31);
            this.label3.TabIndex = 5;
            this.label3.Text = "Assunto:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(73, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 31);
            this.label1.TabIndex = 3;
            this.label1.Text = "Para:";
            // 
            // txtCorpo
            // 
            this.txtCorpo.Location = new System.Drawing.Point(77, 148);
            this.txtCorpo.Multiline = true;
            this.txtCorpo.Name = "txtCorpo";
            this.txtCorpo.Size = new System.Drawing.Size(549, 254);
            this.txtCorpo.TabIndex = 2;
            // 
            // EnviarMenssagem
            // 
            this.EnviarMenssagem.Location = new System.Drawing.Point(386, 461);
            this.EnviarMenssagem.Name = "EnviarMenssagem";
            this.EnviarMenssagem.Size = new System.Drawing.Size(201, 51);
            this.EnviarMenssagem.TabIndex = 1;
            this.EnviarMenssagem.Text = "Enviar Menssagem";
            this.EnviarMenssagem.UseVisualStyleBackColor = true;
            this.EnviarMenssagem.Click += new System.EventHandler(this.EnviarMenssagem_Click);
            // 
            // Autenticar
            // 
            this.Autenticar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Autenticar.Location = new System.Drawing.Point(43, 553);
            this.Autenticar.Name = "Autenticar";
            this.Autenticar.Size = new System.Drawing.Size(224, 58);
            this.Autenticar.TabIndex = 0;
            this.Autenticar.Text = "AutenticarGmail";
            this.Autenticar.UseVisualStyleBackColor = true;
            this.Autenticar.Click += new System.EventHandler(this.Autenticar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(866, 785);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtCorpo;
        private System.Windows.Forms.Button EnviarMenssagem;
        private System.Windows.Forms.Button Autenticar;
        private System.Windows.Forms.TextBox txtAssunto;
        private System.Windows.Forms.TextBox txtPara;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnAnexo;
        private System.Windows.Forms.TextBox textArquivo;
    }
}

