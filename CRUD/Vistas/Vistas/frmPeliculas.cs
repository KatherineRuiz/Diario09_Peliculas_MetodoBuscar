using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos;

namespace Vistas
{
    public partial class frmPeliculas : Form
    {
        public frmPeliculas()
        {
            InitializeComponent();
        }

        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            MostrarPeliculas();
        }

        private void MostrarPeliculas()
        {
            dgvPeliculas.DataSource = null;
            dgvPeliculas.DataSource = Peliculas.CargarPeliculas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Peliculas p = new Peliculas();
            p.Nombre = txtNombre.Text;
            p.FechaLanzamiento = dtpFecha.Value;
            p.Director = txtDirector.Text;

            //se escribe p. para que los atributos de p sirvan de parametros en el método
            p.InsertarPeliculas();
            MostrarPeliculas();
            txtDirector.Text = "";
            txtNombre.Text = "";
            dtpFecha.Value = DateTime.Now; // Reseteamos la fecha al valor actual
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());

            //Ya que el método para borrar películas se encuentra en la clase Peliculas, creamos un objeto de esta.
            Peliculas p = new Peliculas();
            if (p.EliminarPeliculas(id) == true)
            {
                MessageBox.Show("Registro eliminado satisfactoriamente", "Éxito");
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("Se produjo un error", "Advertencia");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Peliculas p = new Peliculas();

            p.Nombre = txtNombre.Text;
            p.Director = txtDirector.Text;
            p.FechaLanzamiento = dtpFecha.Value;
            p.Id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());

            if (p.ActualizarPeliculas() == true)
            {
                MessageBox.Show("Registro actualizado satisfactoriamente", "Éxito");
                MostrarPeliculas();
                txtDirector.Text = "";
                txtNombre.Text = "";
                dtpFecha.Value = DateTime.Now; 
            }
            else
            {
                MessageBox.Show("Hubo un error", "Advertencia");
            }
        }

        private void dgvPeliculas_DoubleClick(object sender, EventArgs e)
        {
            txtNombre.Text = dgvPeliculas.CurrentRow.Cells[1].Value.ToString();
            txtDirector.Text = dgvPeliculas.CurrentRow.Cells[2].Value.ToString();
            dtpFecha.Value = DateTime.Parse(dgvPeliculas.CurrentRow.Cells[3].Value.ToString());
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvPeliculas.DataSource = null;
                dgvPeliculas.DataSource = Peliculas.Buscar(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
    