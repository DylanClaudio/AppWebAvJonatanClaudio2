using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV2
{
    public partial class Song : System.Web.UI.Page
    {
        string strConnString = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[Util.Constants.USER] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadSongs();
            }
        }

        private void LoadSongs()
        {
            DataTable dtSongs = new BLL.Song(strConnString).Read();
            gvSongs.DataSource = dtSongs;
            gvSongs.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;

            if (string.IsNullOrEmpty(txtSongName.Text))
            {
                lblMessage.Text = "¡El nombre de la canción es requerido!";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!fupSong.HasFile)
            {
                lblMessage.Text = "Por favor, selecciona un archivo MP3.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string newFileName = Guid.NewGuid().ToString("N");
            string strFolder = "~/songFiles/";

            FileManagement fileManager = new FileManagement();
            string uploadMessage = fileManager.SaveSongOnServer(fupSong, strFolder, newFileName);

            if (uploadMessage != string.Empty)
            {
                lblMessage.Text = uploadMessage;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            Entities.Song songEntity = new Entities.Song();
            songEntity.SongName = txtSongName.Text;

            // Guardar formato exacto que muestra tu BDD: ~/songFiles/archivo.mp3
            songEntity.SongPath = strFolder + newFileName + Path.GetExtension(fupSong.FileName).ToLower();
            songEntity.Plays = 0; // Inicializar en 0 reproducciones

            int dbResult = new BLL.Song(strConnString).Save(songEntity);

            if (dbResult > 0)
            {
                lblMessage.Text = "¡Canción agregada exitosamente!";
                lblMessage.ForeColor = System.Drawing.Color.MediumSeaGreen;

                txtSongName.Text = string.Empty;
                LoadSongs();
            }
            else
            {
                lblMessage.Text = "Error al intentar guardar la canción en la base de datos.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void gvSongs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteSong")
            {
                int idSong = Convert.ToInt32(e.CommandArgument);
                new BLL.Song(strConnString).Delete(idSong);

                lblMessage.Text = "Canción eliminada correctamente.";
                lblMessage.ForeColor = System.Drawing.Color.MediumSeaGreen;

                LoadSongs();
            }
        }
    }
}