using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
using Mane.Helpers;


namespace RegenerarPdfs
{
    public partial class Form1 : Form, IConfig
    {
        public BindingList<ParametrosDelRpt> ParametrosDeRpt { get; set; }
        public SiElAdjuntoNoExiste SiPdfNoExiste { get => (SiElAdjuntoNoExiste)cbSiNoExisteArchivo.SelectedValue; }
        public Config Config => Config.Current;
        public string RutaRpt { get => tbReporte.Text; set => tbReporte.Text = value; }
        public string ConsultaODocNums { get => rtbConsulta.Text; set => rtbConsulta.Text = value; }
        public string KeyParam { get => tbKeyParam.Text; set => tbKeyParam.Text = value; }
        public string Tabla { get
            {
                switch ((TipoObjeto)cbTabla.SelectedValue)
                {
                    case TipoObjeto.Factura:
                        return "OINV";
                    case TipoObjeto.NotaCredito:
                        return "ORIN";
                    case TipoObjeto.Pago:
                        return "ORCT";
                    case TipoObjeto.FacturaAnticipo:
                        return "ODPI";
                    default:
                        return "OINV";
                }
            } set
            {
                switch (value)
                {
                    case "OINV":
                        cbTabla.SelectedValue = TipoObjeto.Factura;
                        break;
                    case "ORIN":
                        cbTabla.SelectedValue = TipoObjeto.NotaCredito;
                        break;
                    case "ORCT":
                        cbTabla.SelectedValue = TipoObjeto.Pago;
                        break;
                    case "ODPI":
                        cbTabla.SelectedValue = TipoObjeto.FacturaAnticipo;
                        break;
                    default:
                       // cbTabla.SelectedIndex = 0;
                        break;
                }
            }
        }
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
            Bd.JsonEncryptPassword = "mane123";
            Mane.BD.Forms.Helper.SuscribeFormToConfigKeyCombination(this);
            ParametrosDeRpt = new BindingList<ParametrosDelRpt>();
            dataGridView1.DataSource = ParametrosDeRpt;
            CargarConfig();
            Utils.EnumToComboBox<TipoObjeto>(cbTabla);
            Utils.EnumToComboBox<SiElAdjuntoNoExiste>(cbSiNoExisteArchivo);
        }

        public enum TipoObjeto
        {
            Factura,
            NotaCredito,
            Pago,
            FacturaAnticipo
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
            c.KeyParam = KeyParam;
            c.ParametrosDeRpt.Clear();
            foreach (var item in ParametrosDeRpt)
            {
                c.ParametrosDeRpt.Add(item);
            }
            c.Save();
        }
        private void CargarConfig()
        {

            Bd.Conexiones.Clear();
            Bd.Conexiones.AddRange(Bd.LoadConnectionsFromFile());
            var c = Config;
            RutaRpt = c.RutaRpt;
            ConsultaODocNums = c.ConsultaODocNums;
            AdjuntarEnAnexos = c.AdjuntarEnAnexos;
            Tabla = c.Tabla;
            BuscarPorDocNum = c.BuscarPorDocNum;
            CampodeUsuario = c.CampodeUsuario;
            KeyParam = c.KeyParam;
            foreach (var item in c.ParametrosDeRpt)
            {
                ParametrosDeRpt.Add(item);
            }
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
                if (ConsultaODocNums.ToLower().Contains("select"))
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
                //if (string.IsNullOrWhiteSpace(KeyParam))
                //{
                //    tbKeyParam.Focus();
                //    throw new Exception("Falta el nombre del parámetro clave");
                //}
                    

                var rpt = new ReportDocument();
                rpt.Load(RutaRpt);
                var c = Bd.Conexiones[0];
                //rpt.SetDatabaseLogon(c.Usuario, c.Contrasena, c.ServerName(), c.NombreBD);
                var crConnectionInfo = new ConnectionInfo()
                {
                    UserID = c.Usuario,
                    Password = c.Contrasena,
                    ServerName = c.ServerName(),
                    DatabaseName = c.NombreBD
                };
                void setLoginTables(ReportDocument r)
                {
                    foreach (Table table in r.Database.Tables)
                    {
                        var crtableLogoninfo = table.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        table.ApplyLogOnInfo(crtableLogoninfo);
                    }
                    try
                    {
                        if (r.Subreports.Count > 0)
                        {
                            foreach (ReportDocument rs in r.Subreports)
                            {
                                setLoginTables(rs);
                            }
                        }
                    }
                    catch (Exception)
                    {

                        //throw;
                    }
                }
                setLoginTables(rpt);
               
                AddLog("Creando reportes...");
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
                    if (string.IsNullOrWhiteSpace(KeyParam))
                    {
                        rpt.SetParameterValue(0, docEntry);
                    }
                    else
                    {
                        rpt.SetParameterValue(KeyParam, docEntry);
                    }
                        
                    foreach (var p in ParametrosDeRpt)
                    {
                        if (string.IsNullOrWhiteSpace(p.Nombre))
                            continue;
                        rpt.SetParameterValue(p.Nombre, p.Valor);
                    }
                   // rpt.Refresh();
                    try
                    {
                        rpt.ExportToDisk(ExportFormatType.PortableDocFormat, rutaPdf);
                        AddLog($"Exportado -> {item} {rutaPdf}");
                    }
                    catch (Exception e)
                    {
                        AddLog($"Error -> {docEntry} {e.Message}");
                    }
                   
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
