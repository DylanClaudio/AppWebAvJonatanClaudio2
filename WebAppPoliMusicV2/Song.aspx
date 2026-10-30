<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV2.Song" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PoliMusic - Web Player</title>
    <style>
        /* Reset & Base */
        * { box-sizing: border-box; margin: 0; padding: 0; }
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f7fb; color: #333333; display: flex; }
        
        /* Layout */
        .sidebar { width: 240px; background: linear-gradient(180deg, #002244 0%, #0055a4 100%); color: white; height: 100vh; position: fixed; padding: 25px; display: flex; flex-direction: column; }
        .main-content { margin-left: 240px; flex-grow: 1; padding: 30px 50px; min-height: 100vh; width: calc(100% - 240px); }
        
        /* Sidebar Elements */
        .logo { font-size: 26px; font-weight: 800; margin-bottom: 45px; display: flex; align-items: center; gap: 10px; letter-spacing: -0.5px; }
        .logo span { color: #88ccff; }
        .nav-menu { list-style: none; }
        .nav-menu li { margin-bottom: 18px; }
        .nav-menu a { color: #b3d4ff; text-decoration: none; font-size: 14px; font-weight: 600; transition: color 0.3s; display: block; }
        .nav-menu a:hover, .nav-menu a.active { color: #ffffff; border-left: 3px solid #88ccff; padding-left: 8px; margin-left: -11px; }

        /* Topbar */
        .topbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 40px; }
        .page-title { font-size: 34px; font-weight: 800; color: #002244; letter-spacing: -1px; }
        .user-controls a { background-color: #ffffff; color: #0055a4; padding: 10px 24px; border-radius: 25px; text-decoration: none; font-weight: bold; font-size: 13px; box-shadow: 0 4px 10px rgba(0,85,164,0.15); transition: all 0.3s; }
        .user-controls a:hover { background-color: #0055a4; color: #ffffff; transform: scale(1.05); }

        /* Cards / Sections */
        .card { background-color: #ffffff; border-radius: 12px; padding: 30px; margin-bottom: 30px; box-shadow: 0 8px 24px rgba(0,34,68,0.04); }
        .card h3 { margin-bottom: 25px; color: #003366; font-size: 18px; font-weight: 700; border-bottom: 1px solid #eef2f6; padding-bottom: 15px; }

        /* Form Styles */
        .form-row { display: flex; gap: 20px; margin-bottom: 20px; flex-wrap: wrap; }
        .form-group { flex: 1; min-width: 200px; }
        .form-group label { display: block; font-size: 12px; font-weight: 700; color: #666; margin-bottom: 8px; text-transform: uppercase; letter-spacing: 0.5px; }
        .form-control { width: 100%; padding: 12px 15px; border: 1px solid #ccd6e0; border-radius: 8px; font-size: 14px; background-color: #f8fafc; transition: all 0.3s; }
        .form-control:focus { outline: none; border-color: #0055a4; background-color: #ffffff; box-shadow: 0 0 0 3px rgba(0,85,164,0.1); }
        
        .btn-submit { background-color: #0055a4; color: white; padding: 12px 30px; border: none; border-radius: 30px; cursor: pointer; font-weight: bold; font-size: 14px; transition: all 0.3s; margin-top: 10px; box-shadow: 0 4px 12px rgba(0,85,164,0.2); }
        .btn-submit:hover { background-color: #003366; transform: translateY(-2px); box-shadow: 0 6px 15px rgba(0,85,164,0.3); }

        /* Playlist Table (GridView) */
        .playlist-table { width: 100%; border-collapse: collapse; text-align: left; }
        .playlist-table th { padding: 15px; color: #8898aa; font-size: 12px; text-transform: uppercase; border-bottom: 1px solid #eef2f6; font-weight: 600; letter-spacing: 0.5px; }
        .playlist-table td { padding: 15px; border-bottom: 1px solid #f4f7fb; color: #333; font-size: 14px; vertical-align: middle; }
        .playlist-table tr { transition: background-color 0.2s; }
        .playlist-table tr:hover { background-color: #f0f7ff; border-radius: 8px; }
        
        /* Audio Player HTML5 */
        audio { height: 35px; width: 260px; outline: none; border-radius: 20px; }
        audio::-webkit-media-controls-panel { background-color: #f4f7fb; }
        
        /* Custom Delete Button */
        .btn-delete { background-color: transparent; color: #e63946; border: 1px solid #e63946; border-radius: 20px; padding: 6px 15px; cursor: pointer; font-size: 12px; font-weight: 600; transition: all 0.2s; }
        .btn-delete:hover { background-color: #e63946; color: white; }

        .msg { margin-bottom: 20px; display: block; font-size: 14px; }
    </style>
</head>
<body>
    <form id="formSong" runat="server" enctype="multipart/form-data" style="display: flex; width: 100%;">
        
        <!-- Barra Lateral -->
        <aside class="sidebar">
            <div class="logo">
                🎵 Poli<span>Music</span>
            </div>
            <ul class="nav-menu">
                <li><a href="#" class="active">📚 Mi Biblioteca</a></li>
                <li><a href="#">🔍 Explorar</a></li>
                <li><a href="#">➕ Subir Canción</a></li>
                <li><a href="#">💖 Favoritos</a></li>
            </ul>
        </aside>

        <!-- Contenido Principal -->
        <main class="main-content">
            <header class="topbar">
                <div>
                    <h2 class="page-title">Canciones</h2>
                    <p style="color: #0055a4; font-size: 15px; font-weight: 600; margin-top: 5px;">
                        👋 Bienvenido, Jonatan Claudio
                    </p>
                </div>
                <div class="user-controls">
                    <asp:HyperLink ID="hlLogout" runat="server" NavigateUrl="~/Logout.aspx">Cerrar Sesión</asp:HyperLink>
                </div>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="msg" Font-Bold="true"></asp:Label>

            <!-- Tarjeta para Subir Canción -->
            <div class="card">
                <h3>Subir Nueva Canción</h3>
                <div class="form-row">
                    <div class="form-group">
                        <label>Nombre de la canción:</label>
                        <asp:TextBox ID="txtSongName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ej. Adventure"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Archivo de Audio (MP3):</label>
                        <asp:FileUpload ID="fupSong" runat="server" CssClass="form-control" style="background: white;" />
                    </div>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Agregar a PoliMusic" CssClass="btn-submit" OnClick="btnSave_Click" />
            </div>

            <!-- Tabla estilo Playlist -->
            <div class="card">
                <h3>Mi Playlist</h3>
                <asp:GridView ID="gvSongs" runat="server" AutoGenerateColumns="False" 
                              CssClass="playlist-table" GridLines="None"
                              OnRowCommand="gvSongs_RowCommand" DataKeyNames="ID_SONG">
                    <Columns>
                        <asp:BoundField DataField="SONG_NAME" HeaderText="TÍTULO">
                            <ItemStyle Font-Bold="true" ForeColor="#003366" Font-Size="15px" />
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
        </main>
    </form>
</body>
</html>
