<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApp.ProdAlquiler.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Propiedades en Alquiler</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .form-group { margin-bottom: 10px; }
        label { display: inline-block; width: 160px; }
        table { border-collapse: collapse; width: 100%; margin-top: 20px; }
        th, td { border: 1px solid #ccc; padding: 8px; text-align: left; }
        th { background-color: #f2f2f2; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Gestión de Propiedades en Alquiler</h2>
        
        <asp:HiddenField ID="hfId" runat="server" />

        <div class="form-group">
            <label>Dirección:</label>
            <asp:TextBox ID="txtDireccion" runat="server" Width="250px"></asp:TextBox>
        </div>
        <div class="form-group">
            <label>Tipo de Propiedad:</label>
            <asp:TextBox ID="txtTipo" runat="server" Width="250px"></asp:TextBox>
        </div>
        <div class="form-group">
            <label>Nro. Habitaciones:</label>
            <asp:TextBox ID="txtHabitaciones" runat="server" Width="100px"></asp:TextBox>
        </div>
        <div class="form-group">
            <label>Precio Mensual:</label>
            <asp:TextBox ID="txtPrecio" runat="server" Width="100px"></asp:TextBox>
        </div>
        <div class="form-group">
            <label>Disponible (si/no):</label>
            <asp:TextBox ID="txtDisponible" runat="server" Width="50px"></asp:TextBox>
        </div>

        <div class="form-group">
            <asp:Button ID="btnGuardar" runat="server" Text="Registrar / Guardar" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="btnLimpiar_Click" />
        </div>

        <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>

        <hr />

        <h3>Listado de Propiedades</h3>
        <asp:GridView ID="gvPropiedades" runat="server" AutoGenerateColumns="False" OnRowCommand="gvPropiedades_RowCommand" DataKeyNames="id">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" />
                <asp:BoundField DataField="direccion" HeaderText="Dirección" />
                <asp:BoundField DataField="tipo_propiedad" HeaderText="Tipo" />
                <asp:BoundField DataField="numero_habitaciones" HeaderText="Habitaciones" />
                <asp:BoundField DataField="precio_mensual" HeaderText="Precio ($)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="disponible" HeaderText="Disponible" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:Button ID="btnEditar" runat="server" Text="Seleccionar" CommandName="Editar" CommandArgument='<%# Container.DataItemIndex %>' />
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("id") %>' OnClientClick="return confirm('¿Desea eliminar esta propiedad?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
