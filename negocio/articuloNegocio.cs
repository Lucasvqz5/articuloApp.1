using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dominio;

namespace negocio
{
    public class articuloNegocio
    {
        public List<articulos> Listar()
        {
            accesoDatos datos = new accesoDatos();
            List<articulos> listaArticulos = new List<articulos>();
            try
            {
                string consulta = "select A.Id, A.Codigo, A.Nombre, A.Descripcion, A.ImagenUrl, A.Precio, C.Descripcion InfoCategoria, C.Id IdCategoria ,M.Descripcion InfoMarca, M.Id IdMarca from ARTICULOS A, CATEGORIAS C, MARCAS M where a.IdCategoria = C.Id and a.IdMarca = M.id";
                datos.setearConsulta(consulta);
                datos.leerDatos();

                while (datos.Lector.Read())
                {

                    articulos art = new articulos();
                    art.Id = (int)datos.Lector["Id"];
                    art.Nombre = (string)datos.Lector["Nombre"];
                    art.Codigo = (string)datos.Lector["Codigo"];
                    art.Descripcion = (string)datos.Lector["Descripcion"];
                    art.Precio = (decimal)datos.Lector["Precio"];
                    art.UrlImagen = (string)datos.Lector["ImagenUrl"];

                    //MARCA
                    art.Marca = new marca();
                    art.Marca.Id = (int)datos.Lector["IdMarca"];
                    art.Marca.Info = (string)datos.Lector["InfoMarca"];

                    //CATEGORIA
                    art.Categoria = new categoria();
                    art.Categoria.Id = (int)datos.Lector["IdCategoria"];
                    art.Categoria.Info = (string)datos.Lector["InfoCategoria"];

                    listaArticulos.Add(art);
                }

                return listaArticulos;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
