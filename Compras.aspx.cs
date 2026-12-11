using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestión_Comercio_TP_Cuatrimestral_Equipo_U
{
    public partial class Compras : System.Web.UI.Page
    {
        private DataTable Carrito
        {
            get
            {
                if (Session["CarritoCompras"] == null)
                {
                    DataTable tabla = new DataTable();

                    tabla.Columns.Add("Producto", typeof(string));
                    tabla.Columns.Add("Cantidad", typeof(int));
                    tabla.Columns.Add("PrecioUnitario", typeof(decimal));
                    tabla.Columns.Add("Subtotal", typeof(decimal));

                    Session["CarritoCompras"] = tabla;
                }

                return (DataTable)Session["CarritoCompras"];
            }
            set
            {
                Session["CarritoCompras"] = value;
            }
        }

        private class CompraItem
        {
            public string NumeroCompra { get; set; }
            public DateTime Fecha { get; set; }
            public string ProveedorNombre { get; set; }
            public string ProductoNombre { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Total { get; set; }
        }

        private class DetalleProductoItem
        {
            public string Producto { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Subtotal { get; set; }
        }

        private List<CompraItem> ObtenerCompras()
        {
            List<CompraItem> lista = new List<CompraItem>();
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = @"
                        SELECT c.NumeroCompra, c.Fecha, c.Proveedor, d.Producto, d.Cantidad, d.PrecioUnitario, d.Subtotal
                        FROM Compras c
                        INNER JOIN DetalleCompra d ON c.NumeroCompra = d.NumeroCompra
                        WHERE c.Estado = @Estado
                        ORDER BY c.Fecha DESC, c.NumeroCompra DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Estado", chkMostrarEliminadas.Checked ? 0 : 1);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new CompraItem
                            {
                                NumeroCompra = reader["NumeroCompra"].ToString(),
                                Fecha = Convert.ToDateTime(reader["Fecha"]),
                                ProveedorNombre = reader["Proveedor"].ToString(),
                                ProductoNombre = reader["Producto"].ToString(),
                                Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                                Total = Convert.ToDecimal(reader["Subtotal"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar el listado: " + ex.Message, false);
            }

            return lista;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            CargarProveedoresDesplegable();
            CargarProductosDesplegable();

            if (!IsPostBack)
            {
                txtFechaCompra.Text = DateTime.Now.ToString("yyyy-MM-dd");

                CargarCarrito();
                CargarGrilla();
            }
        }

        private void CargarGrilla()
        {
            string filtro = txtBuscarNombreDinamico.Text.Trim();

            var lista = ObtenerCompras();

            if (!string.IsNullOrEmpty(filtro))
            {
                lista = lista.Where(c =>
                    (!string.IsNullOrEmpty(c.ProveedorNombre) &&
                     c.ProveedorNombre.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0) ||

                    (!string.IsNullOrEmpty(c.ProductoNombre) &&
                     c.ProductoNombre.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            dgvCompras.DataSource = lista;
            dgvCompras.DataBind();
        }

        private void CargarCarrito()
        {
            dgvCarrito.DataSource = Carrito;
            dgvCarrito.DataBind();

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = 0;

            foreach (DataRow fila in Carrito.Rows)
            {
                total += Convert.ToDecimal(fila["Subtotal"]);
            }

            txtTotalCompra.Text = total.ToString("N2", CultureInfo.CurrentCulture);
        }

        private bool TryParsePrecio(string texto, out decimal valor)
        {
            string normalizado = (texto ?? "").Trim().Replace(",", ".");
            return decimal.TryParse(
                normalizado,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out valor);
        }

        private bool ValidarProductoCarrito(out string producto, out int cantidad, out decimal precio)
        {
            producto = txtProducto.Text.Trim();
            cantidad = 0;
            precio = 0;

            if (string.IsNullOrWhiteSpace(producto))
            {
                MostrarMensaje("Debe seleccionar un producto.", false);
                return false;
            }

            if (!ValidarProductoActivo(producto))
            {
                MostrarMensaje("Debe seleccionar un producto válido y activo de la lista.", false);
                return false;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out cantidad) || cantidad <= 0)
            {
                MostrarMensaje("La cantidad debe ser un número entero mayor a cero.", false);
                return false;
            }

            if (!TryParsePrecio(txtPrecioUnitario.Text, out precio) || precio <= 0)
            {
                MostrarMensaje("El precio unitario debe ser mayor a cero.", false);
                return false;
            }

            return true;
        }

        private bool ValidarProveedorActivo(string proveedor)
        {
            var proveedoresActivos = ObtenerProveedores();
            return proveedoresActivos.Any(p =>
                string.Equals(p.Nombre.Trim(), proveedor, StringComparison.OrdinalIgnoreCase));
        }

        private bool ValidarProductoActivo(string producto)
        {
            var productosActivos = ObtenerProductos();
            return productosActivos.Any(p =>
                string.Equals(p.Nombre.Trim(), producto, StringComparison.OrdinalIgnoreCase));
        }

        private bool ValidarCompra(out DateTime fecha)
        {
            fecha = DateTime.MinValue;

            if (Carrito.Rows.Count == 0)
            {
                MostrarMensaje("El carrito está vacío. Agregue al menos un producto antes de registrar la compra.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroCompra.Text))
            {
                MostrarMensaje("El número de compra es obligatorio.", false);
                return false;
            }

            if (!DateTime.TryParseExact(
                txtFechaCompra.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out fecha))
            {
                MostrarMensaje("Ingrese una fecha válida.", false);
                return false;
            }

            string proveedor = txtProveedor.Text.Trim();
            if (string.IsNullOrWhiteSpace(proveedor))
            {
                MostrarMensaje("Debe seleccionar un proveedor.", false);
                return false;
            }

            if (!ValidarProveedorActivo(proveedor))
            {
                MostrarMensaje("Debe seleccionar un proveedor válido de la lista.", false);
                return false;
            }

            foreach (DataRow fila in Carrito.Rows)
            {
                int cant = Convert.ToInt32(fila["Cantidad"]);
                decimal prec = Convert.ToDecimal(fila["PrecioUnitario"]);

                if (cant <= 0 || prec <= 0)
                {
                    MostrarMensaje("Todos los productos del carrito deben tener cantidad y precio mayores a cero.", false);
                    return false;
                }
            }

            return true;
        }

        private void CargarDetalleProductos(string numeroCompra)
        {
            List<DetalleProductoItem> productos = new List<DetalleProductoItem>();
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = @"
                        SELECT Producto, Cantidad, PrecioUnitario, Subtotal
                        FROM DetalleCompra
                        WHERE NumeroCompra = @NumeroCompra";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NumeroCompra", numeroCompra);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new DetalleProductoItem
                            {
                                Producto = reader["Producto"].ToString(),
                                Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                                Subtotal = Convert.ToDecimal(reader["Subtotal"])
                            });
                        }
                    }
                }

                dgvDetalleProductos.DataSource = productos;
                dgvDetalleProductos.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar los productos del detalle: " + ex.Message, false);
            }
        }

        protected void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            Page.Validate("AgregarProducto");
            if (!Page.IsValid)
                return;

            string producto;
            int cantidad;
            decimal precio;

            if (!ValidarProductoCarrito(out producto, out cantidad, out precio))
                return;

            decimal subtotal = cantidad * precio;

            DataTable tabla = Carrito;

            DataRow nuevaFila = tabla.NewRow();

            nuevaFila["Producto"] = producto;
            nuevaFila["Cantidad"] = cantidad;
            nuevaFila["PrecioUnitario"] = precio;
            nuevaFila["Subtotal"] = subtotal;

            tabla.Rows.Add(nuevaFila);

            Carrito = tabla;

            CargarCarrito();

            txtProducto.Text = "";
            txtCantidad.Text = "";
            txtPrecioUnitario.Text = "";

            MostrarMensaje("Producto agregado al carrito correctamente.", true);
        }

        protected void dgvCarrito_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable tabla = Carrito;

            if (e.RowIndex >= 0 && e.RowIndex < tabla.Rows.Count)
            {
                tabla.Rows.RemoveAt(e.RowIndex);

                Carrito = tabla;

                CargarCarrito();

                MostrarMensaje("Producto eliminado del carrito.", true);
            }

            e.Cancel = true;
        }

        protected void txtBuscarNombreDinamico_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        protected void chkMostrarEliminadas_CheckedChanged(object sender, EventArgs e)
        {
            pnlDetalleCompra.Visible = false;
            CargarGrilla();
        }

        protected void dgvCompras_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = dgvCompras.SelectedRow;
            if (fila == null) return;

            string numero = HttpUtility.HtmlDecode(fila.Cells[1].Text);
            string fechaTexto = HttpUtility.HtmlDecode(fila.Cells[2].Text);
            string proveedor = HttpUtility.HtmlDecode(fila.Cells[3].Text);
            string producto = HttpUtility.HtmlDecode(fila.Cells[4].Text);
            string cantidad = HttpUtility.HtmlDecode(fila.Cells[5].Text);
            string total = HttpUtility.HtmlDecode(fila.Cells[7].Text);

            lblDetNumero.Text = numero;
            lblDetFecha.Text = fechaTexto;
            lblDetProveedor.Text = proveedor;
            lblDetProducto.Text = producto;
            lblDetCantidad.Text = cantidad;
            lblDetTotal.Text = total;

            txtNumeroCompra.Text = numero;
            txtProveedor.Text = proveedor;

            DateTime fechaParsed;
            if (DateTime.TryParseExact(fechaTexto, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaParsed))
            {
                txtFechaCompra.Text = fechaParsed.ToString("yyyy-MM-dd");
            }

            CargarDetalleProductos(numero);

            pnlDetalleCompra.Visible = true;
        }

        protected void btnRegistrarCompra_Click(object sender, EventArgs e)
        {
            Page.Validate("RegistrarCompra");
            if (!Page.IsValid)
                return;

            DateTime fecha;
            if (!ValidarCompra(out fecha))
                return;

            string numeroCompra = txtNumeroCompra.Text.Trim();
            string proveedor = txtProveedor.Text.Trim();

            decimal total = 0;

            foreach (DataRow fila in Carrito.Rows)
            {
                total += Convert.ToDecimal(fila["Subtotal"]);
            }

            txtTotalCompra.Text = total.ToString("N2", CultureInfo.CurrentCulture);

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                using (SqlTransaction transaccion = conn.BeginTransaction())
                {
                    try
                    {
                        string queryExiste = @"
                            SELECT COUNT(1)
                            FROM dbo.Compras
                            WHERE NumeroCompra = @NumeroCompra";

                        SqlCommand cmdExiste = new SqlCommand(queryExiste, conn, transaccion);
                        cmdExiste.Parameters.Add("@NumeroCompra", SqlDbType.VarChar, 20).Value = numeroCompra;

                        if (Convert.ToInt32(cmdExiste.ExecuteScalar()) > 0)
                        {
                            transaccion.Rollback();
                            MostrarMensaje("Ya existe una compra registrada con ese número.", false);
                            return;
                        }

                        string queryCompra = @"
                            INSERT INTO dbo.Compras
                            (NumeroCompra, Fecha, Proveedor, Total)
                            VALUES
                            (@NumeroCompra, @Fecha, @Proveedor, @Total)";

                        SqlCommand cmdCompra = new SqlCommand(queryCompra, conn, transaccion);

                        cmdCompra.Parameters.AddWithValue("@NumeroCompra", numeroCompra);
                        cmdCompra.Parameters.AddWithValue("@Fecha", fecha);
                        cmdCompra.Parameters.AddWithValue("@Proveedor", proveedor);
                        cmdCompra.Parameters.AddWithValue("@Total", total);

                        cmdCompra.ExecuteNonQuery();

                        string queryDetalle = @"
                            INSERT INTO dbo.DetalleCompra
                            (NumeroCompra, Producto, Cantidad, PrecioUnitario, Subtotal)
                            VALUES
                            (@NumeroCompra, @Producto, @Cantidad, @PrecioUnitario, @Subtotal)";

                        foreach (DataRow fila in Carrito.Rows)
                        {
                            SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conn, transaccion);

                            cmdDetalle.Parameters.AddWithValue("@NumeroCompra", numeroCompra);
                            cmdDetalle.Parameters.AddWithValue("@Producto", fila["Producto"].ToString());
                            cmdDetalle.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fila["Cantidad"]));
                            cmdDetalle.Parameters.AddWithValue("@PrecioUnitario", Convert.ToDecimal(fila["PrecioUnitario"]));
                            cmdDetalle.Parameters.AddWithValue("@Subtotal", Convert.ToDecimal(fila["Subtotal"]));

                            cmdDetalle.ExecuteNonQuery();

                            string queryStock = @"
                                UPDATE dbo.Productos
                                SET Stock = Stock + @Cantidad
                                WHERE Nombre = @Producto AND Estado = 1";

                            SqlCommand cmdStock = new SqlCommand(queryStock, conn, transaccion);
                            cmdStock.Parameters.Add("@Cantidad", SqlDbType.Int).Value = Convert.ToInt32(fila["Cantidad"]);
                            cmdStock.Parameters.Add("@Producto", SqlDbType.VarChar, 100).Value = fila["Producto"].ToString();
                            cmdStock.ExecuteNonQuery();
                        }

                        transaccion.Commit();

                        MostrarMensaje("Compra registrada exitosamente.", true);

                        LimpiarCampos();
                        CargarGrilla();
                    }
                    catch (SqlException ex)
                    {
                        transaccion.Rollback();
                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            MostrarMensaje("Ya existe una compra registrada con ese número.", false);
                        }
                        else
                        {
                            MostrarMensaje("Error al registrar la compra: " + ex.Message, false);
                        }
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MostrarMensaje("Error al registrar la compra: " + ex.Message, false);
                    }
                }
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            Page.Validate("RegistrarCompra");
            if (!Page.IsValid)
                return;

            string numeroCompra = txtNumeroCompra.Text.Trim();
            string proveedor = txtProveedor.Text.Trim();
            DateTime fecha;

            if (string.IsNullOrWhiteSpace(numeroCompra) || string.IsNullOrWhiteSpace(proveedor))
            {
                MostrarMensaje("Ingrese el número de compra y el proveedor para modificar.", false);
                return;
            }

            if (!ValidarProveedorActivo(proveedor))
            {
                MostrarMensaje("Debe seleccionar un proveedor válido de la lista.", false);
                return;
            }

            if (!DateTime.TryParse(txtFechaCompra.Text, out fecha))
            {
                MostrarMensaje("Ingrese una fecha válida.", false);
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Compras SET Fecha = @Fecha, Proveedor = @Proveedor WHERE NumeroCompra = @NumeroCompra AND Estado = 1";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Fecha", fecha);
                    cmd.Parameters.AddWithValue("@Proveedor", proveedor);
                    cmd.Parameters.AddWithValue("@NumeroCompra", numeroCompra);

                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        CargarGrilla();
                        MostrarMensaje("Compra modificada correctamente.", true);
                    }
                    else
                    {
                        MostrarMensaje("No se encontró una compra activa con ese número.", false);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al modificar la compra: " + ex.Message, false);
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            string numeroCompra = txtNumeroCompra.Text.Trim();

            if (string.IsNullOrWhiteSpace(numeroCompra))
            {
                MostrarMensaje("Ingrese el número de compra que desea eliminar.", false);
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Compras SET Estado = 0 WHERE NumeroCompra = @NumeroCompra AND Estado = 1";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NumeroCompra", numeroCompra);

                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        LimpiarCampos();
                        txtTotalCompra.Text = "";
                        pnlDetalleCompra.Visible = false;
                        CargarGrilla();
                        MostrarMensaje("Compra eliminada correctamente.", true);
                    }
                    else
                    {
                        MostrarMensaje("No se encontró una compra activa con ese número.", false);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al eliminar la compra: " + ex.Message, false);
            }
        }

        protected void btnReactivar_Click(object sender, EventArgs e)
        {
            string numeroCompra = txtNumeroCompra.Text.Trim();

            if (string.IsNullOrWhiteSpace(numeroCompra))
            {
                MostrarMensaje("Ingrese el número de compra que desea reactivar.", false);
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Compras SET Estado = 1 WHERE NumeroCompra = @NumeroCompra AND Estado = 0";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NumeroCompra", numeroCompra);

                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        LimpiarCampos();
                        pnlDetalleCompra.Visible = false;
                        CargarGrilla();
                        MostrarMensaje("Compra reactivada correctamente.", true);
                    }
                    else
                    {
                        MostrarMensaje("No se encontró una compra inactiva con ese número.", false);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al reactivar la compra: " + ex.Message, false);
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            MostrarMensaje("", true);
        }

        private void LimpiarCampos()
        {
            txtNumeroCompra.Text = "";
            txtFechaCompra.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtProveedor.Text = "";
            txtProducto.Text = "";
            txtCantidad.Text = "";
            txtPrecioUnitario.Text = "";

            Session.Remove("CarritoCompras");

            CargarCarrito();
        }

        private void MostrarMensaje(string mensaje, bool correcto)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = correcto ? "fw-bold text-success" : "fw-bold text-danger";
        }

        private class ProveedorItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Cuit { get; set; }
        }

        private List<ProveedorItem> ObtenerProveedores()
        {
            List<ProveedorItem> lista = new List<ProveedorItem>();
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT RazonSocial, CUIT FROM Proveedores WHERE Estado = 1 ORDER BY RazonSocial ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int id = 1;
                        while (reader.Read())
                        {
                            lista.Add(new ProveedorItem
                            {
                                Id = id++,
                                Nombre = reader["RazonSocial"].ToString(),
                                Cuit = reader["CUIT"].ToString()
                            });
                        }
                    }
                }
            }
            catch { }

            return lista;
        }

        private void CargarProveedoresDesplegable()
        {
            var proveedores = ObtenerProveedores();

            var itemsJson = proveedores.Select(p =>
                $"{{ id: {p.Id}, nombre: \"{EscapeJs(p.Nombre)}\", cuit: \"{EscapeJs(p.Cuit)}\" }}"
            );

            string script = $"proveedoresDisponibles = [{string.Join(", ", itemsJson)}];";
            ScriptManager.RegisterStartupScript(this, GetType(), "CargarProveedoresJS", script, true);
        }

        private string EscapeJs(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            return texto.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
        }

        private class ProductoItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Codigo { get; set; }
        }

        private List<ProductoItem> ObtenerProductos()
        {
            List<ProductoItem> lista = new List<ProductoItem>();
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT Id, Codigo, Nombre FROM Productos WHERE Estado = 1 ORDER BY Nombre ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ProductoItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Codigo = reader["Codigo"].ToString(),
                                Nombre = reader["Nombre"].ToString()
                            });
                        }
                    }
                }
            }
            catch { }

            return lista;
        }

        private void CargarProductosDesplegable()
        {
            var productos = ObtenerProductos();

            var itemsJson = productos.Select(p =>
                $"{{ id: {p.Id}, nombre: \"{EscapeJs(p.Nombre)}\", codigo: \"{EscapeJs(p.Codigo)}\" }}"
            );

            string script = $"productosDisponibles = [{string.Join(", ", itemsJson)}];";
            ScriptManager.RegisterStartupScript(this, GetType(), "CargarProductosJS", script, true);
        }
    }
}