using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Envio_Automatico_Gmail
{
    public partial class Form1 : Form
    {
        GmailService _gmailService;
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void EnviarMenssagem_Click(object sender, EventArgs e)
        {
        
            try
            {
                if (_gmailService == null)
                {
                    MessageBox.Show("Você precisa autenticar no Gmail antes de enviar uma mensagem.");
                    return;
                }

                string destinatario = txtPara.Text.Trim();
                string assunto = txtAssunto.Text.Trim();
                string corpo = txtCorpo.Text.Trim();

                if (string.IsNullOrEmpty(destinatario) ||
                    string.IsNullOrEmpty(assunto) ||
                    string.IsNullOrEmpty(corpo))
                {
                    MessageBox.Show("Preencha todos os campos antes de enviar o e-mail.");
                    return;
                }

                // Cria a mensagem base
                var mimeMessage = new MimeKit.MimeMessage();
                mimeMessage.From.Add(new MimeKit.MailboxAddress("Seu Nome", "seuemail@gmail.com"));

                foreach (string en in destinatario.Split(';'))
                {
                    if (!string.IsNullOrWhiteSpace(en))
                        mimeMessage.To.Add(MimeKit.MailboxAddress.Parse(en));
                }

                mimeMessage.Subject = assunto;

                // Cria corpo do e-mail com texto + anexos
                var multipart = new MimeKit.Multipart("mixed");

              
                var textPart = new MimeKit.TextPart("plain")
                {
                    Text = corpo
                };
                multipart.Add(textPart);

                // Adiciona os anexos
                if (caminhosArquivos.Count > 0)
                {
                    foreach (var caminho in caminhosArquivos)
                    {
                        if (File.Exists(caminho))
                        {
                            var anexo = new MimeKit.MimePart()
                            {
                                Content = new MimeKit.MimeContent(File.OpenRead(caminho)),
                                ContentDisposition = new MimeKit.ContentDisposition(MimeKit.ContentDisposition.Attachment),
                                ContentTransferEncoding = MimeKit.ContentEncoding.Base64,
                                FileName = Path.GetFileName(caminho)
                            };
                            multipart.Add(anexo);
                        }
                    }
                }

                mimeMessage.Body = multipart;

                // Converte para Base64 e envia
                using (var stream = new MemoryStream())
                {
                    await mimeMessage.WriteToAsync(stream);
                    var raw = Convert.ToBase64String(stream.ToArray())
                        .Replace('+', '-')
                        .Replace('/', '_')
                        .Replace("=", "");

                    var message = new Google.Apis.Gmail.v1.Data.Message
                    {
                        Raw = raw
                    };

                    await _gmailService.Users.Messages.Send(message, "me").ExecuteAsync();
                }

                MessageBox.Show("E-mail enviado com sucesso com anexos!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao enviar o e-mail: {ex.Message}");
            }
        }
        private async void Autenticar_Click(object sender, EventArgs e)
        {
            try
            {
                // Caminho para o arquivo de credenciais (client_secret.json)
                string credPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "client_secret.json");
                if (!File.Exists(credPath))
                {
                    MessageBox.Show("Arquivo 'client_secret.json' não encontrado. Coloque-o na pasta do executável.");
                    return;
                }
                UserCredential _credential;
                using (var stream = new FileStream(credPath, FileMode.Open, FileAccess.Read))
                {
                    // Diretório onde o token será salvo (para não precisar autenticar toda vez)
                    string tokenDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                        ".credentials",
                        "gmail-dotnet-winforms"
                    );

                    var dataStore = new FileDataStore(tokenDir, true);

                    // Autenticação do usuário (abre navegador para login e consentimento)
                    string[] scopes = new[]
                         {
                            GmailService.Scope.GmailReadonly,
                            GmailService.Scope.GmailSend
                        };

                    // Autenticação do usuário (abre navegador para login e consentimento)
                    _credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.FromStream(stream).Secrets,
                        scopes,
                        "user",
                        CancellationToken.None,
                        dataStore
                    );
                }

                // Cria o serviço Gmail usando as credenciais obtidas
                _gmailService = new GmailService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = _credential,
                    ApplicationName = "Envio Gmail"
                });

                // Obtém e mostra o e-mail do usuário autenticado
                string emailUsuario = await ObterEmailUsuarioAsync();
                MessageBox.Show($"Autenticação concluída!\nUsuário: {emailUsuario}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro na autenticação: {ex.Message}");
            }
        }

        // Retorna o e-mail da conta autenticada
        private async Task<string> ObterEmailUsuarioAsync()
        {
            if (_gmailService == null)
                return null;

            var profileRequest = _gmailService.Users.GetProfile("me");
            var profile = await profileRequest.ExecuteAsync();
            return profile?.EmailAddress;
        }

        private List<string> caminhosArquivos = new List<string>();
        private void BtnAnexo_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog ofd = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Todos os Arquivos (*.*)|*.*", // Filtro opcional
                Title = "Selecione os arquivos para anexar"
            };
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                caminhosArquivos.Clear();

                // Adiciona todos os arquivos selecionados
                caminhosArquivos.AddRange(ofd.FileNames);

                // Exibe os caminhos concatenados em um TextBox
                textArquivo.Text = string.Join(";", caminhosArquivos);

            }
        }
    }
}


