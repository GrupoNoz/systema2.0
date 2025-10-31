using Google.Apis.Services;

namespace Envio_Automatico_Gmail
{
    internal class DriveService
    {
        private BaseClientService.Initializer initializer;

        public DriveService(BaseClientService.Initializer initializer)
        {
            this.initializer = initializer;
        }

        public static object Scope { get; internal set; }
        public object Files { get; internal set; }
    }
}