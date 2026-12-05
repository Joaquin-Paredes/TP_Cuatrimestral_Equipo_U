
using Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Dominio;
using System;
using System.IO;
using System.Web;
using System.Web.UI;

namespace Gestión_Comercio_TP_Cuatrimestral_Equipo_U
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
            if (Session["Usuario"] == null)
            {
               
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            Usuario usuarioActual = Session["Usuario"] as Usuario;
            if (usuarioActual != null)
            {
                ConfigurarMenuYPermisos(usuarioActual);
            }

            string paginaActual = Path.GetFileNameWithoutExtension(

            Request.AppRelativeCurrentExecutionFilePath).ToLower();
            navMenu.Visible = paginaActual != "inicio";

            bool mostrarHub = Session["MostrarHub"] != null && (bool)Session["MostrarHub"];
            if (mostrarHub && paginaActual != "inicio")
            {
                Response.Redirect("~/Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
          
        }



        private void ConfigurarMenuYPermisos(Usuario usuarioActual)
        {
            bool esAdmin = usuarioActual.EsAdmin;

            lblUsuarioLogueado.Text = usuarioActual.NombreUsuario;

            if (esAdmin)
            {
                lblRolUsuario.Text = "Administrador";
                lblRolUsuario.CssClass = "user-role bg-warning text-dark";
            }
            else
            {
                lblRolUsuario.Text = "Usuario";
                lblRolUsuario.CssClass = "user-role bg-info text-dark";
            }

            liProductos.Visible = true;
            liMarcas.Visible = true;
            liCategorias.Visible = true;

            liClientes.Visible = esAdmin;
            liProveedores.Visible = esAdmin;

            liVentas.Visible = true;
            liCompras.Visible = true;

            if (!esAdmin)
            {
                string paginaActual = Path.GetFileNameWithoutExtension(
                    Request.AppRelativeCurrentExecutionFilePath).ToLower();

                if (paginaActual == "clientes" ||
                    paginaActual == "proveedores")
                {
                    Response.Redirect("~/Ventas.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }



        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
    

