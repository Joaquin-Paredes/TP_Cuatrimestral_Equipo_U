using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Gestión_Comercio_TP_Cuatrimestral_Equipo_U
{
    public partial class Ventas : System.Web.UI.Page
    {
        private DataTable Carrito
        {
            get
            {
                if (ViewState["Carrito"] == null)
                {
                    DataTable tabla = new DataTable();

                    tabla.Columns.Add("Producto", typeof(string));
                    tabla.Columns.Add("Cantidad", typeof(int));
                    tabla.Columns.Add("PrecioUnitario", typeof(decimal));
                    tabla.Columns.Add("Subtotal", typeof(decimal));

                    ViewState["Carrito"] = tabla;
                }
                return (DataTable)ViewState["Carrito"];
            }
            set
            {
                ViewState["Carrito"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            CargarClientesDesplegable();
            CargarProductosDesplegable();

            if (!IsPostBack)
            {
                txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
                CargarCarrito();
                CargarVentas();
            }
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
            txtTotal.Text = total.ToString("N2", CultureInfo.CurrentCulture);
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

        private bool ValidarVenta(out DateTime fecha)
        {
            fecha = DateTime.MinValue;

            if (Carrito.Rows.Count == 0)
            {
                MostrarMensaje("El carrito está vacío. Agregue al menos un producto antes de registrar la venta.", false);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroVenta.Text))
            {
                MostrarMensaje("El número de venta es obligatorio.", false);
                return false;
            }

            if (!DateTime.TryParse(txtFecha.Text, out fecha))
            {
                MostrarMensaje("Ingrese una fecha válida.", false);
                return false;
            }

            string cliente = txtCliente.Text.Trim();
            if (string.IsNullOrWhiteSpace(cliente))
            {
                MostrarMensaje("Debe seleccionar un cliente.", false);
                return false;
            }

            var clientesActivos = ObtenerClientes();
            bool clienteExiste = clientesActivos.Any(c =>
                string.Equals(c.Nombre.Trim(), cliente, StringComparison.OrdinalIgnoreCase));

            if (!clienteExiste)
            {
                MostrarMensaje("Debe seleccionar un cliente válido de la lista.", false);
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

            int cantidadYaEnCarrito = Carrito.AsEnumerable()
        .Where(r => string.Equals(r["Producto"].ToString().Trim(), producto, StringComparison.OrdinalIgnoreCase))
        .Sum(r => Convert.ToInt32(r["Cantidad"]));

            int cantidadTotalSolicitada = cantidadYaEnCarrito + cantidad;

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                int stockActual = ObtenerStockProducto(producto, conn, null);

                if (stockActual < 0)
                {
                    MostrarMensaje("El producto seleccionado no existe o está inactivo.", false);
                    return;
                }

                if (cantidadTotalSolicitada > stockActual)
                {
                    MostrarMensaje($"Stock insuficiente para '{producto}'. Disponible: {stockActual}.", false);
                    return;
                }
            }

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

        private int ObtenerStockProducto(string nombreProducto, SqlConnection conn, SqlTransaction transaccion)
        {
            string queryStock = @"
        SELECT Stock
        FROM dbo.Productos
        WHERE Nombre = @Nombre AND Estado = 1";

            SqlCommand cmd = new SqlCommand(queryStock, conn, transaccion);
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombreProducto;

            object resultado = cmd.ExecuteScalar();
            if (resultado == null || resultado == DBNull.Value)
                return -1; // Producto inexistente o inactivo

            return Convert.ToInt32(resultado);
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

        protected void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            Page.Validate("RegistrarVenta");
            if (!Page.IsValid)
                return;

            DateTime fecha;
            if (!ValidarVenta(out fecha))
                return;

            decimal totalVenta = 0;
            foreach (DataRow fila in Carrito.Rows)
            {
                totalVenta += Convert.ToDecimal(fila["Subtotal"]);
            }

            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    foreach (DataRow fila in Carrito.Rows)
                    {
                        string prodNombre = fila["Producto"].ToString().Trim();
                        int cantVenta = Convert.ToInt32(fila["Cantidad"]);

                        int stockActual = ObtenerStockProducto(prodNombre, conn, transaccion);
                        if (stockActual < 0)
                        {
                            transaccion.Rollback();
                            MostrarMensaje($"El producto '{prodNombre}' no existe o está inactivo.", false);
                            return;
                        }

                        if (cantVenta > stockActual)
                        {
                            transaccion.Rollback();
                            MostrarMensaje($"Stock insuficiente para '{prodNombre}'. Disponible: {stockActual}, solicitado: {cantVenta}.", false);
                            return;
                        }

                        string queryDescontarStock = @"
        UPDATE dbo.Productos
        SET Stock = Stock - @Cantidad
        WHERE Nombre = @Producto AND Estado = 1 AND Stock >= @Cantidad";

                        SqlCommand cmdStock = new SqlCommand(queryDescontarStock, conn, transaccion);
                        cmdStock.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantVenta;
                        cmdStock.Parameters.Add("@Producto", SqlDbType.VarChar, 100).Value = prodNombre;

                        int filasStock = cmdStock.ExecuteNonQuery();
                        if (filasStock == 0)
                        {
                            transaccion.Rollback();
                            MostrarMensaje($"No se pudo descontar el stock de '{prodNombre}'.", false);
                            return;
                        }
                    }
                    string queryVenta = @"
                        INSERT INTO Ventas (NumeroVenta, Fecha, Cliente, Vendedor, Total)
                        VALUES (@NumeroVenta, @Fecha, @Cliente, @Vendedor, @Total);
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdVenta = new SqlCommand(queryVenta, conn, transaccion);
                    cmdVenta.Parameters.AddWithValue("@NumeroVenta", txtNumeroVenta.Text.Trim());
                    cmdVenta.Parameters.AddWithValue("@Fecha", fecha);
                    cmdVenta.Parameters.AddWithValue("@Cliente", txtCliente.Text.Trim());
                    cmdVenta.Parameters.AddWithValue("@Vendedor", txtVendedor.Text.Trim());
                    cmdVenta.Parameters.AddWithValue("@Total", totalVenta);

                    cmdVenta.ExecuteNonQuery();

                    string queryDetalle = @"
                        INSERT INTO DetalleVenta (NumeroVenta, Producto, Cantidad, PrecioUnitario, Subtotal)
                        VALUES (@NumeroVenta, @Producto, @Cantidad, @PrecioUnitario, @Subtotal)";

                    foreach (DataRow fila in Carrito.Rows)
                    {
                        SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conn, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@NumeroVenta", txtNumeroVenta.Text.Trim());
                        cmdDetalle.Parameters.AddWithValue("@Producto", fila["Producto"].ToString());
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fila["Cantidad"]));
                        cmdDetalle.Parameters.AddWithValue("@PrecioUnitario", Convert.ToDecimal(fila["PrecioUnitario"]));
                        cmdDetalle.Parameters.AddWithValue("@Subtotal", Convert.ToDecimal(fila["Subtotal"]));

                        cmdDetalle.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    CargarVentas();

                    MostrarMensaje("Venta registrada exitosamente.", true);
                    LimpiarPantallaVenta();
                }
                catch (SqlException ex)
                {
                    transaccion.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MostrarMensaje("Ya existe una venta registrada con ese número.", false);
                    }
                    else
                    {
                        MostrarMensaje("Error al registrar la venta: " + ex.Message, false);
                    }
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MostrarMensaje("Error al registrar la venta: " + ex.Message, false);
                }
            }
        }

        private class ClienteItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Cuit { get; set; }
        }

        private class ProductoItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Codigo { get; set; }
            public decimal Precio { get; set; }
        }

        private string EscapeJs(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            return texto.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
        }

        private List<ClienteItem> ObtenerClientes()
        {
            List<ClienteItem> lista = new List<ClienteItem>();
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT NombreCompleto, CUIT FROM Clientes WHERE Estado = 1 ORDER BY NombreCompleto ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int id = 1;
                        while (reader.Read())
                        {
                            lista.Add(new ClienteItem
                            {
                                Id = id++,
                                Nombre = reader["NombreCompleto"].ToString(),
                                Cuit = reader["CUIT"].ToString()
                            });
                        }
                    }
                }
            }
            catch { }

            return lista;
        }

        private void CargarClientesDesplegable()
        {
            var clientes = ObtenerClientes();

            var itemsJson = clientes.Select(c =>
                $"{{ id: {c.Id}, nombre: \"{EscapeJs(c.Nombre)}\", cuit: \"{EscapeJs(c.Cuit)}\" }}"
            );

            string script = $"clientesDisponibles = [{string.Join(", ", itemsJson)}];";
            ScriptManager.RegisterStartupScript(this, GetType(), "CargarClientesJS", script, true);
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
                    string query = "SELECT Id, Codigo, Nombre, Precio FROM Productos WHERE Estado = 1 ORDER BY Nombre ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ProductoItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Codigo = reader["Codigo"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Precio = reader["Precio"] != DBNull.Value ? Convert.ToDecimal(reader["Precio"]) : 0m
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
                $"{{ id: {p.Id}, nombre: \"{EscapeJs(p.Nombre)}\", codigo: \"{EscapeJs(p.Codigo)}\", precio: {p.Precio.ToString("0.##", CultureInfo.InvariantCulture)} }}"
            );

            string script = $"productosDisponibles = [{string.Join(", ", itemsJson)}];";
            ScriptManager.RegisterStartupScript(this, GetType(), "CargarProductosJS", script, true);
        }

        private void CargarVentas()
        {
            string connString = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
                    SELECT v.NumeroVenta,
                           v.Fecha,
                           v.Cliente,
                           v.Vendedor,
                           ISNULL(d.Producto, '') AS Producto,
                           ISNULL(d.Cantidad, 0) AS Cantidad,
                           ISNULL(d.PrecioUnitario, 0) AS PrecioUnitario,
                           v.Total
                    FROM Ventas v
                    LEFT JOIN DetalleVenta d ON v.NumeroVenta = d.NumeroVenta
                    WHERE v.Estado = 1 OR v.Estado IS NULL
                    ORDER BY v.Fecha DESC, v.NumeroVenta DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVentas.DataSource = dt;
                dgvVentas.DataBind();
            }
        }

        private void LimpiarPantallaVenta()
        {
            txtNumeroVenta.Text = "";
            txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtCliente.Text = "";
            txtVendedor.Text = "";
            txtProducto.Text = "";
            txtCantidad.Text = "";
            txtPrecioUnitario.Text = "";
            Carrito = null;
            CargarCarrito();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarPantallaVenta();
            MostrarMensaje("", true);
        }

        private void MostrarMensaje(string mensaje, bool correcto)
        {
            lblMensajeCarrito.Text = mensaje;
            lblMensajeCarrito.CssClass = correcto ? "ms-3 fw-bold text-success" : "ms-3 fw-bold text-danger";
        }
    }
}