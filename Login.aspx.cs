using Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Dominio;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Gestión_Comercio_TP_Cuatrimestral_Equipo_U
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void MostrarPanel(string panel)
        {
            pnlLogin.Visible = panel == "Login";
            pnlRecuperar.Visible = panel == "Recuperar";
            pnlVerificarCodigo.Visible = panel == "Verificar";
            pnlNuevaContrasena.Visible = panel == "NuevaClave";
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            lblMensaje.ForeColor = ColorTranslator.FromHtml("#c62828");
            string usuarioIngresado = txtEmail.Text.Trim();
            string contrasenia = txtContrasena.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuarioIngresado) || string.IsNullOrWhiteSpace(contrasenia))
            {
                lblMensaje.Text = "Completá el usuario o correo y la contraseña.";
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;
            string query = "SELECT Id, NombreUsuario, Contrasenia, EsAdmin FROM Usuarios WHERE (Email = @Usuario OR NombreUsuario = @Usuario) AND Contrasenia = @Contrasenia AND Estado = 1";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Usuario", usuarioIngresado);
                    cmd.Parameters.AddWithValue("@Contrasenia", contrasenia);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Usuario usuarioLogueado = new Usuario();
                            usuarioLogueado.Id = Convert.ToInt32(reader["Id"]);
                            usuarioLogueado.NombreUsuario = reader["NombreUsuario"].ToString();
                            usuarioLogueado.Contrasenia = reader["Contrasenia"].ToString();
                            usuarioLogueado.EsAdmin = false;

                            if (reader["EsAdmin"] != DBNull.Value)
                            {
                                usuarioLogueado.EsAdmin = Convert.ToBoolean(reader["EsAdmin"]);
                            }

                            Session["Usuario"] = usuarioLogueado;
                            Session["MostrarHub"] = true;
                            Response.Redirect("~/Inicio.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                        }
                        else
                        {
                            lblMensaje.Text = "Usuario, correo o contraseña incorrectos.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al iniciar sesión: " + ex.Message;
            }
        }

        protected void btnMostrarRecuperar_Click(object sender, EventArgs e)
        {
            MostrarPanel("Recuperar");
            lblMensajeRecuperar.Text = "";
            txtEmailRecuperar.Text = "";
        }

        protected void btnVolverLogin_Click(object sender, EventArgs e)
        {
            Session.Remove("RecuperarUsuarioId");
            MostrarPanel("Login");
            lblMensaje.Text = "";
            txtEmail.Text = "";
            txtContrasena.Text = "";
        }

        private string GenerarCodigoRecuperacion()
        {
            byte[] bytes = new byte[4];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            uint valor = BitConverter.ToUInt32(bytes, 0);
            int codigo = (int)(valor % 900000) + 100000;
            return codigo.ToString();
        }

        private string EscaparJson(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            return texto
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "")
                .Replace("\n", "\\n");
        }

        private void EnviarCorreoRecuperacion(string destino, string nombreUsuario, string codigo)
        {
            string apiKey = ConfigurationManager.AppSettings["ResendApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new Exception("Falta configurar ResendApiKey en Web.config.");
            }

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string cuerpoTexto = "Hola " + nombreUsuario + ",\n\nTu código de recuperación es: " + codigo + "\n\nIngresalo en la pantalla de verificación para continuar.";
            string json = "{\"from\":\"Gestión Comercio <onboarding@resend.dev>\",\"to\":[\"" + EscaparJson(destino) + "\"],\"subject\":\"Código de recuperación de contraseña\",\"text\":\"" + EscaparJson(cuerpoTexto) + "\"}";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.resend.com/emails");
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers["Authorization"] = "Bearer " + apiKey.Trim();

            byte[] datos = Encoding.UTF8.GetBytes(json);
            request.ContentLength = datos.Length;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(datos, 0, datos.Length);
            }

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                }
            }
            catch (WebException ex)
            {
                string detalle = ex.Message;
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        detalle = reader.ReadToEnd();
                    }
                }
                throw new Exception(detalle);
            }
        }

        protected void btnRecuperar_Click(object sender, EventArgs e)
        {
            string correo = txtEmailRecuperar.Text.Trim();

            if (string.IsNullOrWhiteSpace(correo))
            {
                lblMensajeRecuperar.Text = "Ingresá un correo electrónico.";
                lblMensajeRecuperar.ForeColor = Color.Red;
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                int usuarioId = 0;
                string nombreUsuario = "";

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string queryBuscar = "SELECT Id, NombreUsuario FROM Usuarios WHERE Email = @Email AND Estado = 1";
                    using (SqlCommand cmdBuscar = new SqlCommand(queryBuscar, conn))
                    {
                        cmdBuscar.Parameters.AddWithValue("@Email", correo);
                        using (SqlDataReader reader = cmdBuscar.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                usuarioId = Convert.ToInt32(reader["Id"]);
                                nombreUsuario = reader["NombreUsuario"].ToString();
                            }
                        }
                    }

                    if (usuarioId == 0)
                    {
                        lblMensajeRecuperar.Text = "El correo no está registrado o la cuenta está inactiva.";
                        lblMensajeRecuperar.ForeColor = Color.Red;
                        return;
                    }

                    string codigo = GenerarCodigoRecuperacion();

                    string queryGuardar = "UPDATE Usuarios SET CodigoRecuperacion = @Codigo WHERE Id = @Id";
                    using (SqlCommand cmdGuardar = new SqlCommand(queryGuardar, conn))
                    {
                        cmdGuardar.Parameters.AddWithValue("@Codigo", codigo);
                        cmdGuardar.Parameters.AddWithValue("@Id", usuarioId);
                        cmdGuardar.ExecuteNonQuery();
                    }

                    EnviarCorreoRecuperacion(correo, nombreUsuario, codigo);
                }

                Session["RecuperarUsuarioId"] = usuarioId;
                txtCodigoIngresado.Text = "";
                lblMensajeCodigo.Text = "Te enviamos un código de 6 dígitos a " + correo + ".";
                lblMensajeCodigo.ForeColor = Color.Green;
                MostrarPanel("Verificar");
            }
            catch (Exception ex)
            {
                lblMensajeRecuperar.Text = "Error al enviar el código: " + ex.Message;
                lblMensajeRecuperar.ForeColor = Color.Red;
            }
        }

        protected void btnVerificarCodigo_Click(object sender, EventArgs e)
        {
            if (Session["RecuperarUsuarioId"] == null)
            {
                MostrarPanel("Recuperar");
                lblMensajeRecuperar.Text = "La sesión expiró. Volvé a solicitar el código.";
                lblMensajeRecuperar.ForeColor = Color.Red;
                return;
            }

            string codigoIngresado = txtCodigoIngresado.Text.Trim();
            if (string.IsNullOrWhiteSpace(codigoIngresado))
            {
                lblMensajeCodigo.Text = "Ingresá el código de 6 dígitos.";
                lblMensajeCodigo.ForeColor = Color.Red;
                return;
            }

            int usuarioId = Convert.ToInt32(Session["RecuperarUsuarioId"]);
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT CodigoRecuperacion FROM Usuarios WHERE Id = @Id AND Estado = 1";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", usuarioId);
                        object resultado = cmd.ExecuteScalar();
                        string codigoGuardado = resultado == null || resultado == DBNull.Value ? "" : resultado.ToString().Trim();

                        if (string.IsNullOrEmpty(codigoGuardado) || codigoGuardado != codigoIngresado)
                        {
                            lblMensajeCodigo.Text = "El código ingresado es incorrecto.";
                            lblMensajeCodigo.ForeColor = Color.Red;
                            return;
                        }
                    }
                }

                txtNuevaContrasena.Text = "";
                txtConfirmarContrasena.Text = "";
                lblMensajeNuevaClave.Text = "";
                MostrarPanel("NuevaClave");
            }
            catch (Exception ex)
            {
                lblMensajeCodigo.Text = "Error al verificar el código: " + ex.Message;
                lblMensajeCodigo.ForeColor = Color.Red;
            }
        }

        protected void btnGuardarNuevaContrasena_Click(object sender, EventArgs e)
        {
            if (Session["RecuperarUsuarioId"] == null)
            {
                MostrarPanel("Login");
                return;
            }

            string nuevaClave = txtNuevaContrasena.Text.Trim();
            string confirmarClave = txtConfirmarContrasena.Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevaClave) || string.IsNullOrWhiteSpace(confirmarClave))
            {
                lblMensajeNuevaClave.Text = "Completá ambos campos de contraseña.";
                lblMensajeNuevaClave.ForeColor = Color.Red;
                return;
            }

            if (nuevaClave != confirmarClave)
            {
                lblMensajeNuevaClave.Text = "Las contraseñas no coinciden.";
                lblMensajeNuevaClave.ForeColor = Color.Red;
                return;
            }

            int usuarioId = Convert.ToInt32(Session["RecuperarUsuarioId"]);
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Usuarios SET Contrasenia = @Contrasenia, CodigoRecuperacion = NULL WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Contrasenia", nuevaClave);
                        cmd.Parameters.AddWithValue("@Id", usuarioId);
                        cmd.ExecuteNonQuery();
                    }
                }

                Session.Remove("RecuperarUsuarioId");
                MostrarPanel("Login");
                txtEmail.Text = "";
                txtContrasena.Text = "";
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = "Contraseña actualizada correctamente. Ya podés iniciar sesión.";
            }
            catch (Exception ex)
            {
                lblMensajeNuevaClave.Text = "Error al actualizar la contraseña: " + ex.Message;
                lblMensajeNuevaClave.ForeColor = Color.Red;
            }
        }

        protected void btnMantenerContrasena_Click(object sender, EventArgs e)
        {
            if (Session["RecuperarUsuarioId"] == null)
            {
                MostrarPanel("Login");
                return;
            }

            int usuarioId = Convert.ToInt32(Session["RecuperarUsuarioId"]);
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Usuarios SET CodigoRecuperacion = NULL WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", usuarioId);
                        cmd.ExecuteNonQuery();
                    }
                }

                Session.Remove("RecuperarUsuarioId");
                MostrarPanel("Login");
                txtEmail.Text = "";
                txtContrasena.Text = "";
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = "Se mantuvo tu contraseña actual. Ya podés iniciar sesión.";
            }
            catch (Exception ex)
            {
                lblMensajeNuevaClave.Text = "Error al limpiar el código temporal: " + ex.Message;
                lblMensajeNuevaClave.ForeColor = Color.Red;
            }
        }
    }
}