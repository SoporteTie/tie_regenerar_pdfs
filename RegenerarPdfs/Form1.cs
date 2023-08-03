//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using Mane.BD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mane.CrystalReports;
using Mane.Helpers;

namespace RegenerarPdfs
{
    public partial class Form1 : Form, IConfig
    {
        public SiElAdjuntoNoExiste SiPdfNoExiste { get => (SiElAdjuntoNoExiste)cbSiNoExisteArchivo.SelectedValue; }
        public Config Config => Config.Current;
        public string RutaRpt { get => tbReporte.Text; set => tbReporte.Text = value; }
        public string ConsultaODocNums { get => rtbConsulta.Text; set => rtbConsulta.Text = value; }
        public string Tabla { get => tbTabla.Text; set => tbTabla.Text = value; }
        public string Log { get => rtbLog.Text; set {

                    rtbLog.Text = value; 
            } }
        public bool BuscarPorDocNum
        {
            get => chkDocNum.Checked; set
            {
                chkDocNum.Checked = value;
                chkDocEntry.Checked = !value;
            }
        }
        public bool AdjuntarEnAnexos
        {
            get => chkAnexo.Checked; set
            {
                chkAnexo.Checked = value;
                chkCampoDeUsuario.Checked = !value;
            }
        }
        public string CampodeUsuario { get => tbCampo.Text; set => tbCampo.Text = value; }
        public Form1()
        {
            InitializeComponent();
            CargarConfig();
            Utils.EnumToComboBox<SiElAdjuntoNoExiste>(cbSiNoExisteArchivo);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        public void AddLog(string text)
        {
            Log += text + Environment.NewLine;
        }
        private void GuardarConfig()
        {
            var c = Config.Current;
            c.RutaRpt = RutaRpt;
            c.ConsultaODocNums = ConsultaODocNums;
            c.AdjuntarEnAnexos = AdjuntarEnAnexos;
            c.Tabla = Tabla;
            c.BuscarPorDocNum = BuscarPorDocNum;
            c.CampodeUsuario = CampodeUsuario;
            c.Save();
        }
        private void CargarConfig()
        {

            Bd.Conexiones.Clear();
            var con = Config.Conexion;
            con.Nombre = "1";
            Bd.Conexiones.Add(con);
            var c = Config;
            RutaRpt = c.RutaRpt;
            ConsultaODocNums = c.ConsultaODocNums;
            AdjuntarEnAnexos = c.AdjuntarEnAnexos;
            Tabla = c.Tabla;
            BuscarPorDocNum = c.BuscarPorDocNum;
            CampodeUsuario = c.CampodeUsuario;
            if (Version.TryParse(c.VersionDeCrystal, out Version v))
                Dependencias.VersionDeCrystal = v;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            GuardarConfig();
        }
        private void GenerarPdfs()
        {
            
            Log = "";
            try
            {
                AddLog("Probando conexion con BD...");
                if (!Bd.TestConection(Bd.Conexiones[0])){
                    AddLog("La conexion ha fallado " + Bd.LastErrorDescription);
                    return;
                }
                else
                {
                    AddLog("Conectado");
                }
               
                AddLog("Cargando Datos...");
                var docs = new List<int>();
                if (string.IsNullOrEmpty(ConsultaODocNums))
                    throw new Exception("La consulta o docnums esta vacio");
                if (ConsultaODocNums.Contains("select"))
                {
                    var dt = Bd.RawQuery(ConsultaODocNums).Get();
                    foreach (DataRow r in dt.Rows)
                    {
                        if (int.TryParse(r[0].ToString(), out int entry))
                            docs.Add(entry);
                        else
                            throw new Exception($"El valor '{r[0]}' retornado por la consulta no es un numero");
                    }
                }
                else
                {
                    var aux = ConsultaODocNums.Split(',');
                    foreach (var item in aux)
                    {
                        if (int.TryParse(item, out int entry))
                            docs.Add(entry);
                        else
                            throw new Exception($"El valor '{item}' ingresado no es un numero");
                    }
                }
                if (!File.Exists(RutaRpt))
                    throw new Exception("El reporte especificado no existe");

                var rpt = new ReportDocument();
                rpt.Load(RutaRpt);
                var c = Bd.Conexiones[0];
                rpt.SetDatabaseLogon(c.Usuario, c.Contrasena);
                foreach (var item in docs)
                {
                    var docEntry = item;
                    if (BuscarPorDocNum)
                    {
                        docEntry = Convert.ToInt32(Bd.Query(Tabla).Select("DocEntry")
                            .Where("DocNum", item).GetScalar());
                    }
                    string rutaPdf;
                    if (AdjuntarEnAnexos)
                    {
                        var dt = Bd.Query(Tabla + " t0")
                            .Join("ATC1 t1", "t1.AbsEntry", "t0.AtcEntry")
                            .Where("t1.FileExt", "pdf")
                            .Select("t1.trgtPath", "t1.FileName", "t1.FileExt")
                            .Where("t0.DocEntry",docEntry)
                            .Get();
                        if (dt.Rows.Count == 0)
                            rutaPdf = "";
                        else
                        {
                            var r = dt.Rows[dt.Rows.Count - 1];
                            rutaPdf = Path.Combine(r["trgtPath"].ToString(), $"{r["FileName"]}.{r["FileExt"]}");
                        }
                        

                    }
                    else
                    {
                        rutaPdf = Bd.Query(Tabla).Select(CampodeUsuario).Where("DocEntry", docEntry).GetScalar()?.ToString();
                    }

                    if (string.IsNullOrEmpty(rutaPdf))
                    {
                        switch (SiPdfNoExiste)
                        {
                            case SiElAdjuntoNoExiste.LanzarExepcion:
                                throw new Exception($"no se encontró el archivo {rutaPdf}  docentry: {docEntry}");
                            case SiElAdjuntoNoExiste.Omitir:
                                AddLog("Archvo omitido -> " + docEntry);
                                continue;
                            case SiElAdjuntoNoExiste.CrearArchivo:
                                rutaPdf = Path.GetDirectoryName(Application.ExecutablePath);
                                Directory.CreateDirectory(Tabla);
                                rutaPdf = Path.Combine(rutaPdf, Tabla, docEntry + ".pdf");
                                break;
                            default:
                                break;
                        }
                        
                    }
                        
                    AddLog("Creando reportes...");
                    rpt.SetParameterValue(0, docEntry);
                    Mane.Helpers.Log.Add(docEntry.ToString());
                    try
                    {
                        rpt.ExportToDisk(CrystalExportFormat.PortableDocFormat, rutaPdf);
                    }
                    catch (Exception e)
                    {
                        AddLog($"Error -> {docEntry} {e.Message}");
                    }
                    AddLog($"Exportado -> {item} {rutaPdf}");
                }
                rpt.Dispose();
            }
            catch (Exception e)
            {
                AddLog(e.ToString());
            }
            
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            GenerarPdfs();
            Cursor = Cursors.Default;
        }
    }
    public enum SiElAdjuntoNoExiste
    {
        LanzarExepcion,
        Omitir,
        CrearArchivo
    }
}
