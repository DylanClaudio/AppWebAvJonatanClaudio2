<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        body {
            background-color: #0b0f19 !important; /* Fondo negro-azulado */
            color: #d1d5db !important;
        }
        .music-header {
            font-size: 2.2rem;
            font-weight: 800;
            color: #ffffff;
            margin-bottom: 25px;
            border-bottom: 1px solid #1e293b;
            padding-bottom: 15px;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .card-dark {
            background-color: #121826;
            border: 1px solid #1e293b;
            border-radius: 12px;
            padding: 30px;
            margin-bottom: 30px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.5);
        }
        .card-dark h3 {
            color: #3b82f6; /* Azul brillante */
            font-weight: 700;
            font-size: 1.2rem;
            margin-bottom: 20px;
            text-transform: uppercase;
            letter-spacing: 1px;
        }
        .form-control-dark {
            background-color: #0b0f19;
            border: 1px solid #334155;
            color: #f8fafc;
            border-radius: 8px;
            padding: 12px 15px;
            width: 100%;
            margin-bottom: 15px;
            transition: all 0.3s;
        }
        .form-control-dark:focus {
            border-color: #3b82f6;
            box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.2);
            outline: none;
            background-color: #0b0f19;
            color: #ffffff;
        }
        .btn-blue {
            background: linear-gradient(135deg, #2563eb 0%, #1d4ed8 100%);
            color: #ffffff;
            border: none;
            border-radius: 25px;
            padding: 12px 30px;
            font-weight: bold;
            font-size: 14px;
            cursor: pointer;
            transition: all 0.3s;
            box-shadow: 0 4px 15px rgba(37, 99, 235, 0.3);
        }
        .btn-blue:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(37, 99, 235, 0.5);
            color: #ffffff;
        }
        .grid-dark {
            width: 100%;
            border-collapse: collapse;
        }
        .grid-dark th {
            background-color: #1e293b;
            color: #94a3b8;
            padding: 15px;
            text-align: left;
            font-size: 0.85rem;
            letter-spacing: 1px;
            border-bottom: 2px solid #0b0f19;
        }
        .grid-dark td {
            padding: 15px;
            border-bottom: 1px solid #1e293b;
            vertical-align: middle;
            color: #e2e8f0;
        }
        .grid-dark tr:hover {
            background-color: #1e293b;
        }
        .btn-delete {
            background-color: transparent;
            color: #ef4444;
            border: 1px solid #ef4444;
            border-radius: 20px;
            padding: 6px 16px;
            font-size: 0.8rem;
            font-weight: 600;
            transition: all 0.3s;
        }
        .btn-delete:hover {
            background-color: #ef4444;
            color: #ffffff;
        }
        audio {
            height: 38px;
            width: 260px;
            border-radius: 20px;
            outline: none;
        }
        audio::-webkit-media-controls-panel {
            background-color: #1e293b;
        }
        audio::-webkit-media-controls-current-time-display,
        audio::-webkit-media-controls-time-remaining-display {
            color: #ffffff;
        }
        .msg { margin-bottom: 20px; display: block; font-size: 15px; }
    </style>

    <h2 class="music-header">
        🎵 Biblioteca de Canciones
    </h2>
    <asp:Label ID="lblMessage" runat="server" CssClass="msg" Font-Bold="true"></asp:Label>

    <div class="card-dark">
        <h3>Subir Nueva Canción</h3>
        <div class="row align-items-end">
            <div class="col-md-5">
                <label style="color: #94a3b8; font-size: 0.85rem; font-weight: bold; margin-bottom: 8px; display: block;">NOMBRE DE LA CANCIÓN</label>
                <asp:TextBox ID="txtSongName" runat="server" CssClass="form-control-dark" MaxLength="100" placeholder="Ej. Midnight City"></asp:TextBox>
            </div>
            <div class="col-md-5">
                <label style="color: #94a3b8; font-size: 0.85rem; font-weight: bold; margin-bottom: 8px; display: block;">ARCHIVO DE AUDIO (MP3)</label>
                <asp:FileUpload ID="fupSong" runat="server" CssClass="form-control-dark" />
            </div>
            <div class="col-md-2" style="margin-bottom: 15px;">
                <asp:Button ID="btnSave" runat="server" Text="Agregar" CssClass="btn-blue w-100" OnClick="btnSave_Click" />
            </div>
        </div>
    </div>

    <div class="card-dark">
        <h3>Mi Playlist</h3>
        <div class="table-responsive">
            <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="False" 
                          CssClass="grid-dark" GridLines="None"
                          OnRowCommand="gvSongs_RowCommand" DataKeyNames="ID_SONG">
                <Columns>
                    <asp:BoundField DataField="SONG_NAME" HeaderText="TÍTULO">
                        <ItemStyle Font-Bold="true" ForeColor="#ffffff" Font-Size="16px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="PLAYS" HeaderText="REPRODUCCIONES" />
                    <asp:TemplateField HeaderText="REPRODUCIR">
                        <ItemTemplate>
                            <audio controls="controls">
                                <source src='<%# ResolveUrl(Eval("SONG_PATH").ToString()) %>' type="audio/mpeg" />
                            </audio>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="OPCIONES">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" runat="server" CommandName="DeleteSong" 
                                        CommandArgument='<%# Eval("ID_SONG") %>' Text="Eliminar" 
                                        OnClientClick="return confirm('¿Seguro que deseas eliminar esta canción de tu biblioteca?');" 
                                        CssClass="btn-delete" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>