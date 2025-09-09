using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;
using PryTienda.PresentationLayer.Forms;

namespace PryTienda.PresentationLayer.Forms
{
    public partial class Navegacion : Form
    {
        private IconButton currentBtn;
        private readonly Color defaultForeColor = SystemColors.Control;
        private readonly Color selectedForeColor = Color.FromArgb(0, 76, 142);
        private readonly Color defaultIconColor = SystemColors.Control;
        private readonly Color selectedIconColor = Color.FromArgb(0, 76, 142);
        private readonly Color defaultBackColor = Color.FromArgb(51, 51, 76);
        private readonly Color selectedBackColor = SystemColors.Control;

        private Form formularioActual = null;

        public Navegacion()
        {
            InitializeComponent();
            InitializeButtonEvents();
            ConfigurarPantallaCompleta();
        }

        private void ConfigurarPantallaCompleta()
        {
            // Configurar para que inicie maximizado
            this.WindowState = FormWindowState.Maximized;

            // Opcional: Quitar bordes para pantalla completa real
            // this.FormBorderStyle = FormBorderStyle.None;

            // Opcional: Asegurar que ocupe toda el área de trabajo
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
        }

        private void InitializeButtonEvents()
        {
            // Asignar eventos a todos los botones
            btnAlimentos.Click += Btn_Click;
            btnRopa.Click += Btn_Click;
            btnUsuarios.Click += Btn_Click;
            btnUnidades.Click += Btn_Click;
            btnSesion.Click += Btn_Click;
        }

        

        private void Btn_Click(object sender, EventArgs e)
        {
            // Restablecer el botón anterior si existe
            if (currentBtn != null)
            {
                ResetButton(currentBtn);
            }

            // Obtener el botón clickeado
            var clickedBtn = sender as IconButton;
            if (clickedBtn != null)
            {
                // Cambiar colores del botón seleccionado
                clickedBtn.ForeColor = selectedForeColor;
                clickedBtn.IconColor = selectedIconColor;
                clickedBtn.BackColor = selectedBackColor;

                // Establecer como botón actual
                currentBtn = clickedBtn;

                // Ejecutar la acción correspondiente al botón
                EjecutarAccionBoton(clickedBtn);
            }
        }

        private void EjecutarAccionBoton(IconButton boton)
        {
            switch (boton.Name)
            {
                case "btnAlimentos":
                    MostrarFormulario(new Alimentos());
                    break;
                case "btnRopa":
                    MostrarFormulario(new Ropa());
                    break;
                case "btnUsuarios":
                    MostrarFormulario(new Usuarios());
                    break;
                case "btnUnidades":
                    MostrarFormulario(new Unidades());
                    break;
                case "btnSesion":
                    CerrarSesion();
                    break;
            }
        }

        private void MostrarFormulario(Form formularioHijo)
        {
            try
            {
                // Cerrar formulario actual si existe
                if (formularioActual != null)
                {
                    formularioActual.Close();
                    formularioActual.Dispose();
                }

                // Configurar nuevo formulario
                formularioActual = formularioHijo;
                formularioHijo.TopLevel = false;
                formularioHijo.FormBorderStyle = FormBorderStyle.None;
                formularioHijo.Dock = DockStyle.Fill;

                // Limpiar panel y agregar el formulario
                panelContenido.Controls.Clear();
                panelContenido.Controls.Add(formularioHijo);

                // Traer al frente y mostrar
                formularioHijo.BringToFront();
                formularioHijo.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar formulario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CerrarSesion()
        {
            var result = MessageBox.Show("¿Estás seguro de que deseas cerrar sesión?", "Cerrar Sesión",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Aquí va la lógica para cerrar sesión
                // Por ejemplo, volver al formulario de login
                Login loginForm = new Login();
                loginForm.Show();
                this.Hide();
            }
        }

        private void ResetButton(IconButton btn)
        {
            btn.ForeColor = defaultForeColor;
            btn.IconColor = defaultIconColor;
            btn.BackColor = defaultBackColor;
        }

        public void ActivateButton(IconButton button)
        {
            if (currentBtn != null)
            {
                ResetButton(currentBtn);
            }

            button.ForeColor = selectedForeColor;
            button.IconColor = selectedIconColor;
            button.BackColor = selectedBackColor;
            currentBtn = button;

            // Ejecutar la acción del botón
            EjecutarAccionBoton(button);
        }

        // Métodos individuales para cada botón (ahora llaman a ActivateButton)
        private void btnAlimentos_Click(object sender, EventArgs e)
        {
            ActivateButton(btnAlimentos);
        }

        private void btnRopa_Click(object sender, EventArgs e)
        {
            ActivateButton(btnRopa);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            ActivateButton(btnUsuarios);
        }

        private void btnUnidades_Click(object sender, EventArgs e)
        {
            ActivateButton(btnUnidades);
        }

        private void btnSesion_Click(object sender, EventArgs e)
        {
            ActivateButton(btnSesion);
        }

        public void ResetAllButtons()
        {
            ResetButton(btnAlimentos);
            ResetButton(btnRopa);
            ResetButton(btnUsuarios);
            ResetButton(btnUnidades);
            ResetButton(btnSesion);
            currentBtn = null;
        }

        // Método para limpiar el panel de contenido
        public void LimpiarPanelContenido()
        {
            if (formularioActual != null)
            {
                formularioActual.Close();
                formularioActual.Dispose();
                formularioActual = null;
            }
            panelContenido.Controls.Clear();
        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }



        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal; btnRestaurar.Visible = false; btnMaximizar.Visible = true;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized; btnMaximizar.Visible = false; btnRestaurar.Visible = true;
        }
    }
}