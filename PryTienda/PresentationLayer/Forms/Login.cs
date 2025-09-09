using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using PryTienda.BusinessLogicLayer.Interfaces;
using PryTienda.BusinessLogicLayer.Models;
using PryTienda.BusinessLogicLayer.Services;
using PryTienda.PresentationLayer.Forms;

namespace PryTienda
{
    public partial class Login : Form
    {
        private readonly IAuthService _authService;
        private bool mostrarContrasena = false;

        // 👉 DLL Imports para mover ventana
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public Login()
        {
            InitializeComponent();
            _authService = new AuthService(); // Inyectar servicio

            this.panelRight.MouseDown += new MouseEventHandler(PanelMD);
            this.Load += new EventHandler(Form6_Load);
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Oculta la contraseña al cargar el formulario
            txtContrasena.PasswordChar = '●';
            mostrarContrasena = false;

            // Cambiar etiqueta de correo a usuario
            label2.Text = "Usuario:";
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            if (mostrarContrasena)
            {
                // Ocultar contraseña
                txtContrasena.PasswordChar = '●';
                mostrarContrasena = false;
            }
            else
            {
                // Mostrar contraseña
                txtContrasena.PasswordChar = '\0';
                mostrarContrasena = true;
            }
        }

        private void LoginME(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.White;
            btnLogin.ForeColor = Color.FromArgb(1, 79, 148);
            btnLogin.IconColor = Color.FromArgb(1, 79, 148);
        }

        private void LoginML(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(1, 79, 148);
            btnLogin.ForeColor = Color.White;
            btnLogin.IconColor = Color.White;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void PanelMD(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lbCorreo.Text = "";
            lbContrasena.Text = "";

            string usuario = txtCorreo.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            bool valido = true;

            if (string.IsNullOrWhiteSpace(usuario))
            {
                lbCorreo.Text = "Ingrese su usuario.";
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                lbContrasena.Text = "Ingrese su contraseña.";
                valido = false;
            }

            if (!valido) return;

            // Deshabilitar botón para evitar múltiples clics
            btnLogin.Enabled = false;
            btnLogin.Text = "Iniciando sesión...";

            try
            {
                // Crear objeto de login usando los modelos de BusinessLogicLayer
                var loginData = new LoginModels.LoginRequest
                {
                    Username = usuario,
                    Password = contrasena,
                    app = 2
                };

                // Usar el servicio de autenticación en lugar de HttpClient directo
                var loginResponse = await _authService.LoginAsync(loginData);

                // Guardar el token y datos del usuario usando el servicio
                _authService.SetAuthToken(loginResponse.token);
                AppSession.CurrentUser = loginResponse.data;

                // Determinar el rol y abrir el formulario correspondiente
                string rol = loginResponse.data.role.name;

                if (rol.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    Navegacion adminForm = new Navegacion();
                    adminForm.Show();
                }
                else
                {
                    Navegacion clienteForm = new Navegacion();
                    clienteForm.Show();
                }

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                // Rehabilitar botón
                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";
            }
        }

        private void btnVer_Click_1(object sender, EventArgs e)
        {
            if (mostrarContrasena)
            {
                // Ocultar contraseña
                txtContrasena.PasswordChar = '●';
                mostrarContrasena = false;
            }
            else
            {
                // Mostrar contraseña
                txtContrasena.PasswordChar = '\0';
                mostrarContrasena = true;
            }
        }
    }
}