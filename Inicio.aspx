<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .hub-header {
            background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%);
            color: #fff;
            border-radius: 16px;
            padding: 2rem;
            margin-bottom: 2rem;
        }
        .hub-card {
            border-radius: 14px;
            transition: transform 0.18s ease, box-shadow 0.18s ease, filter 0.18s ease;
            height: 100%;
            border-width: 1px;
            border-style: solid;
        }
        .hub-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 10px 22px rgba(15, 23, 42, 0.08);
            filter: brightness(0.985);
        }
        .hub-card .hub-desc {
            color: #475569;
        }

        /* Fondos suaves distintos por módulo */
        .card-ventas {
            background-color: #ecfdf5;
            border-color: #a7f3d0;
        }
        .card-compras {
            background-color: #eff6ff;
            border-color: #bfdbfe;
        }
        .card-productos {
            background-color: #ecfeff;
            border-color: #a5f3fc;
        }
        .card-marcas {
            background-color: #f8fafc;
            border-color: #cbd5e1;
        }
        .card-categorias {
            background-color: #fffbeb;
            border-color: #fde68a;
        }
        .card-clientes {
            background-color: #f1f5f9;
            border-color: #94a3b8;
        }
        .card-proveedores {
            background-color: #fef2f2;
            border-color: #fecaca;
        }
    </style>

    <div class="mt-4">
        <div class="hub-header d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div>
                <span class="badge bg-primary mb-2">Panel de acceso</span>
                <h2 class="mb-1">¡Hola, <asp:Label ID="lblNombreHub" runat="server" />!</h2>
                <p class="mb-0 text-light opacity-75">Elegí un módulo para comenzar a trabajar.</p>
            </div>
            
                <div class="d-flex align-items-center gap-2">
                <asp:Label ID="lblRolHub" runat="server" CssClass="badge fs-6 px-3 py-2" />
                    <asp:LinkButton ID="btnCerrarSesionHub" runat="server"
                  CssClass="btn btn-outline-light btn-sm"
                  CausesValidation="False"
                  OnClick="btnCerrarSesionHub_Click">
                        Cerrar sesión
                        </asp:LinkButton>
            </div>

        </div>

        <div class="row g-4">
            <div id="cardVentas" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrVentas" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Ventas.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-ventas p-4">
                        <h5 class="fw-bold mb-2">Ventas</h5>
                        <p class="hub-desc small mb-0">Registrar ventas, armar carrito y descontar stock.</p>
                    </div>
                </asp:LinkButton>
            </div>

            <div id="cardCompras" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrCompras" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Compras.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-compras p-4">
                        <h5 class="fw-bold mb-2">Compras</h5>
                        <p class="hub-desc small mb-0">Cargar compras a proveedores y sumar stock.</p>
                    </div>
                </asp:LinkButton>
            </div>

            <div id="cardProductos" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrProductos" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Productos.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-productos p-4">
                        <h5 class="fw-bold mb-2">Productos</h5>
                        <p class="hub-desc small mb-0">Gestionar catálogo, precios, stock y stock mínimo.</p>
                    </div>
                </asp:LinkButton>
            </div>

            <div id="cardMarcas" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrMarcas" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Marcas.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-marcas p-4">
                        <h5 class="fw-bold mb-2">Marcas</h5>
                        <p class="hub-desc small mb-0">Administrar marcas disponibles para los productos.</p>
                    </div>
                </asp:LinkButton>
            </div>

            <div id="cardCategorias" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrCategorias" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Categorias.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-categorias p-4">
                        <h5 class="fw-bold mb-2">Categorías</h5>
                        <p class="hub-desc small mb-0">Organizar rubros y categorías del comercio.</p>
                    </div>
                </asp:LinkButton>
            </div>

            <div id="cardClientes" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrClientes" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Clientes.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-clientes p-4">
                        <h5 class="fw-bold mb-2">Clientes</h5>
                        <p class="hub-desc small mb-0">Alta, edición y consulta de clientes (Solo Admin).</p>
                    </div>
                </asp:LinkButton>
            </div>

            <div id="cardProveedores" runat="server" class="col-12 col-sm-6 col-lg-4">
                <asp:LinkButton ID="btnIrProveedores" runat="server" OnClick="btnIrModulo_Click" CommandArgument="~/Proveedores.aspx" CssClass="text-decoration-none text-dark d-block h-100">
                    <div class="hub-card card-proveedores p-4">
                        <h5 class="fw-bold mb-2">Proveedores</h5>
                        <p class="hub-desc small mb-0">Gestionar proveedores y datos de contacto (Solo Admin).</p>
                    </div>
                </asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>