using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace negocio
{
    internal class accesoDatos
    {

        //ATRIBUTOS
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        //PROPIEDAD
        public SqlDataReader Lector
        {
            get { return lector; }
        }

        //CONSTRUCTOR
        public accesoDatos()
        {
            conexion = new SqlConnection("server=.\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true");
            comando = new SqlCommand();
        }

        //METODOS - ACCIONES
        public void setearConsulta(string consulta)
        {   
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta;
        }
        public void leerDatos()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                lector = comando.ExecuteReader();

            }
            catch (Exception ex) 
            {
                throw ex;           
            }
        }


        public void cerrarConexion()
        {
            if(lector != null)
                lector.Close();
            
            conexion.Close();
        }

    }
}
