using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class Productos
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }


        public string buscar_Descripcion(int id = 0)
        {
            if (id == 0) id = Id;

            SqlConnection sql = new SqlConnection(Configuracion.Conexion);
            
            sql.Open();


            // Buscar el nombre según el id pasado y asignarlo

            try
            {
                string Cadena = "SELECT TOP 1 ISNULL(Nombre, '') FROM Productos WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(Cadena, sql);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.CommandType = CommandType.Text;
                                
                SqlDataAdapter daAdapt = new SqlDataAdapter(cmd);
                Descripcion = cmd.ExecuteScalar().ToString();

                sql.Close();

                return Descripcion;
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
