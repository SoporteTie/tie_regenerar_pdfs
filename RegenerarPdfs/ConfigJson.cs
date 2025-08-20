using Mane.BD;
using Mane.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegenerarPdfs
{
    public class Config : IConfig
    {
        public Config()
        {
            ParametrosDeRpt = new List<ParametrosDelRpt>();
        }
        public static string RutaBase() => Path.GetDirectoryName(Application.ExecutablePath);
        public static string RutaConfig() => Path.Combine(RutaBase(), "config.json");
        private static Config currentConfig;
        public static Config Current { get
            {
                if (currentConfig == null)
                {
                    var json = Archivos.LeerArchivo(RutaConfig());
                    if (string.IsNullOrEmpty(json))
                        currentConfig = new Config();
                    else currentConfig = JsonConvert.DeserializeObject<Config>(json);
                }
                return currentConfig;
            } }
        public bool AdjuntarEnAnexos { get; set; }
        public bool BuscarPorDocNum { get; set; }
        public string CampodeUsuario { get; set; }
        public string ConsultaODocNums { get; set; }
        public string RutaRpt { get; set; }
        public string Tabla { get; set; }
        public string VersionDeCrystal { get; set; }
        public string KeyParam { get; set; }
        public ICollection<ParametrosDelRpt> ParametrosDeRpt { get; set; }

        public void Save()
        {
            Archivos.EscribirEnArchivo(JsonConvert.SerializeObject(this,Formatting.Indented), RutaConfig(), true);
        }
    }
}
