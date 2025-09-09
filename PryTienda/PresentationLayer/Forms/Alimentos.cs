using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace PryTienda
{
    public partial class Alimentos : Form
    {
        private string ultimoZPL = "";
        private int idSeleccionado = -1;
        private string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        public Alimentos()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form5_Load);
            tblProductos.CellClick += tblProductos_CellClick;
            this.WindowState = FormWindowState.Maximized;
            

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    string consulta = "SELECT ID_Producto, NumeroSerie, Producto, Descripcion, Precio, Existencias FROM Alimentos WHERE status = 1";  // <-- Cambiado aquí
                    SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    tblProductos.DataSource = tabla;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar productos: " + ex.Message);
                }
            }
        }

        private void tblProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = tblProductos.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["ID_Producto"].Value);
                string producto = fila.Cells["Producto"].Value.ToString();
                string descripcion = fila.Cells["Descripcion"].Value.ToString();
                string precio = fila.Cells["Precio"].Value.ToString();
                string existencias = fila.Cells["Existencias"].Value.ToString();
                string serie = fila.Cells["NumeroSerie"].Value.ToString();

                // Llenar los TextBox
                txtProducto.Text = producto;
                txtDescripcion.Text = descripcion;
                txtPrecio.Text = precio;
                txtExistencias.Text = existencias;

                tbnAgregar.Enabled = false;

                // Generar el ZPL con datos reales
                StringBuilder zpl = new StringBuilder();

                string datosQR = $"{producto}|{descripcion}|{precio}|{existencias}|{serie}";

                zpl.AppendLine("^XA");
                zpl.AppendLine("PW812");
                zpl.AppendLine("LL1218");
                zpl.AppendLine("^LH0,0");
                zpl.AppendLine("^FO290,10");
                zpl.AppendLine("^FB200,1,0,C,0");
                zpl.AppendLine("^BQN,2,10");
                zpl.AppendLine($"^FDMM,A{datosQR}^FS");
                
                zpl.AppendLine("^CFA,30");
                zpl.AppendLine("^FT70,540^FDPRODUCTO:^FS");
                zpl.AppendLine($"^FT70,650^FB300,3,8,L,0^FD{producto}^FS");
                zpl.AppendLine("^FT70,690^FDPRECIO:^FS");
                zpl.AppendLine($"^FT70,800^FB300,3,8,L,0^FD{precio}^FS");
                zpl.AppendLine("^FT70,830^FDDESCRIPCION:^FS");
                zpl.AppendLine($"^FT70,880^FD{descripcion}^FS");
                zpl.AppendLine("^FT495,750^FDEXISTENCIAS:^FS");
                zpl.AppendLine($"^FT495,790^FD{existencias}^FS");
                
                zpl.AppendLine("^FO140,990");
                zpl.AppendLine("^FB600,1,0,C,0");
                zpl.AppendLine("^BY4,3,125");
                zpl.AppendLine("^BC,125,Y,N,N");
                zpl.AppendLine($"^FD{serie}^FS");

                zpl.AppendLine("^FO50,460^GB700,2,2,B,0^FS");
                zpl.AppendLine("^FO50,925^GB700,2,2,B,0^FS");
                zpl.AppendLine("^FO485,495^GFA,3200,3200,20,,:::::::::::::W0KFE,U01NF8,T01PF8,T0RF,S07RFC,R01TF8,R07TFE,Q01VF8,Q07VFE,P01XF8,P07XFE,P0NFC007NF,O03LFEL07LFC,O07KFEN07KFE,O0LFP0LF,N03KF8P01KFC,N07JFER07JFE,N0KF8R01KF,M01JFET07JF8,M03JF8T01JFC,M07IFEV07IFE,M0JFCV03JF,M07IFM07FFEM0IFE,M03FFEL0LFL07FFC,M01FFCK0NFK03FF8,N0FF8J07NFCJ01FF,N07EJ01PF8J07E,N03CJ07PFEJ03C,N018I01RF8I018,S07RFE,S0TF,R03TFC,R07TFE,R0VF,Q01LFJ0LF8,Q07KFL0KFC,Q0KF8L01KF,Q0JFEN07JF,Q07IF8N01IFE,Q03FFEP0IFC,Q01FFCP03FF8,R0FFQ01FF,R07ER07E,R03CR03C,R018J07FFEJ018,W07JFC,V01LF8,V07LFE,V0NF,U03NFC,U07NFE,U0PF,T01PF,U0PF,U07NFE,U03IF81IFC,U01FFC003FF8,V0FEJ07F,V07CJ03E,V038J01C,,::::::X03FFCJ01LF8,I0IFJ07FF8J03FFCJ01MF8,I0IFJ07FF8J07FFEJ01NF,I0IF8I0IF8J07FFEJ01NF8,I0IFC001IF8J0JFJ01NFE,I0IFC001IF8J0JFJ01OF,I0IFE003IF8I01JF8I01OF8,:I0JF007IF8I01JF8I01OFC,I0JF007IF8I03JFCI01OFE,I0JF80JF8I03JFCI01IF801IFE,I0JF80JF8I07JFEI01IFI07FFE,I0JFC1JF8I07JFEI01IFI03IF,I0JFE3JF8I0LFI01IFI03IF,I0JFE3JF8I0LFI01IFI01IF,I0KF7JF8I0LFI01IFI01IF,I0PF8001FFE7FF8001IFI01IF,:I0PF8003FFC7FFC001IFI03IF,I0PF8003FFC3FFC001IFI03IF,I0FFCJFBFF8007FFC3FFE001IFI07FFE,I0FFCJF3FF8007FF81FFE001IFI0IFE,I0FFE7IF3FF8007FF81FFE001OFE,I0FFE7FFE3FF800IF01IF001OFC,I0FFE3FFE3FF800IF00IF001OFC,I0FFE1FFC3FF801IF00IF801OF8,I0FFE1FFC3FF801NF801OF,I0FFE0FF83FF803NFC01NFE,I0FFE0FF03FF803NFC01NFC,I0FFE07F03FF803NFC01NF,I0FFE03E03FF807NFE01MFC,I0FFE03E03FF807NFE01LFC,I0FFE01C03FF80PF01IF8,I0FFE01803FF80PF01IF8,I0FFEJ03FF81PF81IF8,I0FFEJ03FF81IFJ0IF81IF8,I0FFEJ03FF81FFEJ0IF81IF8,I0FFEJ03FF83FFEJ07FFC1IF8,I0FFEJ03FF83FFCJ07FFC1IF8,I0FFEJ03FF87FFCJ03FFE1IF8,:I0FFEJ03FF8IF8J03IF1IF8,I0404J01010IF8J01IF1IF,,::::::::I0FF87FE67F801FF9C0E3FC1FF8FF87FF1FC,I0FFC7FEE7FE01FF9E1E3FE1FF8FFC7FF3FE,I0F3E7FCE7BE01C10F3C39F1FF0FFE7FE39E,I0E0E700E70F018007783071C00E0E070784,I0E0E700E70701C003F03071C00E0E07038,I0E1E7FCE70381FF01E03071FF0E1E0703F,I0FFC7FCE70381FF01E03FF1FF0FFC0701FC,I0FF87FCE70381FF03F03FE1FF0FF807007E,I0FF8700E70701C003F03FC1C00FF807I0F,I0E38700E707018007383801800E78070307,I0E1C700E79F01C00F3C3001C00E3C07078F,I0E1E700E7FE01FF9E1E3001FF8E1E0707FE,I0E0E700E7F801FF9C0E3001FF8E0E0701FC,gU03,,::::::::::::^FS");
                zpl.AppendLine($"^RS8^RFW,A^FD{serie}^FS");
                zpl.AppendLine("^XZ");

                ultimoZPL = zpl.ToString();
            }
        }
       

        private void tbnAgregar_Click(object sender, EventArgs e)
        {
            bool hayErrores = false;

            lbProducto.Text = "";
            lbDescripcion.Text = "";
            lbPrecio.Text = "";
            lbExistencias.Text = "";

            if (string.IsNullOrWhiteSpace(txtProducto.Text) || txtProducto.Text.Any(char.IsDigit))
            {
                lbProducto.Text = "Ingresa solo texto (sin números)";
                hayErrores = true;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || txtDescripcion.Text.Any(char.IsDigit))
            {
                lbDescripcion.Text = "Ingresa solo texto en la descripción";
                hayErrores = true;
            }

            if (!decimal.TryParse(txtPrecio.Text, out _))
            {
                lbPrecio.Text = "Ingresa un número decimal válido";
                hayErrores = true;
            }

            if (!int.TryParse(txtExistencias.Text, out _))
            {
                lbExistencias.Text = "Ingresa un número entero válido";
                hayErrores = true;
            }

            if (hayErrores) return;

            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();

                    SqlCommand cmd = new SqlCommand("InsertarAlimento", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Producto", txtProducto.Text);
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@Existencias", int.Parse(txtExistencias.Text));

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Producto agregado correctamente.");
                        LimpiarCampos();
                        CargarProductos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al ejecutar el procedimiento almacenado: " + ex.Message);
                }
            }
        }


        private void LimpiarCampos()
        {

            txtProducto.Text = "";
            txtDescripcion.Text = "";
            txtPrecio.Text = "";
            txtExistencias.Text = "";

            lbProducto.Text = "";
            lbDescripcion.Text = "";
            lbPrecio.Text = "";
            lbExistencias.Text = "";

            ultimoZPL = "";
            idSeleccionado = -1;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Selecciona un producto para actualizar.");
                return;
            }

            bool hayErrores = false;

            lbProducto.Text = "";
            lbDescripcion.Text = "";
            lbPrecio.Text = "";
            lbExistencias.Text = "";

            if (string.IsNullOrWhiteSpace(txtProducto.Text) || txtProducto.Text.Any(char.IsDigit))
            {
                lbProducto.Text = "Ingresa solo texto (sin números)";
                hayErrores = true;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || txtDescripcion.Text.Any(char.IsDigit))
            {
                lbDescripcion.Text = "Ingresa solo texto en la descripción";
                hayErrores = true;
            }

            if (!decimal.TryParse(txtPrecio.Text, out _))
            {
                lbPrecio.Text = "Ingresa un número decimal válido";
                hayErrores = true;
            }

            if (!int.TryParse(txtExistencias.Text, out _))
            {
                lbExistencias.Text = "Ingresa un número entero válido";
                hayErrores = true;
            }

            if (hayErrores) return;

            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();

                    SqlCommand cmd = new SqlCommand("UPDATE Alimentos SET Producto = @Producto, Descripcion = @Descripcion, Precio = @Precio, Existencias = @Existencias WHERE ID_Producto = @ID", conexion);

                    cmd.Parameters.AddWithValue("@Producto", txtProducto.Text);
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                    cmd.Parameters.AddWithValue("@Existencias", int.Parse(txtExistencias.Text));
                    cmd.Parameters.AddWithValue("@ID", idSeleccionado);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Producto actualizado correctamente.");
                        LimpiarCampos();
                        CargarProductos();
                        idSeleccionado = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar el producto: " + ex.Message);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Selecciona un producto para eliminar.");
                return;
            }

            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    try
                    {
                        conexion.Open();

                        // Cambiado: baja lógica
                        SqlCommand cmd = new SqlCommand("UPDATE Alimentos SET status = 0 WHERE ID_Producto = @ID", conexion);
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = idSeleccionado;

                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Producto dado de baja correctamente.");
                            LimpiarCampos();
                            CargarProductos();
                            idSeleccionado = -1;
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el producto para eliminar.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al dar de baja el producto: " + ex.Message);
                    }
                }
            }
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            Usuarios form7 = new Usuarios();
            form7.Show();
            this.Hide();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            // 🔹 Habilitar botón de agregar
            tbnAgregar.Enabled = true;
        }

       

        private string InsertarComandoCopiasZPL(string zpl, int copias)
        {
            if (copias <= 1) return zpl;

            // Validar que las copias sean válidas
            if (copias > 50) copias = 50;

            // El comando ZPL ^PQn controla las copias internamente
            string comandoCopias = $"^PQ{copias}";

            // Insertar después de ^XA
            return zpl.Replace("^XA", $"^XA{comandoCopias}");
        }

        private bool ValidarImpresoraZPL(string printerName)
        {
            try
            {
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer.Equals(printerName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ultimoZPL))
            {
                MessageBox.Show("Primero selecciona un producto para generar el ZPL.");
                return;
            }

            using (PrintDialog pd = new PrintDialog())
            {
                pd.PrinterSettings = new PrinterSettings();

                if (pd.ShowDialog() == DialogResult.OK)
                {
                    string impresora = pd.PrinterSettings.PrinterName;
                    int copias = pd.PrinterSettings.Copies;

                    if (!ValidarImpresoraZPL(impresora)) return;

                    try
                    {
                        // Preparar ZPL con el comando de copias
                        string zplParaImprimir = InsertarComandoCopiasZPL(ultimoZPL, copias);

                        // 🔥 ENVIAR A IMPRIMIR
                        if (RawPrinterHelper.SendStringToPrinter(impresora, zplParaImprimir))
                        {
                            MessageBox.Show($"¡Impresión exitosa!\nImpresora: {impresora}\nCopias: {copias}",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Error al imprimir. Verifica la conexión.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error de impresión: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public class RawPrinterHelper
        {
            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
            public class DOCINFOA
            {
                [MarshalAs(UnmanagedType.LPStr)]
                public string pDocName;
                [MarshalAs(UnmanagedType.LPStr)]
                public string pOutputFile;
                [MarshalAs(UnmanagedType.LPStr)]
                public string pDataType;
            }

            [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true,
                CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter,
                out IntPtr hPrinter, IntPtr pd);

            [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool ClosePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true,
                CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level,
                [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

            [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool EndDocPrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool StartPagePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool EndPagePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount,
                out Int32 dwWritten);

            public static bool SendStringToPrinter(string szPrinterName, string szString)
            {
                // Usar UTF-8 en lugar de ANSI para mejor compatibilidad
                byte[] bytes = Encoding.UTF8.GetBytes(szString);
                int dwCount = bytes.Length;
                IntPtr pBytes = Marshal.AllocCoTaskMem(dwCount);
                Marshal.Copy(bytes, 0, pBytes, dwCount);

                bool success = SendBytesToPrinter(szPrinterName, pBytes, dwCount);
                Marshal.FreeCoTaskMem(pBytes);
                return success;
            }

            private static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount)
            {
                Int32 dwError = 0, dwWritten = 0;
                IntPtr hPrinter = IntPtr.Zero;
                DOCINFOA di = new DOCINFOA();
                bool bSuccess = false;

                di.pDocName = "Etiqueta RFID TQ";
                di.pDataType = "RAW";

                try
                {
                    if (OpenPrinter(szPrinterName.Normalize(), out hPrinter, IntPtr.Zero))
                    {
                        if (StartDocPrinter(hPrinter, 1, di))
                        {
                            if (StartPagePrinter(hPrinter))
                            {
                                bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out dwWritten);
                                EndPagePrinter(hPrinter);
                            }
                            EndDocPrinter(hPrinter);
                        }
                        ClosePrinter(hPrinter);
                    }
                }
                catch (Exception ex)
                {
                    // Manejar error
                    Debug.WriteLine($"Error de impresión: {ex.Message}");
                }

                if (!bSuccess)
                {
                    dwError = Marshal.GetLastWin32Error();
                    Debug.WriteLine($"Error de impresión código: {dwError}");
                }

                return bSuccess;
            }
        }

        

        
    }
}
