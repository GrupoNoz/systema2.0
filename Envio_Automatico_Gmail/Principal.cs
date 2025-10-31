using System;
using System.Drawing;
using System.Windows.Forms;

namespace Envio_Automatico_Gmail
{
    public partial class Principal : Form
    {
        private DateTime dataExpiracao;

        public Principal(DateTime dataExpiracao)
        {
            InitializeComponent();
            this.dataExpiracao = dataExpiracao;
        }

        public Principal()
        {
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            ExibirDiasLicenca();
        }

        private void ExibirDiasLicenca()
        {
            int diasRestantes = (dataExpiracao - DateTime.Now).Days;

            if (diasRestantes > 0)
            {
                lblLicenca.Text = $"Licença válida por {diasRestantes} dia(s).";
                lblLicenca.ForeColor = Color.Green;
            }
            else
            {
                lblLicenca.Text = "Licença expirada.";
                lblLicenca.ForeColor = Color.Red;
                MessageBox.Show("Sua licença expirou. Entre em contato com o suporte.");
                Application.Exit();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.MdiParent = this;
            f.Dock = DockStyle.Fill;
            f.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Licenca l = new Licenca();
            l.MdiParent = this;
            l.Dock = DockStyle.Fill;
            l.Show();
        }
        private int diasLicencaAnual;
        private int diasLicencaMedica;
        private string tipoLicenca;
        public Principal(int diasAnual, int diasMedica, string tipoLicenca, DateTime dataExpiracao)
        {
            InitializeComponent();
            this.diasLicencaAnual = diasAnual;
            this.diasLicencaMedica = diasMedica;
            this.tipoLicenca = tipoLicenca;
            this.dataExpiracao = dataExpiracao;
        }

        public Principal(string tipoLicenca, DateTime dataExpiracao)
        {
            this.tipoLicenca = tipoLicenca;
            this.dataExpiracao = dataExpiracao;
        }

        private void lblLicenca_Click(object sender, EventArgs e)
        {
            int diasRestantes = (dataExpiracao - DateTime.Now).Days;

            if (diasRestantes > 0)
            {
                lblLicenca.Text = $"Licença: {tipoLicenca}\n" +
                                  $"Dias de Licença Anual: {diasLicencaAnual}\n" +
                                  $"Dias de Licença Médica: {diasLicencaMedica}\n" +
                                  $"Validade: {diasRestantes} dia(s) restantes.";
                lblLicenca.ForeColor = Color.Green;
            }
            else
            {
                lblLicenca.Text = "Licença expirada.";
                lblLicenca.ForeColor = Color.Red;
                MessageBox.Show("Sua licença expirou. Entre em contato com o suporte.");
                Application.Exit();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            GoogleDrive gd = new GoogleDrive();
            gd.MdiParent = this;
            gd.Dock = DockStyle.Fill;
            gd.Show();
        }
    }
}
