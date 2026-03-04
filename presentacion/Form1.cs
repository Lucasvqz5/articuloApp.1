using dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using presentacion;
using negocio;

namespace presentacion
{
    public partial class frmMainArticulos : Form
    {
        public frmMainArticulos()
        {
            InitializeComponent();
        }

        private void frmMainArticulos_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }

        //METODOS
        public void cargarDatos()
        {
            articuloNegocio negocio = new articuloNegocio();
            List<articulos> listaArticulos = new List<articulos>();
            try
            {
                listaArticulos = negocio.Listar();

                dgvArticulos.DataSource = listaArticulos;
                dgvArticulos.Columns["UrlImagen"].Visible = false;
                dgvArticulos.Columns["Id"].Visible = false;

            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }
        public void cargarImagen(string Url)
        {
            try
            {
                pxbArticulos.Load(Url);
            }
            catch 
            {
                pxbArticulos.Load("https://www.shutterstock.com/image-vector/default-ui-image-placeholder-wireframes-600nw-1037719192.jpg");
            }
        }
    }
}
