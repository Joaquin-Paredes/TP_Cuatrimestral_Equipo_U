<%@ Page Title="Ventas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ventas.aspx.cs" Inherits="Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Ventas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <h2>Gestión de Ventas</h2>
        <hr />

        <div class="card p-4 mb-4">

            <h4>Datos de la Venta</h4>

            <div class="row">

                <div class="col-md-4 mb-3">
                    <label class="form-label">Número de Venta</label>
                    <asp:TextBox ID="txtNumeroVenta" runat="server"
                        CssClass="form-control" placeholder="Ingrese el número">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvNumeroVenta" runat="server"
                        ControlToValidate="txtNumeroVenta"
                        ValidationGroup="RegistrarVenta"
                        ErrorMessage="El número de venta es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Fecha</label>
                    <asp:TextBox ID="txtFecha" runat="server"
                        TextMode="Date" CssClass="form-control">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFechaVenta" runat="server"
                        ControlToValidate="txtFecha"
                        ValidationGroup="RegistrarVenta"
                        ErrorMessage="La fecha es obligatoria."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-4 mb-3 position-relative">
                    <label class="form-label">Cliente</label>
                    <asp:TextBox ID="txtCliente" runat="server"
                        CssClass="form-control"
                        placeholder="Escriba o elija un cliente..."
                        autocomplete="off"
                        onfocus="abrirListaClientes()"
                        oninput="filtrarListaClientes()">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvClienteVenta" runat="server"
                        ControlToValidate="txtCliente"
                        ValidationGroup="RegistrarVenta"
                        ErrorMessage="Debe seleccionar un cliente."
                        CssClass="text-danger small"
                        Display="Dynamic" />

                    <div id="listaDesplegableClientes"
                         class="list-group position-absolute w-100 shadow bg-white"
                         style="display: none; max-height: 220px; overflow-y: auto; z-index: 1050;">
                    </div>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Vendedor</label>
                    <asp:TextBox ID="txtVendedor" runat="server"
                        CssClass="form-control" placeholder="Ingrese el vendedor">
                    </asp:TextBox>
                </div>

                <div class="col-md-4 mb-3 position-relative">
                    <label class="form-label">Producto</label>
                    <asp:TextBox ID="txtProducto" runat="server"
                        CssClass="form-control"
                        placeholder="Escriba o elija un producto..."
                        autocomplete="off"
                        onfocus="abrirListaProductos()"
                        oninput="filtrarListaProductos()">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvProductoVenta" runat="server"
                        ControlToValidate="txtProducto"
                        ValidationGroup="AgregarProducto"
                        ErrorMessage="Debe seleccionar un producto."
                        CssClass="text-danger small"
                        Display="Dynamic" />

                    <div id="listaDesplegableProductos"
                         class="list-group position-absolute w-100 shadow bg-white"
                         style="display: none; max-height: 220px; overflow-y: auto; z-index: 1050;">
                    </div>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Cantidad</label>
                    <asp:TextBox ID="txtCantidad" runat="server"
                        CssClass="form-control" placeholder="Ingrese la cantidad">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvCantidadVenta" runat="server"
                        ControlToValidate="txtCantidad"
                        ValidationGroup="AgregarProducto"
                        ErrorMessage="La cantidad es obligatoria."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                    <asp:CompareValidator ID="cvCantidadVenta" runat="server"
                        ControlToValidate="txtCantidad"
                        ValidationGroup="AgregarProducto"
                        Operator="GreaterThan"
                        ValueToCompare="0"
                        Type="Integer"
                        ErrorMessage="La cantidad debe ser un número entero mayor a cero."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">Precio Unitario</label>
                    <asp:TextBox ID="txtPrecioUnitario" runat="server"
                        CssClass="form-control" placeholder="Ingrese el precio">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPrecioVenta" runat="server"
                        ControlToValidate="txtPrecioUnitario"
                        ValidationGroup="AgregarProducto"
                        ErrorMessage="El precio unitario es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revPrecioVenta" runat="server"
                        ControlToValidate="txtPrecioUnitario"
                        ValidationGroup="AgregarProducto"
                        ValidationExpression="^(?:0*[1-9]\d*(?:[.,]\d+)?|0+[.,]0*[1-9]\d*)$"
                        ErrorMessage="El precio unitario debe ser un número mayor a cero."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">Total de la Venta</label>
                    <asp:TextBox ID="txtTotal" runat="server"
                        CssClass="form-control" ReadOnly="true"
                        placeholder="Total de la venta">
                    </asp:TextBox>
                </div>

            </div>

            <div class="mt-2 d-flex align-items-center flex-wrap gap-2">
                <asp:Button ID="btnAgregarProducto" runat="server"
                    Text="Agregar Producto al Carrito"
                    CssClass="btn btn-primary"
                    ValidationGroup="AgregarProducto"
                    OnClick="btnAgregarProducto_Click" />

                <asp:Label ID="lblMensajeCarrito" runat="server" CssClass="ms-3 fw-bold"></asp:Label>
            </div>

        </div>

        <div class="card p-4 mb-4">

            <h4>Carrito Temporal de Productos</h4>

            <asp:GridView ID="dgvCarrito" runat="server"
                CssClass="table table-striped table-bordered"
                AutoGenerateColumns="False"
                ShowHeaderWhenEmpty="True"
                EmptyDataText="Todavía no hay productos agregados al carrito."
                OnRowDeleting="dgvCarrito_RowDeleting">

                <Columns>
                    <asp:BoundField DataField="Producto" HeaderText="Producto" />
                    <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                    <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio Unitario" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:N2}" />
                    <asp:CommandField ShowDeleteButton="True" DeleteText="Quitar" HeaderText="Acción" CausesValidation="False" />
                </Columns>

            </asp:GridView>

        </div>

        <div class="mt-2 mb-4">
            <asp:Button ID="btnRegistrarVenta" runat="server"
                Text="Registrar Venta"
                CssClass="btn btn-success"
                ValidationGroup="RegistrarVenta"
                OnClick="btnRegistrarVenta_Click" />

            <asp:Button ID="btnModificar" runat="server"
                Text="Modificar"
                CssClass="btn btn-warning"
                Enabled="false"
                CausesValidation="false" />

            <asp:Button ID="btnAnular" runat="server"
                Text="Anular Venta"
                CssClass="btn btn-danger"
                Enabled="false"
                CausesValidation="false" />

            <asp:Button ID="btnLimpiar" runat="server"
                Text="Limpiar"
                CssClass="btn btn-secondary"
                OnClick="btnLimpiar_Click"
                CausesValidation="false" />
        </div>

        <h4>Listado de Ventas</h4>

        <asp:GridView ID="dgvVentas" runat="server"
            CssClass="table table-striped table-bordered"
            AutoGenerateColumns="False"
            ShowHeaderWhenEmpty="True"
            EmptyDataText="No hay ventas para mostrar.">

            <Columns>
                <asp:BoundField DataField="NumeroVenta" HeaderText="N° Venta" />
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" />
                <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                <asp:BoundField DataField="Vendedor" HeaderText="Vendedor" />
                <asp:BoundField DataField="Producto" HeaderText="Producto" />
                <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio Unitario" />
                <asp:BoundField DataField="Total" HeaderText="Total" />
            </Columns>

        </asp:GridView>

    </main>

    <script type="text/javascript">
        let clientesDisponibles = [];

        function renderizarClientes(texto = "") {
            const lista = document.getElementById("listaDesplegableClientes");
            const input = document.getElementById("<%= txtCliente.ClientID %>");
            if (!lista || !input) return;

            const q = texto.trim().toLowerCase();
            lista.innerHTML = "";

            const filtrados = clientesDisponibles.filter(c =>
                (c.nombre && c.nombre.toLowerCase().includes(q)) ||
                (c.cuit && c.cuit.toLowerCase().includes(q))
            );

            if (filtrados.length === 0) {
                lista.innerHTML = `<div class="list-group-item text-muted small">Sin clientes coincidentes</div>`;
                return;
            }

            filtrados.forEach(c => {
                const btn = document.createElement("button");
                btn.type = "button";
                btn.className = "list-group-item list-group-item-action text-start py-2";
                btn.innerHTML = `
                    <div class="fw-semibold">${c.nombre}</div>
                    <small class="text-muted">CUIT: ${c.cuit}</small>
                `;
                btn.onclick = function () {
                    input.value = c.nombre;
                    lista.style.display = "none";
                };
                lista.appendChild(btn);
            });
        }

        function abrirListaClientes() {
            const input = document.getElementById("<%= txtCliente.ClientID %>");
            const lista = document.getElementById("listaDesplegableClientes");
            if (!input || !lista) return;

            renderizarClientes(input.value);
            lista.style.display = "block";
        }

        function filtrarListaClientes() {
            const input = document.getElementById("<%= txtCliente.ClientID %>");
            const lista = document.getElementById("listaDesplegableClientes");
            if (!input || !lista) return;

            renderizarClientes(input.value);
            lista.style.display = "block";
        }

        document.addEventListener("click", function (e) {
            const input = document.getElementById("<%= txtCliente.ClientID %>");
            const lista = document.getElementById("listaDesplegableClientes");
            if (!input || !lista) return;

            if (!input.contains(e.target) && !lista.contains(e.target)) {
                lista.style.display = "none";
            }
        });

        let productosDisponibles = [];

        function renderizarProductos(texto = "") {
            const lista = document.getElementById("listaDesplegableProductos");
            const input = document.getElementById("<%= txtProducto.ClientID %>");
            const txtPrecio = document.getElementById("<%= txtPrecioUnitario.ClientID %>");
            if (!lista || !input) return;

            const q = texto.trim().toLowerCase();
            lista.innerHTML = "";

            const filtrados = productosDisponibles.filter(p =>
                (p.nombre && p.nombre.toLowerCase().includes(q)) ||
                (p.codigo && p.codigo.toLowerCase().includes(q))
            );

            if (filtrados.length === 0) {
                lista.innerHTML = `<div class="list-group-item text-muted small">Sin productos coincidentes</div>`;
                return;
            }

            filtrados.forEach(p => {
                const btn = document.createElement("button");
                btn.type = "button";
                btn.className = "list-group-item list-group-item-action text-start py-2";
                btn.innerHTML = `
                    <div class="fw-semibold">${p.nombre}</div>
                    <small class="text-muted">${p.codigo ? "Cód: " + p.codigo : ""}</small>
                `;
                btn.onclick = function () {
                    input.value = p.nombre;
                    if (txtPrecio && typeof p.precio !== "undefined") {
                        txtPrecio.value = p.precio;
                    }
                    lista.style.display = "none";
                };
                lista.appendChild(btn);
            });
        }

        function abrirListaProductos() {
            const input = document.getElementById("<%= txtProducto.ClientID %>");
            const lista = document.getElementById("listaDesplegableProductos");
            if (!input || !lista) return;

            renderizarProductos(input.value);
            lista.style.display = "block";
        }

        function filtrarListaProductos() {
            const input = document.getElementById("<%= txtProducto.ClientID %>");
            const lista = document.getElementById("listaDesplegableProductos");
            if (!input || !lista) return;

            renderizarProductos(input.value);
            lista.style.display = "block";
        }

        document.addEventListener("click", function (e) {
            const input = document.getElementById("<%= txtProducto.ClientID %>");
            const lista = document.getElementById("listaDesplegableProductos");
            if (!input || !lista) return;

            if (!input.contains(e.target) && !lista.contains(e.target)) {
                lista.style.display = "none";
            }
        });
    </script>

</asp:Content>