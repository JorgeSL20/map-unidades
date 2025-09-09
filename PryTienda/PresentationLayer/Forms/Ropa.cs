using PryTienda.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Configuration;

namespace PryTienda
{
    public partial class Ropa : Form
    {
        private int idSeleccionado = -1;
        private string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        // Constructor que recibe el nombre del usuario
        public Ropa()
        {
            InitializeComponent();
            this.Load += Form4_Load;
            tblProductos.CellClick += new DataGridViewCellEventHandler(tblProductos_CellClick); // Enlace del evento
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form4_Load(object sender, EventArgs e)
        {

            cbTalla.Items.Add("Seleccione una opción");
            cbColor.Items.Add("Seleccione una opción");
            cbCategoria.Items.Add("Seleccione una opción");
            cbGenero.Items.Add("Seleccione una opción");
            CargarProductos();
            CargarCombos();
            LimpiarCampos();

            cbTalla.SelectedIndex = 0;
            cbColor.SelectedIndex = 0;
            cbCategoria.SelectedIndex = 0;
            cbGenero.SelectedIndex = 0;

            cbTalla.SelectedIndexChanged += (s, ev) =>
            {
                if (cbTalla.SelectedIndex == 0)
                {
                    cbTalla.ForeColor = Color.Gray; // Color placeholder
                }
                else
                {
                    cbTalla.ForeColor = Color.Black; // Texto normal
                }
            };
            cbColor.SelectedIndexChanged += (s, ev) =>
            {
                if (cbColor.SelectedIndex == 0)
                {
                    cbColor.ForeColor = Color.Gray; // Color placeholder
                }
                else
                {
                    cbColor.ForeColor = Color.Black; // Texto normal
                }
            };
            cbCategoria.SelectedIndexChanged += (s, ev) =>
            {
                if (cbCategoria.SelectedIndex == 0)
                {
                    cbCategoria.ForeColor = Color.Gray; // Color placeholder
                }
                else
                {
                    cbCategoria.ForeColor = Color.Black; // Texto normal
                }
            };
            cbGenero.SelectedIndexChanged += (s, ev) =>
            {
                if (cbGenero.SelectedIndex == 0)
                {
                    cbGenero.ForeColor = Color.Gray; // Color placeholder
                }
                else
                {
                    cbGenero.ForeColor = Color.Black; // Texto normal
                }
            };
        }

       
        private void tblProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < tblProductos.Rows.Count)
            {
                DataGridViewRow fila = tblProductos.Rows[e.RowIndex];

                if (fila != null)
                {
                    try
                    {
                        idSeleccionado = Convert.ToInt32(fila.Cells["ID_Producto"].Value);
                        txtProducto.Text = fila.Cells["Producto"].Value?.ToString() ?? "";
                        txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString() ?? "";
                        txtPrecio.Text = fila.Cells["Precio"].Value?.ToString() ?? "";
                        txtExistencias.Text = fila.Cells["Existencias"].Value?.ToString() ?? "";

                        // Cargar IDs a los ComboBox
                        cbTalla.SelectedValue = fila.Cells["ID_Talla"].Value;
                        cbColor.SelectedValue = fila.Cells["ID_Color"].Value;
                        cbCategoria.SelectedValue = fila.Cells["ID_Categoria"].Value;
                        cbGenero.SelectedValue = fila.Cells["ID_Genero"].Value;

                        tbnAgregar.Enabled = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar datos: {ex.Message}");
                    }
                }
            }
        }

        private bool ValidarCampos()
        {
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtProducto.Text) || txtProducto.Text.Any(char.IsDigit))
            {
                lbProducto.Text = "Ingrese un nombre válido (sin números)";
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                lbDescripcion.Text = "Ingrese una descripción";
                valido = false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out _))
            {
                lbPrecio.Text = "Ingrese un precio válido";
                valido = false;
            }

            if (!int.TryParse(txtExistencias.Text, out _))
            {
                lbExistencias.Text = "Ingrese un valor entero";
                valido = false;
            }

            if (cbTalla.SelectedIndex <= 0 || cbColor.SelectedIndex <= 0 ||
            cbCategoria.SelectedIndex <= 0 || cbGenero.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione una opcion");
                valido = false;
            }


            return valido;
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

            cbTalla.SelectedIndex = 0;
            cbColor.SelectedIndex = 0;
            cbCategoria.SelectedIndex = 0;
            cbGenero.SelectedIndex = 0;

            idSeleccionado = -1;
        }

        private void CargarCombo(string query, ComboBox comboBox)
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Insertar placeholder como primera fila
                DataRow row = dt.NewRow();
                row["Nombre"] = "Seleccione una opción";
                row[0] = 0; // ID ficticio (0)
                dt.Rows.InsertAt(row, 0);

                comboBox.DataSource = dt;
                comboBox.DisplayMember = "Nombre";
                comboBox.ValueMember = "ID_" + comboBox.Name.Replace("cb", "");
                comboBox.SelectedIndex = 0; // Mostrar placeholder
                comboBox.ForeColor = Color.Gray;

                // Cambiar color cuando se seleccione algo
                comboBox.SelectedIndexChanged += (s, e) =>
                {
                    comboBox.ForeColor = (comboBox.SelectedIndex == 0) ? Color.Gray : Color.Black;
                };
            }
        }


        private void CargarCombos()
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();

                    CargarCombo("SELECT ID_Talla, Nombre FROM Tallas", cbTalla);
                    CargarCombo("SELECT ID_Color, Nombre FROM Colores", cbColor);
                    CargarCombo("SELECT ID_Categoria, Nombre FROM Categorias", cbCategoria);
                    CargarCombo("SELECT ID_Genero, Nombre FROM Generos", cbGenero);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar combos: " + ex.Message);
                }
            }
        }

        private void CargarProductos()
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_ObtenerRopa", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    tblProductos.DataSource = tabla;
                    tblProductos.AutoGenerateColumns = true;
                  

                    // Ocultar columnas por nombre
                    if (tblProductos.Columns.Contains("ID_talla"))
                        tblProductos.Columns["ID_talla"].Visible = false;

                    if (tblProductos.Columns.Contains("ID_Color"))
                        tblProductos.Columns["ID_Color"].Visible = false;

                    if (tblProductos.Columns.Contains("ID_Categoria"))
                        tblProductos.Columns["ID_Categoria"].Visible = false;

                    if (tblProductos.Columns.Contains("ID_Genero"))
                        tblProductos.Columns["ID_Genero"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar productos: " + ex.Message);
                }
            }
        }

        private void BuscarProductos(string filtro)
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_BuscarRopa", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Filtro", filtro);

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    tblProductos.DataSource = tabla;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar productos: " + ex.Message);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarProductos(txtBuscar.Text.Trim());
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            BuscarProductos(txtBuscar.Text.Trim());
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnAlimentos_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void panel3_Paint(object sender, PaintEventArgs e) { }

        

        private void tbnAgregar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    try
                    {
                        conexion.Open();

                        SqlCommand cmd = new SqlCommand("InsertarRopa", conexion);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Producto", txtProducto.Text);
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);
                        cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                        cmd.Parameters.AddWithValue("@Existencias", int.Parse(txtExistencias.Text));
                        cmd.Parameters.AddWithValue("@ID_Talla", cbTalla.SelectedValue);
                        cmd.Parameters.AddWithValue("@ID_Color", cbColor.SelectedValue);
                        cmd.Parameters.AddWithValue("@ID_Categoria", cbCategoria.SelectedValue);
                        cmd.Parameters.AddWithValue("@ID_Genero", cbGenero.SelectedValue);

                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Prenda agregada correctamente.");
                            LimpiarCampos();
                            CargarProductos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al agregar producto: " + ex.Message);
                    }
                }
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Selecciona un producto para actualizar.");
                return;
            }

            if (ValidarCampos())
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    try
                    {
                        conexion.Open();

                        SqlCommand cmd = new SqlCommand("sp_ActualizarRopa", conexion);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ID", idSeleccionado);
                        cmd.Parameters.AddWithValue("@Producto", txtProducto.Text);
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);
                        cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                        cmd.Parameters.AddWithValue("@Existencias", int.Parse(txtExistencias.Text));
                        cmd.Parameters.AddWithValue("@ID_Talla", cbTalla.SelectedValue);
                        cmd.Parameters.AddWithValue("@ID_Color", cbColor.SelectedValue);
                        cmd.Parameters.AddWithValue("@ID_Categoria", cbCategoria.SelectedValue);
                        cmd.Parameters.AddWithValue("@ID_Genero", cbGenero.SelectedValue);

                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Producto actualizado correctamente.");
                            LimpiarCampos();
                            CargarProductos();
                            idSeleccionado = -1;
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el producto a actualizar.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al actualizar: " + ex.Message);
                    }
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

            if (MessageBox.Show("¿Estás seguro de eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    try
                    {
                        conexion.Open();
                        SqlCommand cmd = new SqlCommand("sp_EliminarRopa", conexion);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Producto", idSeleccionado);

                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Producto eliminado correctamente.");
                            CargarProductos();
                            LimpiarCampos();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el producto a eliminar.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                    }
                }
            }
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            BuscarProductos(txtBuscar.Text.Trim());
        }

       
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            // 🔹 Habilitar botón de agregar
            tbnAgregar.Enabled = true;
        }
    }
}
