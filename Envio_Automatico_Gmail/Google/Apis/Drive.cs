using System.Collections.Generic;

namespace Google.Apis
{
    internal class Drive
    {
        internal class v3
        {
            internal class Data
            {
                internal class File
                {
                    public File()
                    {
                    }

                    public string Name { get; set; }
                    public List<string> Parents { get; set; }
                    public string MimeType { get; internal set; }
                }
            }
        }
    }
}