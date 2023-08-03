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
        [JsonIgnore]
        public Conexion Conexion => new Conexion
        {
            Nombre = "1",
            TipoDeBaseDeDatos = TipoDeBD,
            Servidor = Servidor,
            NombreBD = NombreBd,
            Usuario = Usuario,
            Contrasena = Contrasena,
            Driver = Driver,
            Puerto = Puerto

        };
        public bool AdjuntarEnAnexos { get; set; }
        public bool BuscarPorDocNum { get; set; }
        public string CampodeUsuario { get; set; }
        public string ConsultaODocNums { get; set; }
        public string RutaRpt { get; set; }
        public string Tabla { get; set; }
        public string Servidor { get; set; }
        public string NombreBd { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public int Puerto { get; set; }
        public string Driver { get; set; }
        public TipoDeBd TipoDeBD { get; set; }
        public string VersionDeCrystal { get; set; }

        public void Save()
        {
            Archivos.EscribirEnArchivo(JsonConvert.SerializeObject(this,Formatting.Indented), RutaConfig(), true);
        }
    }
}
