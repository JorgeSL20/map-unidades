using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using Microsoft.VisualBasic;
using System.Text.RegularExpressions;

namespace PryTienda
{
    public partial class Usuarios : Form
    {
        private string cadena = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
        private int idSeleccionado = -1;

        public Usuarios()
        {
            InitializeComponent();
            this.Load += Form7_Load;
            tblUsuarios.CellClick += tblUsuarios_CellClick;
            this.WindowState = FormWindowState.Maximized;
            
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            cbRol.Items.Clear();

            cbRol.Items.Add("Seleccione una opción");
            cbRol.Items.Add("Cliente");
            cbRol.Items.Add("Administrador");

            cbRol.SelectedIndex = 0;

            CargarUsuarios();

            cbRol.SelectedIndexChanged += (s, ev) =>
            {
                if (cbRol.SelectedIndex == 0)
                {
                    cbRol.ForeColor = Color.Gray; // Color placeholder
                }
                else
                {
                    cbRol.ForeColor = Color.Black; // Texto normal
                }
            };
        }

        private void CargarUsuarios()
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ObtenerUsuarios", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    tblUsuarios.AutoGenerateColumns = true;
                    tblUsuarios.DataSource = tabla;

                    // Ocultar columnas por nombre
                    if (tblUsuarios.Columns.Contains("Contraseña"))
                        tblUsuarios.Columns["Contraseña"].Visible = false;

                    if (tblUsuarios.Columns.Contains("FechaRegistro"))
                        tblUsuarios.Columns["FechaRegistro"].Visible = false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
        }
       

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtApellidoP.Text = "";
            txtApellidoM.Text = "";
            txtCorreo.Text = "";
            txtNombreU.Text = "";
            txtContrasena.Text = "";
            cbRol.SelectedIndex = 0;
            idSeleccionado = -1;
            lbNombre.Text = "";
            lbApellidoP.Text = "";
            lbApellidoM.Text = "";
            lbCorreo.Text = "";
        }

        private string HashearContrasena(string contrasena)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // Método para validar solo letras, espacios y caracteres con tilde/ñ
        private bool EsSoloTexto(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");
        }

        // Método para validar el correo
        private bool ValidarCorreo()
        {
            lbCorreo.Text = ""; // Limpia mensaje previo
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(correo))
            {
                lbCorreo.Text = "Ingrese un correo electrónico.";
                return false;
            }
            else if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lbCorreo.Text = "Formato de correo inválido.";
                return false;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo AND ID_Usuario <> @ID", conexion);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@ID", idSeleccionado);

                    conexion.Open();
                    int existe = (int)cmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        lbCorreo.Text = "El correo ya está registrado.";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar correo: " + ex.Message);
                return false;
            }
            return true;
        }

        // ------------------- BOTONES -------------------

        private void tbnAgregar_Click(object sender, EventArgs e)
        {
            // Limpia los labels de error
            lbNombreU.Text = "";
            lbContrasena.Text = "";

            // Valida campos de texto (nombre, apellidos)
            if (!ValidarCamposTexto() || !ValidarCorreo()) return;

            // Valida nombre de usuario en label
            bool nombreUsuarioValido = ValidarNombreUsuario();

            // Valida la contraseña con la nueva función
            bool contrasenaValida = ValidarContrasena(txtContrasena.Text);

            // Valida rol seleccionado
            if (cbRol.SelectedIndex <= 0) // 0 es placeholder
            {
                MessageBox.Show("Por favor selecciona un rol (Cliente o Administrador).");
                return;
            }

            if (!nombreUsuarioValido || !contrasenaValida)
                return;

            try
            {
                string contrasenaHasheada = HashearContrasena(txtContrasena.Text);

                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", txtApellidoP.Text);
                    cmd.Parameters.AddWithValue("@ApellidoMaterno", txtApellidoM.Text);
                    cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                    cmd.Parameters.AddWithValue("@Usuario", txtNombreU.Text);
                    cmd.Parameters.AddWithValue("@Contraseña", contrasenaHasheada);
                    cmd.Parameters.AddWithValue("@Rol", cbRol.Text);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Usuario agregado correctamente");
                CargarUsuarios();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar usuario: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un usuario para actualizar");
                return;
            }

            // Limpia los labels de error
            lbNombreU.Text = "";
            lbContrasena.Text = "";

            // Valida campos de texto (nombre, apellidos)
            if (!ValidarCamposTexto() || !ValidarCorreo()) return;

            // Valida nombre de usuario en label
            bool nombreUsuarioValido = ValidarNombreUsuario();

            // Para actualizar no es obligatorio cambiar contraseña, así que no se valida aquí

            // Valida rol seleccionado
            if (cbRol.SelectedIndex <= 0) // 0 es placeholder
            {
                MessageBox.Show("Por favor selecciona un rol (Cliente o Administrador).");
                return;
            }

            if (!nombreUsuarioValido)
                return;

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarUsuario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Usuario", idSeleccionado);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@ApellidoPaterno", txtApellidoP.Text);
                    cmd.Parameters.AddWithValue("@ApellidoMaterno", txtApellidoM.Text);
                    cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                    cmd.Parameters.AddWithValue("@Usuario", txtNombreU.Text);
                    cmd.Parameters.AddWithValue("@Rol", cbRol.Text);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Usuario actualizado correctamente");
                CargarUsuarios();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar usuario: " + ex.Message);
            }
        }


        // Método para validar los 3 campos de texto
        private bool ValidarCamposTexto()
        {
            bool valido = true;

            lbNombre.Text = "";
            lbApellidoP.Text = "";
            lbApellidoM.Text = "";

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                lbNombre.Text = "Ingrese el nombre.";
                valido = false;
            }
            else if (!EsSoloTexto(txtNombre.Text))
            {
                lbNombre.Text = "Solo letras y sin caracteres especiales.";
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtApellidoP.Text))
            {
                lbApellidoP.Text = "Ingrese el apellido paterno.";
                valido = false;
            }
            else if (!EsSoloTexto(txtApellidoP.Text))
            {
                lbApellidoP.Text = "Solo letras y sin caracteres especiales.";
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtApellidoM.Text))
            {
                lbApellidoM.Text = "Ingrese el apellido materno.";
                valido = false;
            }
            else if (!EsSoloTexto(txtApellidoM.Text))
            {
                lbApellidoM.Text = "Solo letras y sin caracteres especiales.";
                valido = false;
            }

            return valido;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un usuario para eliminar");
                return;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Usuario", idSeleccionado);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Usuario eliminado");
                CargarUsuarios();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message);
            }
        }

        private void tblUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = tblUsuarios.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["ID_Usuario"].Value);
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellidoP.Text = fila.Cells["ApellidoPaterno"].Value.ToString();
                txtApellidoM.Text = fila.Cells["ApellidoMaterno"].Value.ToString();
                txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
                txtNombreU.Text = fila.Cells["Usuario"].Value.ToString();
                txtContrasena.Text = "";
                cbRol.Text = fila.Cells["Rol"].Value.ToString();

                tbnAgregar.Enabled = false;

                txtContrasena.Visible = false;
                label11.Visible = false;
                lbContrasena.Visible = false;
            }
        }

        // ------------------- MÉTODOS VACÍOS -------------------

        private void cbRol_SelectedIndexChanged(object sender, EventArgs e) { }
        private void tblUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private bool ValidarNombreUsuario()
        {
            lbNombreU.Text = ""; // Limpia mensaje previo
            string usuario = txtNombreU.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario))
            {
                lbNombreU.Text = "Ingrese un nombre de usuario.";
                return false;
            }
            else if (!Regex.IsMatch(usuario, @"^[a-zA-Z0-9_.-]{3,20}$")) // Ejemplo: 3-20 caracteres permitidos
            {
                lbNombreU.Text = "Usuario inválido (3-20 chars, letras/números).";
                return false;
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario AND ID_Usuario <> @ID", conexion);
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@ID", idSeleccionado); // -1 si es nuevo

                    conexion.Open();
                    int existe = (int)cmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        lbNombreU.Text = "El nombre de usuario ya está registrado.";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar nombre de usuario: " + ex.Message);
                return false;
            }

            return true;
        }
        
        private bool ValidarContrasena(string contrasena)
        {
            lbContrasena.Text = ""; // Limpia mensaje previo

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                lbContrasena.Text = "Ingrese una contraseña.";
                return false;
            }

            if (contrasena.Length < 8)
            {
                lbContrasena.Text = "Mínimo 8 caracteres.";
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"[A-Z]"))
            {
                lbContrasena.Text = "Debe contener al menos una letra mayúscula.";
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"\d"))
            {
                lbContrasena.Text = "Debe contener al menos un número.";
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"[\W_]"))
            {
                lbContrasena.Text = "Debe contener al menos un carácter especial.";
                return false;
            }

            return true;
        }


        private void btnCambiar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un usuario para cambiar la contraseña.");
                return;
            }

            string nuevaContrasena = Interaction.InputBox("Ingrese la nueva contraseña:", "Cambiar contraseña", "", -1, -1);
            if (string.IsNullOrWhiteSpace(nuevaContrasena))
            {
                MessageBox.Show("No ingresó una contraseña.");
                return;
            }

            string confirmarContrasena = Interaction.InputBox("Confirme la nueva contraseña:", "Cambiar contraseña", "", -1, -1);
            if (nuevaContrasena != confirmarContrasena)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            string hash = HashearContrasena(nuevaContrasena);

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_CambiarContrasena", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Usuario", idSeleccionado);
                    cmd.Parameters.AddWithValue("@NuevaContrasenaHash", hash);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Contraseña cambiada con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar contraseña: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            // 🔹 Habilitar botón de agregar
            tbnAgregar.Enabled = true;

            txtContrasena.Visible = true;
            label11.Visible = true;
            lbContrasena.Visible = true;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim();
            string rol = cbRol.SelectedIndex > 0 ? cbRol.Text : null; // Asumiendo que índice 0 es "Seleccione una opción"

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarUsuarios", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Busqueda", busqueda);
                    cmd.Parameters.AddWithValue("@Rol", (object)rol ?? DBNull.Value);

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    tblUsuarios.DataSource = tabla;

                    // Ocultar columnas sensibles
                    if (tblUsuarios.Columns.Contains("Contraseña"))
                        tblUsuarios.Columns["Contraseña"].Visible = false;

                    if (tblUsuarios.Columns.Contains("FechaRegistro"))
                        tblUsuarios.Columns["FechaRegistro"].Visible = false;

                    if (tblUsuarios.Columns.Contains("Estado"))
                        tblUsuarios.Columns["Estado"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar la búsqueda: " + ex.Message);
            }
        }


    }
}

