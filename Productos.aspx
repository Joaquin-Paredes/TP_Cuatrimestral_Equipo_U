<%@ Page Title="Productos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Productos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <main>

        <h2>Gestión de Productos</h2>
        <hr />

        <div class="mb-3">
            <asp:CheckBox ID="chkVerInactivos" runat="server" Text=" Mostrar productos eliminados" AutoPostBack="true" CssClass="form-check-label fw-bold text-danger" OnCheckedChanged="chkVerInactivos_CheckedChanged" />
        </div>

        <div class="card p-4 mb-4">

            <h4>Datos del Producto</h4>

            <div class="row">

                <div class="col-md-4 mb-3">
                    <label class="form-label">Código de Producto</label>
                    <asp:TextBox ID="txtCodigoProducto" runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese el código">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvCodigoProducto" runat="server"
                        ControlToValidate="txtCodigoProducto"
                        ErrorMessage="El código del producto es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Nombre</label>
                    <asp:TextBox ID="txtNombreProducto" runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese el nombre">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvNombreProducto" runat="server"
                        ControlToValidate="txtNombreProducto"
                        ErrorMessage="El nombre del producto es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-4 mb-3 position-relative">
                    <label class="form-label">Marca</label>
                    <input type="text" id="txtBuscarMarca"
                        class="form-control"
                        placeholder="Escriba o elija una marca..."
                        autocomplete="off"
                        onfocus="abrirListaMarcas()"
                        oninput="filtrarListaMarcas()" />

                    <div id="listaDesplegableMarcas"
                         class="list-group position-absolute w-100 shadow bg-white"
                         style="display: none; max-height: 220px; overflow-y: auto; z-index: 1050;">
                    </div>

                    <asp:DropDownList ID="ddlMarca" runat="server"
                        CssClass="d-none">
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-3 position-relative">
                    <label class="form-label">Categoría</label>
                    <input type="text" id="txtBuscarCategoria"
                        class="form-control"
                        placeholder="Escriba o elija una categoría..."
                        autocomplete="off"
                        onfocus="abrirListaCategorias()"
                        oninput="filtrarListaCategorias()" />

                    <div id="listaDesplegableCategorias"
                         class="list-group position-absolute w-100 shadow bg-white"
                         style="display: none; max-height: 220px; overflow-y: auto; z-index: 1050;">
                    </div>

                    <asp:DropDownList ID="ddlCategoria" runat="server"
                        CssClass="d-none">
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Precio</label>
                    <asp:TextBox ID="txtPrecio" runat="server"
                        CssClass="form-control"
                        placeholder="Ej: 1500.00">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPrecioProducto" runat="server"
                        ControlToValidate="txtPrecio"
                        ErrorMessage="El precio es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revPrecioProducto" runat="server"
                        ControlToValidate="txtPrecio"
                        ValidationExpression="^\d+([.,]\d{1,2})?$"
                        ErrorMessage="Ingrese un precio numérico válido (hasta 2 decimales)."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                        
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Stock actual</label>
                    <asp:TextBox ID="txtStock" runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese el stock">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvStockProducto" runat="server"
                        ControlToValidate="txtStock"
                        ErrorMessage="El stock actual es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revStockProducto" runat="server"
                        ControlToValidate="txtStock"
                        ValidationExpression="^\d+$"
                        ErrorMessage="El stock actual debe ser un número entero válido."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Stock mínimo</label>
                    <asp:TextBox ID="txtStockMinimo" runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese el stock mínimo">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvStockMinimoProducto" runat="server"
                        ControlToValidate="txtStockMinimo"
                        ErrorMessage="El stock mínimo es obligatorio."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                    <asp:RegularExpressionValidator ID="revStockMinimoProducto" runat="server"
                        ControlToValidate="txtStockMinimo"
                        ValidationExpression="^\d+$"
                        ErrorMessage="El stock mínimo debe ser un número entero válido."
                        CssClass="text-danger small"
                        Display="Dynamic" />

                </div>

            </div>

            <div class="mt-2 d-flex align-items-center flex-wrap gap-2">

                <asp:Button ID="btnAgregar" runat="server"
                    Text="Agregar"
                    CssClass="btn btn-primary"
                    OnClick="btnAgregar_Click" />

                <asp:Button ID="btnModificar" runat="server"
                    Text="Modificar"
                    CssClass="btn btn-warning"
                    OnClick="btnModificar_Click" />

                <asp:Button ID="btnEliminar" runat="server"
                    Text="Eliminar"
                    CssClass="btn btn-danger"
                    OnClick="btnEliminar_Click"
                    CausesValidation="false" />

                <asp:Button ID="btnReactivar" runat="server" 
                    Text="Reactivar" 
                    CssClass="btn btn-success" 
                    OnClick="btnReactivar_Click" 
                    CausesValidation="false" />

                <asp:Button ID="btnLimpiar" runat="server"
                    Text="Limpiar"
                    CssClass="btn btn-secondary"
                    OnClick="btnLimpiar_Click"
                    CausesValidation="false" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="ms-3 fw-bold"></asp:Label>

            </div>

        </div>

        <div class="card p-4 mb-4">

            <h4>Buscar Productos</h4>

            <div class="row">

                <div class="col-md-4 mb-3">
                    <label class="form-label">Nombre o Código</label>
                    <asp:TextBox ID="txtBuscar" runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese nombre o código">
                    </asp:TextBox>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Filtrar por Marca</label>
                    <asp:DropDownList ID="ddlFiltroMarca" runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>
                </div>

                <div class="col-md-4 mb-3">
                    <label class="form-label">Filtrar por Categoría</label>
                    <asp:DropDownList ID="ddlFiltroCategoria" runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>
                </div>

            </div>

            <div class="mt-2">

                <asp:Button ID="btnBuscar" runat="server"
                    Text="Buscar"
                    CssClass="btn btn-primary"
                    OnClick="btnBuscar_Click"
                    CausesValidation="false" />

                <asp:Button ID="btnLimpiarFiltros" runat="server"
                    Text="Limpiar filtros"
                    CssClass="btn btn-secondary"
                    OnClick="btnLimpiarFiltros_Click"
                    CausesValidation="false" />

            </div>

        </div>

        <h4>Listado de Productos</h4>

        <div class="mb-3">
            <asp:TextBox ID="txtBuscarNombreDinamico" runat="server"
                ClientIDMode="Static"
                CssClass="form-control"
                placeholder="Buscar por nombre..."
                AutoPostBack="true"
                OnTextChanged="txtBuscarNombreDinamico_TextChanged" 
                onkeydown="guardarScroll()" />
        </div>

        <div class="table-responsive">

            <asp:GridView ID="dgvProductos" runat="server"
                CssClass="table table-striped table-bordered"
                AutoGenerateColumns="False"
                DataKeyNames="Codigo"
                OnSelectedIndexChanged="dgvProductos_SelectedIndexChanged"
                ShowHeaderWhenEmpty="True"
                EmptyDataText="No hay productos para mostrar.">

                <Columns>

                    <asp:CommandField
                        ShowSelectButton="True"
                        SelectText="Ver detalle"
                        HeaderText="Acción" ControlStyle-CssClass="btn btn-sm btn-outline-primary" />

                    <asp:BoundField
                        DataField="Codigo"
                        HeaderText="Código" />

                    <asp:BoundField
                        DataField="Nombre"
                        HeaderText="Nombre" />

                    <asp:BoundField
                        DataField="Marca"
                        HeaderText="Marca" />

                    <asp:BoundField
                        DataField="Categoria"
                        HeaderText="Categoría" />

                    <asp:BoundField
                        DataField="Precio"
                        HeaderText="Precio" />

                    <asp:BoundField
                        DataField="Stock"
                        HeaderText="Stock actual" />

                    <asp:BoundField
                        DataField="StockMinimo"
                        HeaderText="Stock mínimo" />

                </Columns>

            </asp:GridView>

        </div>

        <asp:Panel ID="pnlDetalleProducto" runat="server"
            Visible="false" CssClass="card p-4 mt-4">

            <h4>Detalle completo del Producto</h4>
            <hr />

            <div class="row">

                <div class="col-md-4 mb-3">
                    <strong>Código:</strong>
                    <asp:Label ID="lblDetalleCodigo" runat="server" />
                </div>

                <div class="col-md-4 mb-3">
                    <strong>Nombre:</strong>
                    <asp:Label ID="lblDetalleNombre" runat="server" />
                </div>

                <div class="col-md-4 mb-3">
                    <strong>Marca:</strong>
                    <asp:Label ID="lblDetalleMarca" runat="server" />
                </div>

                <div class="col-md-4 mb-3">
                    <strong>Categoría:</strong>
                    <asp:Label ID="lblDetalleCategoria" runat="server" />
                </div>

                <div class="col-md-4 mb-3">
                    <strong>Precio:</strong>
                    <asp:Label ID="lblDetallePrecio" runat="server" />
                </div>

                <div class="col-md-4 mb-3">
                    <strong>Stock actual:</strong>
                    <asp:Label ID="lblDetalleStock" runat="server" />
                </div>

                <div class="col-md-4 mb-3">
                    <strong>Stock mínimo:</strong>
                    <asp:Label ID="lblDetalleStockMinimo" runat="server" />
                </div>

            </div>

        </asp:Panel>

    </main>

    <script>
    function guardarScroll() {
        sessionStorage.setItem("scrollProductos", window.scrollY);
    }

    window.addEventListener("load", function () {
        const pos = sessionStorage.getItem("scrollProductos");
        if (pos !== null) {
            window.scrollTo(0, parseInt(pos, 10));
            sessionStorage.removeItem("scrollProductos");
        }
    });
</script>

    <script type="text/javascript">
        let marcasDisponibles = [];
        let categoriasDisponibles = [];

        function sincronizarInputsDesdeSelect() {
            const ddlM = document.getElementById("<%= ddlMarca.ClientID %>");
            const txtM = document.getElementById("txtBuscarMarca");
            if (ddlM && txtM) {
                const optM = ddlM.options[ddlM.selectedIndex];
                txtM.value = (optM && optM.value) ? optM.text : "";
            }

            const ddlC = document.getElementById("<%= ddlCategoria.ClientID %>");
            const txtC = document.getElementById("txtBuscarCategoria");
            if (ddlC && txtC) {
                const optC = ddlC.options[ddlC.selectedIndex];
                txtC.value = (optC && optC.value) ? optC.text : "";
            }
        }

        window.addEventListener("load", sincronizarInputsDesdeSelect);

        function renderizarMarcas(texto = "") {
            const lista = document.getElementById("listaDesplegableMarcas");
            const input = document.getElementById("txtBuscarMarca");
            const ddl = document.getElementById("<%= ddlMarca.ClientID %>");
            if (!lista || !input || !ddl) return;

            const q = texto.trim().toLowerCase();
            lista.innerHTML = "";

            const filtrados = marcasDisponibles.filter(m =>
                (m.nombre && m.nombre.toLowerCase().includes(q)) ||
                (m.codigo && m.codigo.toLowerCase().includes(q))
            );

            if (filtrados.length === 0) {
                lista.innerHTML = `<div class="list-group-item text-muted small">Sin marcas coincidentes</div>`;
                return;
            }

            filtrados.forEach(m => {
                const btn = document.createElement("button");
                btn.type = "button";
                btn.className = "list-group-item list-group-item-action text-start py-2";
                btn.innerHTML = `
                    <div class="fw-semibold">${m.nombre}</div>
                    <small class="text-muted">${m.codigo ? "Cód: " + m.codigo : ""}</small>
                `;
                btn.onclick = function () {
                    input.value = m.nombre;
                    ddl.value = m.codigo;
                    lista.style.display = "none";
                };
                lista.appendChild(btn);
            });
        }

        function abrirListaMarcas() {
            const input = document.getElementById("txtBuscarMarca");
            const lista = document.getElementById("listaDesplegableMarcas");
            if (!input || !lista) return;
            renderizarMarcas(input.value);
            lista.style.display = "block";
        }

        function filtrarListaMarcas() {
            const input = document.getElementById("txtBuscarMarca");
            const lista = document.getElementById("listaDesplegableMarcas");
            const ddl = document.getElementById("<%= ddlMarca.ClientID %>");
            if (!input || !lista) return;

            if (ddl && !input.value.trim()) ddl.value = "";
            renderizarMarcas(input.value);
            lista.style.display = "block";
        }

        function renderizarCategorias(texto = "") {
            const lista = document.getElementById("listaDesplegableCategorias");
            const input = document.getElementById("txtBuscarCategoria");
            const ddl = document.getElementById("<%= ddlCategoria.ClientID %>");
            if (!lista || !input || !ddl) return;

            const q = texto.trim().toLowerCase();
            lista.innerHTML = "";

            const filtrados = categoriasDisponibles.filter(c =>
                (c.nombre && c.nombre.toLowerCase().includes(q)) ||
                (c.codigo && c.codigo.toLowerCase().includes(q))
            );

            if (filtrados.length === 0) {
                lista.innerHTML = `<div class="list-group-item text-muted small">Sin categorías coincidentes</div>`;
                return;
            }

            filtrados.forEach(c => {
                const btn = document.createElement("button");
                btn.type = "button";
                btn.className = "list-group-item list-group-item-action text-start py-2";
                btn.innerHTML = `
                    <div class="fw-semibold">${c.nombre}</div>
                    <small class="text-muted">${c.codigo ? "Cód: " + c.codigo : ""}</small>
                `;
                btn.onclick = function () {
                    input.value = c.nombre;
                    ddl.value = c.codigo;
                    lista.style.display = "none";
                };
                lista.appendChild(btn);
            });
        }

        function abrirListaCategorias() {
            const input = document.getElementById("txtBuscarCategoria");
            const lista = document.getElementById("listaDesplegableCategorias");
            if (!input || !lista) return;
            renderizarCategorias(input.value);
            lista.style.display = "block";
        }

        function filtrarListaCategorias() {
            const input = document.getElementById("txtBuscarCategoria");
            const lista = document.getElementById("listaDesplegableCategorias");
            const ddl = document.getElementById("<%= ddlCategoria.ClientID %>");
            if (!input || !lista) return;

            if (ddl && !input.value.trim()) ddl.value = "";
            renderizarCategorias(input.value);
            lista.style.display = "block";
        }

        document.addEventListener("click", function (e) {
            const txtM = document.getElementById("txtBuscarMarca");
            const lisM = document.getElementById("listaDesplegableMarcas");
            if (txtM && lisM && !txtM.contains(e.target) && !lisM.contains(e.target)) {
                lisM.style.display = "none";
            }

            const txtC = document.getElementById("txtBuscarCategoria");
            const lisC = document.getElementById("listaDesplegableCategorias");
            if (txtC && lisC && !txtC.contains(e.target) && !lisC.contains(e.target)) {
                lisC.style.display = "none";
            }
        });
    </script>

</asp:Content>