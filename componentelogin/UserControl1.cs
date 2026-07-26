using System.ComponentModel;

namespace componentelogin
{
    public partial class UserControl1 : UserControl
    {
        [Category("Diseños")]
        [Description("Cambia el logo de la empresa")]
        public Image? miLogo{
            get=> pblLogo.Image;
            set => pblLogo.Image = value;       
        }
        public string? textSesion { get; set; }

        [Category("Diseños")]
        [Description("Cambia el color del panel")]
        public Color fondo
        {
            get => cardLogin.BackColor;
            set => cardLogin.BackColor = value;
        }

        //crear eventos en el rallito 
        [Category("usuarios")]
        [Description("Extrae el usuario ingresado por el cliente")]
        public event EventHandler<string>? ValidarTexto;



        public UserControl1()
        {
            InitializeComponent();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (usuario.Length > 0)
            {

                if (pass.Length > 0)
                {
                    if (usuario == "admin" && pass == "1234")
                    {
                        // Abrimos la siguiente ventana (FrmDirectorioTelefonico)
                        // MisFunciones.mensajeAlerta("Bienvenido al sistemas");
                        //este codigo dispara el evento 
                        

                        txtUsuario.Clear();
                        txtPassword.Clear();

                        this.Hide();// ocultar login
                       
                        ValidarTexto?.Invoke(this, usuario);
                    }
                    else
                    {
                        MisFunciones.mensajeAlerta("Verifica tus datos");
                        txtUsuario.Text = "";
                        txtPassword.Text = "";
                        txtUsuario.Focus();
                    }
                }
                else
                {
                    MisFunciones.mensajeAlerta("Agrega tu contraseña");
                    txtPassword.Focus();
                }
            }
            else
            {
                MisFunciones.mensajeAlerta("Agrega tu usuario");
                txtUsuario.Focus();
            }
        }
    }
}
