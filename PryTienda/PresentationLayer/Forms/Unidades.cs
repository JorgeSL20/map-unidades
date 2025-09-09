using PryTienda.BusinessLogicLayer.Interfaces;
using PryTienda.BusinessLogicLayer.Models;
using PryTienda.BusinessLogicLayer.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Office = Microsoft.Office.Core;


namespace PryTienda
{
    public partial class Unidades : Form
    {
        private DataTable _todosLosDatos;
        private DataTable _datosFiltrados;
        private bool _filtrosAplicados = false;
        private int _paginaActual = 1;
        private int _registrosPorPagina = 10;
        private int _totalPaginas = 0;
        private readonly ICompanyService _companyService;
        private readonly IBrandService _brandService;
        private readonly ITypeActService _typeActService;
        private readonly IModelService _modelService;
        private readonly IUnitsService _unitsService;
        private readonly IEpcAssignService _epcAssignService;
        private Dictionary<string, string> _epcAssignDictionary;

        // Controles para el loader
        private Panel panelLoader;
        private PictureBox picLoader;
        private Label lblLoadingMessage;

        public Unidades()
        {
            InitializeComponent();
            _companyService = new CompanyService();
            _brandService = new BrandService();
            _typeActService = new TypeActService();
            _modelService = new ModelService();
            _unitsService = new UnitsService();
            _epcAssignService = new EpcAssignService();

            // Inicializar el loader primero
            InicializarLoaderGIF();

            ConfigurarPlaceholdersComboBox();
            ConfigurarTabla();
            CargarEpcAssigns();
            CargarDatosDesdeAPI();
            CargarEmpresas();
            CargarMarcas();
            CargarTiposActivo();
            CargarModelos();

            btnPrimera.Click += btnPrimera_Click;
            btnAnterior.Click += btnAnterior_Click;
            btnSiguiente.Click += btnSiguiente_Click;
            btnUltima.Click += btnUltima_Click;

            // Configurar eventos para los TextBoxes
            txtAño.KeyPress += SoloNumeros_KeyPress;
            txtSerie.KeyPress += TextBox_KeyPress;
            txtEconomico.KeyPress += TextBox_KeyPress;
        }

        private void InicializarLoaderGIF()
        {
            // Eliminar el panelLoader completamente y usar solo el containerPanel

            // Panel contenedor principal (reemplaza al panelLoader)
            var containerPanel = new Panel();
            containerPanel.Size = new Size(250, 160);
            containerPanel.BackColor = Color.White; // Fondo semitransparente
            containerPanel.BorderStyle = BorderStyle.FixedSingle;
            containerPanel.Visible = false;
            containerPanel.Name = "containerLoader";

            // Hacer las esquinas redondeadas
            containerPanel.Paint += (sender, e) =>
            {
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    int radius = 15;
                    path.AddArc(0, 0, radius, radius, 180, 90);
                    path.AddArc(containerPanel.Width - radius, 0, radius, radius, 270, 90);
                    path.AddArc(containerPanel.Width - radius, containerPanel.Height - radius, radius, radius, 0, 90);
                    path.AddArc(0, containerPanel.Height - radius, radius, radius, 90, 90);
                    path.CloseFigure();

                    containerPanel.Region = new Region(path);
                }
            };

            // PictureBox para el GIF
            picLoader = new PictureBox();
            picLoader.Size = new Size(80, 80);
            picLoader.SizeMode = PictureBoxSizeMode.Zoom;
            picLoader.BackColor = Color.White;
            picLoader.WaitOnLoad = false;
            picLoader.Location = new Point(
                (containerPanel.Width - picLoader.Width) / 2,
                25
            );

            // Label para el mensaje
            lblLoadingMessage = new Label();
            lblLoadingMessage.Text = "Cargando...";
            lblLoadingMessage.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblLoadingMessage.ForeColor = Color.Black;
            lblLoadingMessage.BackColor = Color.White;
            lblLoadingMessage.AutoSize = true;
            lblLoadingMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblLoadingMessage.Location = new Point(
                (containerPanel.Width - lblLoadingMessage.Width) / 2,
                picLoader.Bottom + 20
            );

            // Agregar controles al container
            containerPanel.Controls.Add(picLoader);
            containerPanel.Controls.Add(lblLoadingMessage);

            // Agregar el container directamente al formulario
            this.Controls.Add(containerPanel);
            containerPanel.BringToFront();

            // Asignar a variables de clase para acceso posterior
            panelLoader = containerPanel; // Reutilizamos la variable panelLoader para el container
        }

        public void MostrarLoader(string mensaje = "Cargando...")
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(MostrarLoader), mensaje);
                return;
            }

            // Centrar el containerPanel en el formulario
            panelLoader.Location = new Point(
                (this.ClientSize.Width - panelLoader.Width) / 2,
                (this.ClientSize.Height - panelLoader.Height) / 2
            );

            lblLoadingMessage.Text = mensaje;

            // Centrar el mensaje
            lblLoadingMessage.Location = new Point(
                (panelLoader.Width - lblLoadingMessage.Width) / 2,
                lblLoadingMessage.Location.Y
            );

            // Cargar GIF desde recursos
            try
            {
                picLoader.Image = Properties.Resources.loader;

                // Forzar la animación del GIF
                if (picLoader.Image != null)
                {
                    ImageAnimator.Animate(picLoader.Image, (s, e) => {
                        picLoader.Invalidate();
                    });
                }
            }
            catch
            {
                // Imagen estática de respaldo
                Bitmap staticImage = new Bitmap(64, 64);
                using (Graphics g = Graphics.FromImage(staticImage))
                {
                    g.Clear(Color.LightBlue);
                    using (Font font = new Font("Arial", 14))
                    using (Brush brush = new SolidBrush(Color.Black))
                    {
                        g.DrawString("...", font, brush, 22, 22);
                    }
                }
                picLoader.Image = staticImage;
            }

            panelLoader.Visible = true;
            this.Enabled = false;
            Application.DoEvents();
        }

        public void OcultarLoader()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OcultarLoader));
                return;
            }

            // Detener la animación del GIF
            if (picLoader.Image != null)
            {
                ImageAnimator.StopAnimate(picLoader.Image, null);
            }

            panelLoader.Visible = false;
            this.Enabled = true;

            // Liberar recursos
            if (picLoader.Image != null)
            {
                picLoader.Image.Dispose();
                picLoader.Image = null;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panelLoader != null && panelLoader.Visible)
            {
                // Centrar el panel cuando se redimensiona el formulario
                panelLoader.Location = new Point(
                    (this.ClientSize.Width - panelLoader.Width) / 2,
                    (this.ClientSize.Height - panelLoader.Height) / 2
                );
            }
        }

        // Y este método para manejar la animación del GIF
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (panelLoader != null && panelLoader.Visible && picLoader.Image != null)
            {
                // Actualizar frame del GIF animado
                ImageAnimator.UpdateFrames(picLoader.Image);
            }
        }

        private async void CargarEpcAssigns()
        {
            MostrarLoader("Cargando asignaciones EPC...");

            try
            {
                var epcAssigns = await _epcAssignService.GetAllEpcAssignsAsync();

                _epcAssignDictionary = new Dictionary<string, string>();

                foreach (var epcAssign in epcAssigns)
                {
                    if (!string.IsNullOrEmpty(epcAssign.Epc) && !string.IsNullOrEmpty(epcAssign.EconomicNumber))
                    {
                        _epcAssignDictionary[epcAssign.Epc] = epcAssign.EconomicNumber;
                    }
                }
            }
            catch (Exception)
            {
                MostrarLoader("Error cargando asignaciones EPC");
                await Task.Delay(2000);
                _epcAssignDictionary = new Dictionary<string, string>();
            }
            finally
            {
                OcultarLoader();
            }
        }

        private async void CargarDatosDesdeAPI()
        {
            MostrarLoader("Cargando unidades...");

            try
            {
                dgvUnidades.Enabled = false;

                var unidades = await _unitsService.GetAllUnitsAsync();

                // Ordenar las unidades por ID de forma ascendente
                var unidadesOrdenadas = unidades.OrderBy(u => u.Id).ToList();

                _todosLosDatos = new DataTable();

                // Crear columnas en el orden específico requerido
                _todosLosDatos.Columns.Add("#", typeof(int)); // ID
                _todosLosDatos.Columns.Add("Empresa", typeof(string));
                _todosLosDatos.Columns.Add("Tipo", typeof(string));
                _todosLosDatos.Columns.Add("División", typeof(string));
                _todosLosDatos.Columns.Add("No. Económico", typeof(string));
                _todosLosDatos.Columns.Add("RFID", typeof(string));
                _todosLosDatos.Columns.Add("Marca", typeof(string));
                _todosLosDatos.Columns.Add("Modelo", typeof(string));
                _todosLosDatos.Columns.Add("Año", typeof(int));
                _todosLosDatos.Columns.Add("No. Serie", typeof(string));

                foreach (var unidad in unidadesOrdenadas)
                {
                    // Convertir RFID hexadecimal to ASCII
                    string rfidConvertido = ConvertirHexAscii(unidad.Rfid);

                    _todosLosDatos.Rows.Add(
                        unidad.Id,                    // #
                        unidad.Company,              // Empresa
                        unidad.Type,                 // Tipo
                        unidad.Division,             // División
                        unidad.EconomicNumber,       // No. Económico
                        rfidConvertido,              // RFID convertido a ASCII
                        unidad.Brand,                // Marca
                        unidad.Model,                // Modelo
                        unidad.Year,                 // Año
                        unidad.SerialNumber          // No. Serie
                    );
                }

                // Resetear filtros
                _filtrosAplicados = false;
                _datosFiltrados = null;

                _totalPaginas = (int)Math.Ceiling((double)_todosLosDatos.Rows.Count / _registrosPorPagina);
                MostrarPagina(_paginaActual);
            }
            catch (Exception)
            {
                MostrarLoader("Error cargando datos");
                await Task.Delay(2000);
                CargarDatosEjemplo();
            }
            finally
            {
                dgvUnidades.Enabled = true;
                OcultarLoader();
            }
        }

        private void CargarDatosEjemplo()
        {
            _todosLosDatos = new DataTable();

            // Crear columnas en el orden específico requerido
            _todosLosDatos.Columns.Add("#", typeof(int));
            _todosLosDatos.Columns.Add("Empresa", typeof(string));
            _todosLosDatos.Columns.Add("Tipo", typeof(string));
            _todosLosDatos.Columns.Add("División", typeof(string));
            _todosLosDatos.Columns.Add("No. Económico", typeof(string));
            _todosLosDatos.Columns.Add("RFID", typeof(string));
            _todosLosDatos.Columns.Add("Marca", typeof(string));
            _todosLosDatos.Columns.Add("Modelo", typeof(string));
            _todosLosDatos.Columns.Add("Año", typeof(int));
            _todosLosDatos.Columns.Add("No. Serie", typeof(string));

            for (int i = 1; i <= 30; i++)
            {
                string rfidHex = i % 3 == 0 ? $"43532D32303035000000000{i}" : "";
                string rfidConvertido = ConvertirHexAscii(rfidHex);

                _todosLosDatos.Rows.Add(
                    i,                              // #
                    "MAP",                          // Empresa
                    "Caja seca",                    // Tipo
                    "Prueba " + (i % 6 + 1),        // División
                    $"CS-{2000 + i}",               // No. Económico
                    rfidConvertido,                 // RFID convertido a ASCII
                    "STOUGHTON",                    // Marca
                    $"2024 {i}W",                   // Modelo
                    2025,                           // Año
                    $"1GR2P0622XPJ45548{i}"         // No. Serie
                );
            }

            // Resetear filtros
            _filtrosAplicados = false;
            _datosFiltrados = null;

            _totalPaginas = (int)Math.Ceiling((double)_todosLosDatos.Rows.Count / _registrosPorPagina);
            MostrarPagina(_paginaActual);
        }

        // Método para convertir hexadecimal a ASCII
        private string ConvertirHexAscii(string hexString)
        {
            if (string.IsNullOrEmpty(hexString))
                return string.Empty;

            try
            {
                // Remover espacios y caracteres no hexadecimales si existen
                hexString = hexString.Replace(" ", "").Replace("-", "").Replace(":", "");

                // Si la longitud no es par, no es un hexadecimal válido
                if (hexString.Length % 2 != 0)
                    return hexString; // Devolver original si no es válido

                StringBuilder sb = new StringBuilder();

                // Convertir cada par de caracteres hexadecimales a ASCII
                for (int i = 0; i < hexString.Length; i += 2)
                {
                    string hexPair = hexString.Substring(i, 2);

                    // Saltar pares de ceros (00) ya que suelen ser padding
                    if (hexPair == "00")
                        continue;

                    try
                    {
                        byte byteValue = Convert.ToByte(hexPair, 16);

                        // Solo convertir a caracter si es un carácter imprimible ASCII
                        if (byteValue >= 32 && byteValue <= 126)
                        {
                            sb.Append((char)byteValue);
                        }
                        else
                        {
                            // Si no es imprimible, mostrar el valor hexadecimal
                            sb.Append($"\\x{hexPair}");
                        }
                    }
                    catch
                    {
                        // Si falla la conversión, mantener el par hexadecimal
                        sb.Append(hexPair);
                    }
                }

                string result = sb.ToString();
                return string.IsNullOrEmpty(result) ? hexString : result;
            }
            catch
            {
                return hexString; // Devolver original si hay error
            }
        }

        private void MostrarPagina(int numeroPagina)
        {
            DataTable datosAMostrar = _filtrosAplicados ? _datosFiltrados : _todosLosDatos;

            if (datosAMostrar == null) return;

            int inicio = (numeroPagina - 1) * _registrosPorPagina;
            int fin = Math.Min(inicio + _registrosPorPagina, datosAMostrar.Rows.Count);

            DataTable paginaActual = datosAMostrar.Clone();

            for (int i = inicio; i < fin; i++)
            {
                paginaActual.ImportRow(datosAMostrar.Rows[i]);
            }

            dgvUnidades.DataSource = paginaActual;

            // Asegurar que las columnas se muestren en el orden correcto
            foreach (DataGridViewColumn column in dgvUnidades.Columns)
            {
                column.Visible = true;
            }

            ActualizarInfoPaginacion();
        }

        private void ActualizarInfoPaginacion()
        {
            DataTable datosActuales = _filtrosAplicados ? _datosFiltrados : _todosLosDatos;

            if (datosActuales == null)
            {
                lblPaginacion.Text = "0 - 0";
                return;
            }

            int totalPaginas = (int)Math.Ceiling((double)datosActuales.Rows.Count / _registrosPorPagina);
            lblPaginacion.Text = $"{_paginaActual} - {totalPaginas}";

            btnPrimera.Enabled = (_paginaActual > 1);
            btnAnterior.Enabled = (_paginaActual > 1);
            btnSiguiente.Enabled = (_paginaActual < totalPaginas);
            btnUltima.Enabled = (_paginaActual < totalPaginas);
        }

        private async void CargarEmpresas()
        {
            MostrarLoader("Cargando empresas...");

            try
            {
                cbEmpresa.Enabled = false;
                cbEmpresa.Items.Clear();
                cbEmpresa.Items.Add("Seleccione una empresa");
                cbEmpresa.SelectedIndex = 0;

                var empresas = await _companyService.GetAllCompaniesAsync();

                foreach (var empresa in empresas)
                {
                    cbEmpresa.Items.Add(empresa);
                }

                cbEmpresa.DisplayMember = "Name";
                cbEmpresa.ValueMember = "Id";
            }
            catch (Exception)
            {
                MostrarLoader("Error cargando empresas");
                await Task.Delay(1500);
            }
            finally
            {
                cbEmpresa.Enabled = true;
                OcultarLoader();
            }
        }

        private async void CargarMarcas()
        {
            MostrarLoader("Cargando marcas...");

            try
            {
                cbMarca.Enabled = false;
                cbMarca.Items.Clear();
                cbMarca.Items.Add("Seleccione una marca");
                cbMarca.SelectedIndex = 0;

                var marcas = await _brandService.GetAllBrandsAsync();

                foreach (var marca in marcas)
                {
                    cbMarca.Items.Add(marca);
                }

                cbMarca.DisplayMember = "Name";
                cbMarca.ValueMember = "Id";
            }
            catch (Exception)
            {
                MostrarLoader("Error cargando marcas");
                await Task.Delay(1500);
            }
            finally
            {
                cbMarca.Enabled = true;
                OcultarLoader();
            }
        }

        private async void CargarTiposActivo()
        {
            MostrarLoader("Cargando tipos de activo...");

            try
            {
                cbTipo.Enabled = false;
                cbTipo.Items.Clear();
                cbTipo.Items.Add("Seleccione un tipo");
                cbTipo.SelectedIndex = 0;

                var tiposActivo = await _typeActService.GetAllTypeActsAsync();

                foreach (var tipo in tiposActivo)
                {
                    cbTipo.Items.Add(tipo);
                }

                cbTipo.DisplayMember = "Name";
                cbTipo.ValueMember = "Id";
            }
            catch (Exception)
            {
                MostrarLoader("Error cargando tipos");
                await Task.Delay(1500);
            }
            finally
            {
                cbTipo.Enabled = true;
                OcultarLoader();
            }
        }

        private async void CargarModelos()
        {
            MostrarLoader("Cargando modelos...");

            try
            {
                cbModelo.Enabled = false;
                cbModelo.Items.Clear();
                cbModelo.Items.Add("Seleccione un modelo");
                cbModelo.SelectedIndex = 0;

                var modelos = await _modelService.GetAllModelsAsync();

                foreach (var modelo in modelos)
                {
                    cbModelo.Items.Add(modelo);
                }

                cbModelo.DisplayMember = "Name";
                cbModelo.ValueMember = "Id";
            }
            catch (Exception)
            {
                MostrarLoader("Error cargando modelos");
                await Task.Delay(1500);
            }
            finally
            {
                cbModelo.Enabled = true;
                OcultarLoader();
            }
        }

        private void ConfigurarPlaceholdersComboBox()
        {
            // Configurar ComboBoxes
            cbEmpresa.Items.Add("Seleccione una empresa");
            cbTipo.Items.Add("Seleccione un tipo");
            cbMarca.Items.Add("Seleccione una marca");
            cbModelo.Items.Add("Seleccione un modelo");
            cbRFID.Items.Add("Seleccione RFID");

            // Valores estáticos para RFID
            cbRFID.Items.Add("SIN RFID");
            cbRFID.Items.Add("CON RFID");

            // Establecer selección inicial
            cbEmpresa.SelectedIndex = 0;
            cbTipo.SelectedIndex = 0;
            cbMarca.SelectedIndex = 0;
            cbModelo.SelectedIndex = 0;
            cbRFID.SelectedIndex = 0;

            // Configurar colores
            cbEmpresa.ForeColor = Color.Gray;
            cbTipo.ForeColor = Color.Gray;
            cbMarca.ForeColor = Color.Gray;
            cbModelo.ForeColor = Color.Gray;
            cbRFID.ForeColor = Color.Gray;

            // Eventos para cambiar color
            cbEmpresa.SelectedIndexChanged += (s, ev) =>
            {
                cbEmpresa.ForeColor = cbEmpresa.SelectedIndex == 0 ? Color.Gray : Color.Black;
            };

            cbTipo.SelectedIndexChanged += (s, ev) =>
            {
                cbTipo.ForeColor = cbTipo.SelectedIndex == 0 ? Color.Gray : Color.Black;
            };

            cbMarca.SelectedIndexChanged += (s, ev) =>
            {
                cbMarca.ForeColor = cbMarca.SelectedIndex == 0 ? Color.Gray : Color.Black;
            };

            cbModelo.SelectedIndexChanged += (s, ev) =>
            {
                cbModelo.ForeColor = cbModelo.SelectedIndex == 0 ? Color.Gray : Color.Black;
            };

            cbRFID.SelectedIndexChanged += (s, ev) =>
            {
                cbRFID.ForeColor = cbRFID.SelectedIndex == 0 ? Color.Gray : Color.Black;
            };
        }

        private void ConfigurarTabla()
        {
            dgvUnidades.GridStyles.Style = Krypton.Toolkit.DataGridViewStyle.List;
            dgvUnidades.EnableHeadersVisualStyles = false;
            dgvUnidades.RowHeadersVisible = false;
            dgvUnidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUnidades.MultiSelect = false;

            dgvUnidades.StateCommon.HeaderColumn.Back.Color1 = Color.FromArgb(0, 76, 142);
            dgvUnidades.StateCommon.HeaderColumn.Back.Color2 = Color.FromArgb(0, 76, 142);
            dgvUnidades.StateCommon.HeaderColumn.Content.Color1 = Color.White;
            dgvUnidades.StateCommon.HeaderColumn.Content.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvUnidades.StateCommon.DataCell.Back.Color1 = Color.FromArgb(243, 243, 243);
            dgvUnidades.StateCommon.DataCell.Content.Color1 = Color.Black;
            dgvUnidades.StateCommon.DataCell.Content.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            dgvUnidades.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255);
            dgvUnidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUnidades.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        // Métodos para obtener valores de los controles
        private Company GetEmpresaSeleccionada()
        {
            if (cbEmpresa.SelectedIndex > 0 && cbEmpresa.SelectedItem is Company empresa)
            {
                return empresa;
            }
            return null;
        }

        private Brand GetMarcaSeleccionada()
        {
            if (cbMarca.SelectedIndex > 0 && cbMarca.SelectedItem is Brand marca)
            {
                return marca;
            }
            return null;
        }

        private TypeAct GetTipoActivoSeleccionado()
        {
            if (cbTipo.SelectedIndex > 0 && cbTipo.SelectedItem is TypeAct tipoActivo)
            {
                return tipoActivo;
            }
            return null;
        }

        private Model GetModeloSeleccionado()
        {
            if (cbModelo.SelectedIndex > 0 && cbModelo.SelectedItem is Model modelo)
            {
                return modelo;
            }
            return null;
        }

        private int? GetAnioIngresado()
        {
            if (!string.IsNullOrEmpty(txtAño.Text) && int.TryParse(txtAño.Text, out int anio))
            {
                return anio;
            }
            return null;
        }

        private string GetNumeroSerieIngresado()
        {
            return !string.IsNullOrEmpty(txtSerie.Text) ? txtSerie.Text.Trim() : null;
        }

        private string GetNumeroEconomicoIngresado()
        {
            return !string.IsNullOrEmpty(txtEconomico.Text) ? txtEconomico.Text.Trim() : null;
        }

        private string GetFiltroRfidSeleccionado()
        {
            if (cbRFID.SelectedIndex > 0)
            {
                return cbRFID.SelectedItem.ToString();
            }
            return null;
        }

        // Eventos de validación
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Validación básica para otros TextBox
        }

        // Eventos de paginación
        private void btnPrimera_Click(object sender, EventArgs e)
        {
            _paginaActual = 1;
            MostrarPagina(_paginaActual);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (_paginaActual > 1)
            {
                _paginaActual--;
                MostrarPagina(_paginaActual);
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            DataTable datosActuales = _filtrosAplicados ? _datosFiltrados : _todosLosDatos;
            if (datosActuales == null) return;

            int totalPaginas = (int)Math.Ceiling((double)datosActuales.Rows.Count / _registrosPorPagina);

            if (_paginaActual < totalPaginas)
            {
                _paginaActual++;
                MostrarPagina(_paginaActual);
            }
        }

        private void btnUltima_Click(object sender, EventArgs e)
        {
            DataTable datosActuales = _filtrosAplicados ? _datosFiltrados : _todosLosDatos;
            if (datosActuales == null) return;

            int totalPaginas = (int)Math.Ceiling((double)datosActuales.Rows.Count / _registrosPorPagina);
            _paginaActual = totalPaginas;
            MostrarPagina(_paginaActual);
        }

        private void dgvUnidades_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Manejar clics en celdas si es necesario
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            // Limpiar ComboBoxes
            cbEmpresa.SelectedIndex = 0;
            cbMarca.SelectedIndex = 0;
            cbTipo.SelectedIndex = 0;
            cbModelo.SelectedIndex = 0;
            cbRFID.SelectedIndex = 0;

            // Limpiar TextBoxes
            txtAño.Clear();
            txtSerie.Clear();
            txtEconomico.Clear();
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            MostrarLoader("Buscando unidades...");

            try
            {
                // Verificar si hay datos para filtrar
                if (_todosLosDatos == null || _todosLosDatos.Rows.Count == 0)
                {
                    MostrarLoader("No hay datos disponibles");
                    await Task.Delay(1500);
                    return;
                }

                // Crear una vista de los datos para filtrar
                DataView vistaDatos = new DataView(_todosLosDatos);
                string filtro = ConstruirFiltroActual();

                // Aplicar el filtro
                vistaDatos.RowFilter = filtro;
                _datosFiltrados = vistaDatos.ToTable();
                _filtrosAplicados = true;

                // Actualizar la paginación
                _paginaActual = 1;
                MostrarPagina(_paginaActual);

                // Mostrar mensaje con la cantidad de resultados
                MostrarLoader($"Se encontraron {_datosFiltrados.Rows.Count} unidades");
                await Task.Delay(1500);
            }
            catch (Exception ex)
            {
                MostrarLoader($"Error: {ex.Message}");
                await Task.Delay(2000);
            }
            finally
            {
                OcultarLoader();
            }
        }

        // Método para reconstruir el filtro actual
        private string ConstruirFiltroActual()
        {
            string filtro = "";

            // 1. Filtrar por Empresa
            var empresa = GetEmpresaSeleccionada();
            if (empresa != null)
            {
                AgregarFiltro(ref filtro, $"[Empresa] = '{empresa.Name.Replace("'", "''")}'");
            }

            // 2. Filtrar por Marca
            var marca = GetMarcaSeleccionada();
            if (marca != null)
            {
                AgregarFiltro(ref filtro, $"[Marca] = '{marca.Name.Replace("'", "''")}'");
            }

            // 3. Filtrar por Tipo de Activo
            var tipo = GetTipoActivoSeleccionado();
            if (tipo != null)
            {
                AgregarFiltro(ref filtro, $"[Tipo] = '{tipo.Name.Replace("'", "''")}'");
            }

            // 4. Filtrar por Modelo
            var modelo = GetModeloSeleccionado();
            if (modelo != null)
            {
                AgregarFiltro(ref filtro, $"[Modelo] = '{modelo.Name.Replace("'", "''")}'");
            }

            // 5. Filtrar por Año
            var año = GetAnioIngresado();
            if (año.HasValue)
            {
                AgregarFiltro(ref filtro, $"[Año] = {año.Value}");
            }

            // 6. Filtrar por Número de Serie
            var numeroSerie = GetNumeroSerieIngresado();
            if (!string.IsNullOrEmpty(numeroSerie))
            {
                AgregarFiltro(ref filtro, $"[No. Serie] LIKE '%{numeroSerie.Replace("'", "''")}%'");
            }

            // 7. Filtrar por Número Económico
            var numeroEconomico = GetNumeroEconomicoIngresado();
            if (!string.IsNullOrEmpty(numeroEconomico))
            {
                AgregarFiltro(ref filtro, $"[No. Económico] LIKE '%{numeroEconomico.Replace("'", "''")}%'");
            }

            // 8. Filtrar por RFID - CORREGIDO
            var filtroRfid = GetFiltroRfidSeleccionado();
            if (!string.IsNullOrEmpty(filtroRfid))
            {
                if (filtroRfid == "CON RFID")
                {
                    // Filtrar por RFID convertido (no vacío y no nulo)
                    AgregarFiltro(ref filtro, "LEN(TRIM([RFID])) > 0 AND [RFID] IS NOT NULL");
                }
                else if (filtroRfid == "SIN RFID")
                {
                    // Filtrar por RFID vacío o nulo
                    AgregarFiltro(ref filtro, "LEN(TRIM([RFID])) = 0 OR [RFID] IS NULL");
                }
            }

            return filtro;
        }

        // Método auxiliar para construir el filtro
        private void AgregarFiltro(ref string filtroActual, string nuevoFiltro)
        {
            if (string.IsNullOrEmpty(filtroActual))
            {
                filtroActual = nuevoFiltro;
            }
            else
            {
                filtroActual += $" AND {nuevoFiltro}";
            }
        }

        private async void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarLoader("Cargando todos los datos...");

            // Limpiar ComboBoxes
            cbEmpresa.SelectedIndex = 0;
            cbMarca.SelectedIndex = 0;
            cbTipo.SelectedIndex = 0;
            cbModelo.SelectedIndex = 0;
            cbRFID.SelectedIndex = 0;

            // Limpiar TextBoxes
            txtAño.Clear();
            txtSerie.Clear();
            txtEconomico.Clear();

            // Resetear filtros
            _filtrosAplicados = false;
            _datosFiltrados = null;

            // Recargar datos
            await Task.Delay(500); // Pequeña pausa para que se vea el loader
            CargarDatosDesdeAPI();
        }
        
        private void ExportarAExcel(DataTable datos, string filePath)
        {
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;

            try
            {
                // Crear aplicación Excel usando el alias
                excelApp = new Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                // Crear nuevo workbook
                workbook = excelApp.Workbooks.Add(Type.Missing);
                worksheet = (Excel.Worksheet)workbook.ActiveSheet;

                // Agregar headers
                for (int i = 0; i < datos.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = datos.Columns[i].ColumnName;

                    // Formatear headers
                    Excel.Range headerCell = (Excel.Range)worksheet.Cells[1, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                }

                // Agregar datos
                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    for (int j = 0; j < datos.Columns.Count; j++)
                    {
                        object value = datos.Rows[i][j];
                        if (value != DBNull.Value && value != null)
                        {
                            // Manejar tipos de datos específicos
                            if (datos.Columns[j].DataType == typeof(int) ||
                                datos.Columns[j].DataType == typeof(decimal))
                            {
                                worksheet.Cells[i + 2, j + 1].NumberFormat = "0";
                            }
                            worksheet.Cells[i + 2, j + 1] = value.ToString();
                        }
                    }

                    // Mostrar progreso cada 100 filas
                    if ((i + 1) % 100 == 0)
                    {
                        Application.DoEvents();
                    }
                }

                // Autoajustar columnas
                Excel.Range usedRange = worksheet.UsedRange;
                usedRange.Columns.AutoFit();

                // Formatear toda la tabla
                Excel.Range dataRange = worksheet.Range[worksheet.Cells[1, 1],
                                                     worksheet.Cells[datos.Rows.Count + 1, datos.Columns.Count]];

                // Aplicar bordes
                dataRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                dataRange.Borders.Weight = Excel.XlBorderWeight.xlThin;

                // Guardar archivo
                workbook.SaveAs(filePath, Excel.XlFileFormat.xlOpenXMLWorkbook);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al exportar a Excel: {ex.Message}", ex);
            }
            finally
            {
                // Liberar recursos de manera segura
                try
                {
                    if (workbook != null)
                    {
                        workbook.Close(false);
                        Marshal.ReleaseComObject(workbook);
                    }

                    if (excelApp != null)
                    {
                        excelApp.Quit();
                        Marshal.ReleaseComObject(excelApp);
                    }
                }
                finally
                {
                    // Liberar objetos COM
                    if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                    if (workbook != null) Marshal.ReleaseComObject(workbook);
                    if (excelApp != null) Marshal.ReleaseComObject(excelApp);

                    // Forzar garbage collection
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
        }

        private void ExportarAExcelSinPlantilla(DataTable datos,
    string filePath,
    string empresa,
    string tipoUnidad,
    string marca,
    string modelo,
    string anio,
    string noSerie,
    string noEconomico)
        {
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;

            try
            {
                excelApp = new Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                workbook = excelApp.Workbooks.Add(Type.Missing);
                worksheet = (Excel.Worksheet)workbook.ActiveSheet;

                // -------------------
                // 1. Logo
                // -------------------
                // Guardar recurso a archivo temporal
                string tempPath = Path.Combine(Path.GetTempPath(), "Logotipo.png");
                Properties.Resources.Logotipo.Save(tempPath, System.Drawing.Imaging.ImageFormat.Png);

                

                // Insertar en Excel desde el archivo temporal
                Excel.Shape shape = worksheet.Shapes.AddPicture(
                    tempPath,
                    Office.MsoTriState.msoFalse,
                    Office.MsoTriState.msoCTrue,
                    10, 10, 100, 100);

              






                // -------------------
                // 2. Título principal
                // -------------------
                worksheet.Cells[2, 6] = "UNIDADES EXISTENTES EN SISTEMA RFID";
                Excel.Range titleRange = worksheet.Range["D2", "J2"];
                titleRange.Merge();
                titleRange.Font.Size = 14;
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                

                // -------------------
                // 3. Encabezados de información
                // -------------------
                worksheet.Cells[5, 5] = "FECHA: " + DateTime.Now.ToString("dd/MM/yyyy");
                // Asignar a las celdas
                worksheet.Cells[9, 2] = "EMPRESA: ";
                worksheet.Cells[10, 2] = (string.IsNullOrEmpty(empresa) ? "" : empresa);

                worksheet.Cells[9, 4] = "TIPO DE UNIDAD: "  ;
                worksheet.Cells[10, 4] = (string.IsNullOrEmpty(tipoUnidad) ? "" : tipoUnidad);

                worksheet.Cells[9, 6] = "MARCA: " ;
                worksheet.Cells[10, 6] = (string.IsNullOrEmpty(marca) ? "" : marca);

                worksheet.Cells[9, 8] = "MODELO: ";
                worksheet.Cells[10, 8] = (string.IsNullOrEmpty(modelo) ? "" : modelo);

                worksheet.Cells[12, 2] = "AÑO: " ;
                worksheet.Cells[13, 2] = (string.IsNullOrEmpty(anio) ? "" : anio);

                worksheet.Cells[12, 4] = "NO. SERIE: ";
                worksheet.Cells[13, 4] = (string.IsNullOrEmpty(noSerie) ? "" : noSerie);

                worksheet.Cells[12, 6] = "NO. ECONOMICO: ";
                worksheet.Cells[13, 6] = (string.IsNullOrEmpty(noEconomico) ? "" : noEconomico);

                // -------------------
                // Ajustar anchos de columnas
                // -------------------
                worksheet.Columns[1].AutoFit();
                worksheet.Columns[2].AutoFit();
                worksheet.Columns[3].AutoFit();
                worksheet.Columns[4].AutoFit();
                worksheet.Columns[5].AutoFit();
                worksheet.Columns[6].AutoFit();
                worksheet.Columns[7].AutoFit();
                worksheet.Columns[8].AutoFit();


                // -------------------
                // 4. Encabezados de tabla
                // -------------------
                int startRow = 15;
                for (int i = 0; i < datos.Columns.Count; i++)
                {
                    worksheet.Cells[startRow, i + 1] = datos.Columns[i].ColumnName;
                    Excel.Range headerCell = (Excel.Range)worksheet.Cells[startRow, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White); // letra blanca
                    headerCell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 76, 142));
                }

                // -------------------
                // 5. Datos
                // -------------------
                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    for (int j = 0; j < datos.Columns.Count; j++)
                    {
                        worksheet.Cells[startRow + 1 + i, j + 1] = datos.Rows[i][j]?.ToString() ?? "";
                    }
                }

                // Autoajustar columnas y aplicar bordes
                Excel.Range usedRange = worksheet.Range[worksheet.Cells[startRow, 1],
                                                        worksheet.Cells[startRow + datos.Rows.Count, datos.Columns.Count]];
                usedRange.Columns.AutoFit();
                usedRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                workbook.SaveAs(filePath, Excel.XlFileFormat.xlOpenXMLWorkbook);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al exportar a Excel: {ex.Message}", ex);
            }
            finally
            {
                try { workbook?.Close(false); } catch { }
                try { excelApp?.Quit(); } catch { }
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null) Marshal.ReleaseComObject(workbook);
                if (excelApp != null) Marshal.ReleaseComObject(excelApp);
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }





        private DataTable ObtenerDatosActuales()
        {
            // Si hay filtros aplicados, devolver los datos filtrados
            if (_filtrosAplicados && _datosFiltrados != null)
            {
                return _datosFiltrados;
            }

            // Si no hay filtros, devolver todos los datos
            return _todosLosDatos;
        }

        private async void btnDescargar_Click(object sender, EventArgs e)
        {
            MostrarLoader("Preparando exportación...");

            try
            {
                DataTable datosAExportar = ObtenerDatosActuales();

                if (datosAExportar == null || datosAExportar.Rows.Count == 0)
                {
                    MostrarLoader("No hay datos para exportar");
                    await Task.Delay(1500);
                    return;
                }

                // Diálogo para seleccionar formato
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivo Excel|*.xlsx|Archivo CSV|*.csv";
                    saveFileDialog.Title = "Guardar archivo";
                    saveFileDialog.FileName = $"Unidades_{DateTime.Now:yyyyMMdd_HHmmss}";
                    saveFileDialog.OverwritePrompt = true;

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        MostrarLoader("Exportando datos...");
                        btnDescargar.Enabled = false;

                        string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();

                        // Capturar los filtros antes de Task.Run
                        string empresa = GetEmpresaSeleccionada()?.Name ?? "";
                        string tipoUnidad = GetTipoActivoSeleccionado()?.Name ?? "";
                        string marca = GetMarcaSeleccionada()?.Name ?? "";
                        string modelo = GetModeloSeleccionado()?.Name ?? "";
                        string anio = GetAnioIngresado()?.ToString() ?? "";
                        string noSerie = GetNumeroSerieIngresado() ?? "";
                        string noEconomico = GetNumeroEconomicoIngresado() ?? "";

                        // Ejecutar la exportación en un hilo de fondo
                        await Task.Run(() =>
                        {
                            if (extension == ".xlsx")
                            {
                                ExportarAExcelSinPlantilla(datosAExportar, saveFileDialog.FileName,
                                    empresa, tipoUnidad, marca, modelo, anio, noSerie, noEconomico);
                            }
                            else if (extension == ".csv")
                            {
                                ExportarAExcel(datosAExportar, saveFileDialog.FileName);
                            }
                        });


                        MostrarLoader("Exportación completada");
                        await Task.Delay(1000);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarLoader($"Error: {ex.Message}");
                await Task.Delay(2000);
            }
            finally
            {
                btnDescargar.Enabled = true;
                OcultarLoader();
            }
        }

        private async void btnImportar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos Excel|*.xlsx;*.xls";
                openFileDialog.Title = "Seleccionar archivo de Excel";

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                string filePath = openFileDialog.FileName;
                MostrarLoader("Importando unidades desde Excel...");

                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                Excel._Worksheet worksheet = null;
                Excel.Range range = null;

                try
                {
                    var unidadesBatch = new List<UnitBatch>();

                    excelApp = new Excel.Application
                    {
                        Visible = false,
                        DisplayAlerts = false
                    };
                    workbook = excelApp.Workbooks.Open(filePath);
                    worksheet = workbook.Sheets[1];
                    range = worksheet.UsedRange;

                    // Leer todo el rango en un array para mayor rendimiento
                    object[,] values = range.Value2;

                    for (int row = 2; row <= values.GetLength(0); row++) // fila 1 son encabezados
                    {
                        try
                        {
                            int year = 0;
                            if (int.TryParse(Convert.ToString(values[row, 8]), out var parsedYear))
                                year = parsedYear;

                            var unit = new UnitBatch
                            {
                                Company = Convert.ToString(values[row, 1]),       // Columna A - EMPRESA
                                Base = Convert.ToString(values[row, 2]),          // Columna B - BASE
                                Type = Convert.ToString(values[row, 3]),          // Columna C - TIPO
                                Divission = Convert.ToString(values[row, 4]),     // Columna D - DIVISION
                                EconomicNumber = Convert.ToString(values[row, 5]),// Columna E - No. ECONOMICO
                                Brand = Convert.ToString(values[row, 6]),         // Columna F - MARCA
                                Model = Convert.ToString(values[row, 7]),         // Columna G - MODELO
                                Year = year,                                      // Columna H - AÑO (validado)
                                SerialNumber = Convert.ToString(values[row, 9]),  // Columna I - No. SERIE
                                Status = "ACTIVO"                                 // fijo
                            };

                            unidadesBatch.Add(unit);
                        }
                        catch
                        {
                            continue; // ignorar fila con error y seguir
                        }
                    }

                    // Cerrar y liberar Excel
                    workbook.Close(false);
                    excelApp.Quit();
                    Marshal.ReleaseComObject(range);
                    Marshal.ReleaseComObject(worksheet);
                    Marshal.ReleaseComObject(workbook);
                    Marshal.ReleaseComObject(excelApp);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    // ---- Enviar en lotes de 200 ----
                    int batchSize = 200;
                    int totalInsertados = 0;
                    int totalNoInsertados = 0;

                    for (int i = 0; i < unidadesBatch.Count; i += batchSize)
                    {
                        var batch = unidadesBatch.Skip(i).Take(batchSize).ToList();
                        try
                        {
                            var response = await _unitsService.InsertUnitsBatchAsync(batch);
                            totalInsertados += response.Inserted;
                            totalNoInsertados += response.NoInserted;
                        }
                        catch (Exception ex)
                        {
                            // si una tanda falla, seguimos con las demás
                            MessageBox.Show(
                                $"⚠️ Error en lote {i / batchSize + 1}: {ex.Message}",
                                "Error parcial",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }

                    OcultarLoader();

                    MessageBox.Show(
                        $"✅ Importación finalizada.\n" +
                        $"Insertados: {totalInsertados}\n" +
                        $"No insertados: {totalNoInsertados}\n" +
                        $"Total procesados: {unidadesBatch.Count}",
                        "Resultado de Importación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Recargar datos después de importar
                    CargarDatosDesdeAPI();
                }
                catch (Exception ex)
                {
                    try
                    {
                        workbook?.Close(false);
                        excelApp?.Quit();
                    }
                    catch { }

                    OcultarLoader();
                    MessageBox.Show($"❌ Error al importar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (range != null) Marshal.ReleaseComObject(range);
                    if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                    if (workbook != null) Marshal.ReleaseComObject(workbook);
                    if (excelApp != null) Marshal.ReleaseComObject(excelApp);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
        }


    }
}
