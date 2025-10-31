using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Envio_Automatico_Gmail
{
    public partial class cadastrar : Form
    {
        private string connectionString = "Server=localhost;Database=sistema_beta_2;User Id=sa;Password=1234;";

        public cadastrar()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("E-mail inválido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Verifica se o email já existe
                    string verificar = "SELECT COUNT(*) FROM Usuarios WHERE Email = @Email";
                    using (SqlCommand cmdVerificar = new SqlCommand(verificar, conn))
                    {
                        cmdVerificar.Parameters.AddWithValue("@Email", email);
                        int existe = (int)cmdVerificar.ExecuteScalar();
                        if (existe > 0)
                        {
                            MessageBox.Show("E-mail já cadastrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Gera hash SHA256 da senha
                    string senhaHash = GerarHashSHA256(senha);

                    // Insere usuário
                    string query = @"
                        INSERT INTO Usuarios 
                        (Nome, Email, SenhaHash, DiasLicencaAnual, DiasLicencaMedica, TipoLicenca, DataExpiracaoLicenca)
                        VALUES 
                        (@Nome, @Email, @SenhaHash, @DiasAnual, @DiasMedica, @TipoLicenca, @DataExpiracao)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nome", nome);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@SenhaHash", senhaHash);
                        cmd.Parameters.AddWithValue("@DiasAnual", 0);
                        cmd.Parameters.AddWithValue("@DiasMedica", 0);
                        cmd.Parameters.AddWithValue("@TipoLicenca", "Free");
                        cmd.Parameters.AddWithValue("@DataExpiracao", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNome.Clear();
                    txtEmail.Clear();
                    txtSenha.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
