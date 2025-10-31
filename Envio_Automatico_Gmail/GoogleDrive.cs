using envio.Properties;
using Envio_Automatico_Gmail;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace envio
{
    public partial class frmPrincipal : Form
    {
        private DriveService service;
        private bool autenticado = false;
        private string id_pasta;
        private List<string> caminhosArquivos = new List<string>();

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void Autenticar()
        {
            autenticado = false;
            try
            {
                MemoryStream ms = new MemoryStream();
                StreamWriter sw = new StreamWriter(ms);
                sw.Write(Properties.Resources.Clientes);
                sw.Flush();
                ms.Position = 0;

                string credPath = $"{Application.StartupPath}\\tokenClient";
                var credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(ms).Secrets,
                    new[] { DriveService.Scope.DriveFile },
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true)
                ).Result;

                service = new DriveService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Upload Google Drive WinForms",
                });

                autenticado = true;
            }
            catch (Exception ex)
            {
                autenticado = false;
                MessageBox.Show("❌ Erro na autenticação: " + ex.Message);
            }
        }

        private string GeraDiretorio(string nomePasta)
        {
            if (!autenticado)
                Autenticar();

            try
            {
                var listRequest = service.Files.List();
                listRequest.Q = $"mimeType='application/vnd.google-apps.folder' and name='{nomePasta}' and trashed=false";
                listRequest.Fields = "files(id, name)";
                var listResponse = listRequest.Execute();

                string pastaPrincipalId;

                if (listResponse.Files != null && listResponse.Files.Count > 0)
                {
                    pastaPrincipalId = listResponse.Files[0].Id;
                }
                else
                {
                    var folderMetadata = new File()
                    {
                        Name = nomePasta,
                        MimeType = "application/vnd.google-apps.folder"
                    };

                    var createRequest = service.Files.Create(folderMetadata);
                    createRequest.Fields = "id, name";
                    var folder = createRequest.Execute();
                    pastaPrincipalId = folder.Id;
                }

                return pastaPrincipalId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Erro ao criar pasta: " + ex.Message);
                return "";
            }
        }
    }
}
