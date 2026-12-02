using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class dbSebero
    {
        SqlConnection sql = new SqlConnection(Configuracion.Conexion);

        public int Id;
        public IList<Sebero> Sebo(int suc, DateTime fecha)
        {
            //string cadena = $"SELECT S.Id_Productos, S.Descripcion, S.Kilos FROM vw_CargaSebo S WHERE S.Id_Sucursales={suc} AND S.Fecha='{fecha:MM/dd/yy}'";
            // Productos de sebo configurables en appsettings.json: Reglas:Sebo:Productos
            SqlCommand cmd = new SqlCommand("", sql);
            cmd.Parameters.AddWithValue("@fecha", fecha.Date);
            cmd.Parameters.AddWithValue("@suc", suc);
            string productos = SqlLista.In(cmd.Parameters, "S.Id", "prod", Configuracion.Reglas.Sebo.Productos!);
            cmd.CommandText = "SELECT S.Id Id_Productos, S.Nombre Descripcion, ISNULL((" +
                "SELECT SUM(SB.Kilos) FROM CargaSebo SB WHERE SB.Fecha=@fecha AND SB.Id_Sucursales=@suc AND SB.Id_Productos=S.Id" +
                $"), 0) Kilos FROM Productos S WHERE {productos}";
            sql.Open();

            cmd.CommandType = System.Data.CommandType.Text;
            
            List<Sebero> _Sebero = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Sebero.Add(new()
                    {
                        Id_Productos = Convert.ToInt32(dr["Id_Productos"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Kilos = Convert.ToSingle(dr["Kilos"])
                    });
                }

                dr.Close();
                sql.Close();
                return _Sebero;
            }
            catch (Exception er)
            {
                Console.WriteLine(er.Message);
                return null;
            }            
        }

        public void Agregar(Sebero sebero)
        {
            sql.Open();
            // primero borrar 
            string cadena = "DELETE FROM CargaSebo WHERE Fecha=@fecha AND Id_Sucursales=@suc AND Id_Productos=@prod";
            SqlCommand cmd = new SqlCommand(cadena, sql);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@fecha", sebero.Fecha.Date);
            cmd.Parameters.AddWithValue("@suc", sebero.Id_Sucursales);
            cmd.Parameters.AddWithValue("@prod", sebero.Id_Productos);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (sebero.Kilos > 0)
            {
                // Sebero configurable en appsettings.json: Reglas:Sebo:IdSebero
                cadena = "INSERT INTO CargaSebo (Fecha, Id_Seberos, Id_Sucursales, Id_Productos, Kilos, Costo) " +
                        "VALUES (@fecha, @sebero, @suc, @prod, @kilos, 0)";
                cmd = new SqlCommand(cadena, sql);
                cmd.Parameters.AddWithValue("@fecha", sebero.Fecha.Date);
                cmd.Parameters.AddWithValue("@sebero", Configuracion.Reglas.Sebo.IdSebero);
                cmd.Parameters.AddWithValue("@suc", sebero.Id_Sucursales);
                cmd.Parameters.AddWithValue("@prod", sebero.Id_Productos);
                cmd.Parameters.AddWithValue("@kilos", Math.Round(sebero.Kilos, 3));
                try
                {
                    cmd.ExecuteNonQuery();
                    sql.Close();
                    formulas formulas = new();
                    Id = formulas.Max_ID("CargaSebo");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}