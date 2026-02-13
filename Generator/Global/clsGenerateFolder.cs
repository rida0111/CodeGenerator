using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Global
{
    public class clsGenerateFolder
    {
        public static void CreateFolder(string foldername,string SubFolder="")
        {
            string path = "C:\\";
            string FullPath = Path.Combine(path, foldername, SubFolder);

            Directory.CreateDirectory(FullPath);
        }
    }
}
