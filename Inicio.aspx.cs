using Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Dominio;
using System;
using System.Web.UI.WebControls;

namespace Gestión_Comercio_TP_Cuatrimestral_Equipo_U
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void btnCerrarSesionHub_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            Usuario usuarioActual = Session["Usuario"] as Usuario;
            if (usuarioActual == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                lblNombreHub.Text = usuarioActual.NombreUsuario;

                if (usuarioActual.EsAdmin)
                {
                    lblRolHub.Text = "Administrador";
                    lblRolHub.CssClass = "badge bg-warning text-dark fs-6 px-3 py-2";
                }
                else
                {
                    lblRolHub.Text = "Usuario";
                    lblRolHub.CssClass = "badge bg-info text-dark fs-6 px-3 py-2";
                }

                cardVentas.Visible = true;
                cardCompras.Visible = true;
                cardProductos.Visible = true;
                cardMarcas.Visible = true;
                cardCategorias.Visible = true;
                cardClientes.Visible = usuarioActual.EsAdmin;
                cardProveedores.Visible = usuarioActual.EsAdmin;
            }
        }

        protected void btnIrModulo_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;
            if (btn != null && !string.IsNullOrWhiteSpace(btn.CommandArgument))
            {
                Session["MostrarHub"] = false;
                Response.Redirect(btn.CommandArgument, false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}