using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class dbPrecios
    {
        SqlConnection sql = new SqlConnection(Configuracion.Conexion);

        public int Id;

        #region " Precios "
        public IList<Precios>? Precios(int f_suc)
        {
            sql.Open();
            // Id mínimo y tipos excluidos configurables en appsettings.json: Reglas:Productos
            var reglas = Configuracion.Reglas.Productos;
            SqlCommand cmd = new SqlCommand("", sql);
            cmd.Parameters.AddWithValue("@suc", f_suc);
            cmd.Parameters.AddWithValue("@idMayorA", reglas.PreciosIdMayorA);
            string tiposExcluidos = SqlLista.NotIn(cmd.Parameters, "P.Id_Tipo", "tipo", reglas.PreciosTiposExcluidos!);
            cmd.CommandText = "SELECT P.Id, P.Nombre, P.Id_Tipo, (SELECT dbo.f_Precio(GETDATE(), @suc, P.Id)) Precio " +
                ", (SELECT dbo.f_Precio_fr(GETDATE(), @suc, P.Id)) Precio_Fr " +
                $" FROM Productos P WHERE P.Ver=1 AND P.Id > @idMayorA AND {tiposExcluidos} ORDER BY P.Id_Tipo, P.Id";

            cmd.CommandType = CommandType.Text;

            List<Precios> _Precioss = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _Precioss.Add(new()
                    {
                        Producto = Convert.ToInt32(dr["ID"]),
                        Descripcion = dr["Nombre"].ToString(),
                        Tipo = Convert.ToInt32(dr["Id_Tipo"]),
                        Precio = Convert.ToSingle(dr["Precio"]),
                        Precio_Fr = Convert.ToSingle(dr["Precio_Fr"])
                    });
                }

                dr.Close();
                sql.Close();

                return _Precioss;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Precioss = null;
                return _Precioss;
            }
        }
        
      
        public float Precio_Franquicia(int f_suc, int prod, DateTime? fecha = null)
        {
            fecha = fecha ?? DateTime.Today;
            float precio = 0;

            sql.Open();
            SqlCommand cmd = new SqlCommand("SELECT TOP 1 ISNULL(Precio, 0) FROM Precios_Franquicia WHERE Fecha<=@fecha" +
                $"  AND Id_Productos = @prod AND Id_Sucursales=@suc ORDER BY Fecha DESC", sql);

            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@prod", prod);
            cmd.Parameters.AddWithValue("@suc", f_suc);


            try
            {
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    precio = Convert.ToSingle(result);
                }
            }
            catch (Exception)
            {
                precio = 0;                
            }

            sql.Close();
            return precio;
        }
        #endregion
    }
}
