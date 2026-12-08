using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityLayer.ProdAlquiler;
using BLL.ProdAlquiler;

namespace WebApp.ProdAlquiler
{
    public partial class Default : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["ProdAlquilerConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrid();
            }
        }

        private void CargarGrid()
        {
            PropiedadBLL bll = new PropiedadBLL(connString);
            gvPropiedades.DataSource = bll.Read();
            gvPropiedades.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Propiedad p = new Propiedad();
                p.Direccion = txtDireccion.Text.Trim();
                p.TipoPropiedad = txtTipo.Text.Trim();
                p.NumeroHabitaciones = Convert.ToInt32(txtHabitaciones.Text.Trim());
                p.PrecioMensual = Convert.ToDecimal(txtPrecio.Text.Trim());
                p.Disponible = txtDisponible.Text.Trim().ToLower();

                PropiedadBLL bll = new PropiedadBLL(connString);

                if (string.IsNullOrEmpty(hfId.Value))
                {
                    // CREATE
                    bll.Save(p);
                    lblMensaje.Text = "Propiedad registrada exitosamente.";
                }
                else
                {
                    // UPDATE
                    p.Id = Convert.ToInt32(hfId.Value);
                    bll.Update(p);
                    lblMensaje.Text = "Propiedad actualizada exitosamente.";
                    hfId.Value = string.Empty;
                }

                LimpiarCampos();
                CargarGrid();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void gvPropiedades_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            PropiedadBLL bll = new PropiedadBLL(connString);

            if (e.CommandName == "Eliminar")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                bll.Delete(id);
                lblMensaje.Text = "Propiedad eliminada correctamente.";
                CargarGrid();
            }
            else if (e.CommandName == "Editar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvPropiedades.Rows[index];

                hfId.Value = gvPropiedades.DataKeys[index].Value.ToString();
                txtDireccion.Text = row.Cells[1].Text;
                txtTipo.Text = row.Cells[2].Text;
                txtHabitaciones.Text = row.Cells[3].Text;
                txtPrecio.Text = row.Cells[4].Text;
                txtDisponible.Text = row.Cells[5].Text;

                lblMensaje.Text = "Modifique los datos y presione Registrar/Guardar para actualizar.";
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            hfId.Value = string.Empty;
            txtDireccion.Text = string.Empty;
            txtTipo.Text = string.Empty;
            txtHabitaciones.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtDisponible.Text = string.Empty;
            lblMensaje.Text = string.Empty;
        }
    }
}