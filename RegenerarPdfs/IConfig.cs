using System.Collections.Generic;

namespace RegenerarPdfs
{
    public interface IConfig
    {
        bool AdjuntarEnAnexos { get; set; }
        bool BuscarPorDocNum { get; set; }
        string CampodeUsuario { get; set; }
        string ConsultaODocNums { get; set; }
        string RutaRpt { get; set; }
        string Tabla { get; set; }
    }
}