<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Gestión_Comercio_TP_Cuatrimestral_Equipo_U.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar Sesión</title>

    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #e8eef7, #d5e2f3);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }

        .login-container {
            background: white;
            width: 100%;
            max-width: 420px;
            flex: 0 0 420px;
            padding: 40px;
            border-radius: 14px;
            box-shadow: 0 8px 30px rgba(0,0,0,0.12);
        }

        .logo {
            text-align: center;
            margin-bottom: 30px;
        }

        .logo h1 {
            color: #2459a6;
            font-size: 27px;
            margin-bottom: 8px;
        }

        .logo p {
            color: #777;
            font-size: 14px;
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: bold;
            color: #333;
        }

        .form-control {
            width: 100%;
            padding: 12px;
            border: 1px solid #ccc;
            border-radius: 7px;
            font-size: 14px;
        }

        .form-control:focus {
            outline: none;
            border-color: #2459a6;
        }

        .btn-login {
            width: 100%;
            padding: 13px;
            background-color: #2459a6;
            color: white;
            border: none;
            border-radius: 7px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
        }

        .btn-login:hover {
            background-color: #194582;
        }

        .btn-secondary-login {
            width: 100%;
            padding: 12px;
            margin-top: 10px;
            background-color: #6c757d;
            color: white;
            border: none;
            border-radius: 7px;
            font-size: 15px;
            font-weight: bold;
            cursor: pointer;
        }

        .btn-secondary-login:hover {
            background-color: #565e64;
        }

        .register-link {
            text-align: center;
            margin-top: 25px;
            font-size: 14px;
            color: #666;
        }

        .register-link a {
            color: #2459a6;
            text-decoration: none;
            font-weight: bold;
        }

        .register-link a:hover {
            text-decoration: underline;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="login-container">

            <asp:Panel ID="pnlLogin" runat="server">
                <div class="logo">
                    <h1>Gestión Comercio</h1>
                    <p>Ingresá a tu cuenta para continuar</p>
                </div>

                <div class="form-group">
                    <label>Correo Electrónico o Usuario</label>
                    <asp:TextBox ID="txtEmail" runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese su correo o nombre de usuario">
                    </asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Contraseña</label>
                    <asp:TextBox ID="txtContrasena" runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        placeholder="Ingrese su contraseña">
                    </asp:TextBox>
                </div>

                <asp:Button ID="btnIniciarSesion" runat="server"
                    Text="Iniciar Sesión"
                    CssClass="btn-login"
                    OnClick="btnIniciarSesion_Click" />

                <div style="margin-top: 12px; min-height: 20px; text-align: center;">
                    <asp:Label ID="lblMensaje" runat="server" ForeColor="#c62828" Font-Bold="true"></asp:Label>
                </div>

                <div class="register-link" style="margin-top: 10px;">
                    <asp:LinkButton ID="btnMostrarRecuperar" runat="server" OnClick="btnMostrarRecuperar_Click">¿Olvidaste tu contraseña?</asp:LinkButton>
                </div>

                <div class="register-link">
                    ¿No tenés una cuenta?
                    <asp:HyperLink ID="lnkRegistro" runat="server"
                        NavigateUrl="~/Registro.aspx"
                        Text="Crear cuenta">
                    </asp:HyperLink>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlRecuperar" runat="server" Visible="false">
                <div class="logo">
                    <h1>Recuperar Contraseña</h1>
                    <p>Ingresá tu correo para recibir un código de 6 dígitos</p>
                </div>

                <div class="form-group">
                    <label>Correo Electrónico</label>
                    <asp:TextBox ID="txtEmailRecuperar" runat="server"
                        CssClass="form-control"
                        TextMode="Email"
                        placeholder="Ingrese su correo registrado">
                    </asp:TextBox>
                </div>

                <asp:Button ID="btnRecuperar" runat="server"
                    Text="Enviar Código"
                    CssClass="btn-login"
                    OnClick="btnRecuperar_Click" />

                <div style="margin-top: 15px; min-height: 30px; text-align: center;">
                    <asp:Label ID="lblMensajeRecuperar" runat="server" Font-Bold="true"></asp:Label>
                </div>

                <div class="register-link">
                    <asp:LinkButton ID="btnVolverLogin" runat="server" OnClick="btnVolverLogin_Click">Volver al inicio de sesión</asp:LinkButton>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlVerificarCodigo" runat="server" Visible="false">
                <div class="logo">
                    <h1>Verificar Código</h1>
                    <p>Ingresá el código de 6 dígitos que enviamos a tu correo</p>
                </div>

                <div class="form-group">
                    <label>Código de Recuperación</label>
                    <asp:TextBox ID="txtCodigoIngresado" runat="server"
                        CssClass="form-control"
                        MaxLength="6"
                        placeholder="Ej: 123456">
                    </asp:TextBox>
                </div>

                <asp:Button ID="btnVerificarCodigo" runat="server"
                    Text="Verificar Código"
                    CssClass="btn-login"
                    OnClick="btnVerificarCodigo_Click" />

                <div style="margin-top: 15px; min-height: 30px; text-align: center;">
                    <asp:Label ID="lblMensajeCodigo" runat="server" Font-Bold="true"></asp:Label>
                </div>

                <div class="register-link">
                    <asp:LinkButton ID="btnVolverLogin2" runat="server" OnClick="btnVolverLogin_Click">Cancelar y volver al login</asp:LinkButton>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlNuevaContrasena" runat="server" Visible="false">
                <div class="logo">
                    <h1>Restablecer Contraseña</h1>
                    <p>Elegí una nueva contraseña o conservá la actual</p>
                </div>

                <div class="form-group">
                    <label>Nueva Contraseña</label>
                    <asp:TextBox ID="txtNuevaContrasena" runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        placeholder="Ingrese la nueva contraseña">
                    </asp:TextBox>
                </div>

                <div class="form-group">
                    <label>Confirmar Nueva Contraseña</label>
                    <asp:TextBox ID="txtConfirmarContrasena" runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        placeholder="Repita la nueva contraseña">
                    </asp:TextBox>
                </div>

                <asp:Button ID="btnGuardarNuevaContrasena" runat="server"
                    Text="Cambiar Contraseña"
                    CssClass="btn-login"
                    OnClick="btnGuardarNuevaContrasena_Click" />

                <asp:Button ID="btnMantenerContrasena" runat="server"
                    Text="Mantener Contraseña Actual"
                    CssClass="btn-secondary-login"
                    OnClick="btnMantenerContrasena_Click" />

                <div style="margin-top: 15px; min-height: 30px; text-align: center;">
                    <asp:Label ID="lblMensajeNuevaClave" runat="server" Font-Bold="true"></asp:Label>
                </div>
            </asp:Panel>

        </div>
    </form>
</body>
</html>