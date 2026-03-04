using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio
{
    public class articulos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal  Precio { get; set; }
        public string UrlImagen { get; set; }
        public marca Marca { get; set; }
        public categoria Categoria { get; set; }
        

    }
}
