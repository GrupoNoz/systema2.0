using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Envio_Automatico_Gmail
{
    public partial class Login : Form
    {
        private string connectionString = "Server=localhost;Database=sistema_beta_2;User Id=sa;Password=1234;";

        public Login()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string email = txtUsuario.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha o email e a senha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"
                    SELECT SenhaHash, DiasLicencaAnual, DiasLicencaMedica, TipoLicenca, DataExpiracaoLicenca
                    FROM Usuarios
                    WHERE UPPER(LTRIM(RTRIM(Email))) = UPPER(LTRIM(RTRIM(@Email)))";

                DataTable dtUser = new DataTable();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dtUser);
                    }
                }

                if (dtUser.Rows.Count == 0)
                {
                    MessageBox.Show("Usuário não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string storedHash = dtUser.Rows[0]["SenhaHash"].ToString().Trim();
                string senhaHash = GerarHashSHA256(senha).Trim();

                if (!string.Equals(storedHash, senhaHash, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Usuário ou senha incorretos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Valores nulos tratados
                int diasAnual = dtUser.Rows[0]["DiasLicencaAnual"] is DBNull ? 0 : Convert.ToInt32(dtUser.Rows[0]["DiasLicencaAnual"]);
                int diasMedica = dtUser.Rows[0]["DiasLicencaMedica"] is DBNull ? 0 : Convert.ToInt32(dtUser.Rows[0]["DiasLicencaMedica"]);
                string tipoLicenca = dtUser.Rows[0]["TipoLicenca"] is DBNull ? "Free" : dtUser.Rows[0]["TipoLicenca"].ToString();
                DateTime dataExpiracao = dtUser.Rows[0]["DataExpiracaoLicenca"] is DBNull ? DateTime.Now : Convert.ToDateTime(dtUser.Rows[0]["DataExpiracaoLicenca"]);

                // Abre tela principal
                Principal prin = new Principal(diasAnual, diasMedica, tipoLicenca, dataExpiracao);
                prin.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar efetuar login: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GerarHashSHA256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(texto);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            cadastrar cd = new cadastrar();
            cd.Show();
        }
    }
}
