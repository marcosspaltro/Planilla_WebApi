using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class dbGastosSucursal
    {

        SqlConnection sql = new SqlConnection(Configuracion.Conexion);

        public int Id;

        public dbGastosSucursal()
        {

        }
        #region " Gastos "
        public IList<gastosSucursales>? Gastos(int f_suc)
        {
            DateTime f = DateTime.Today;
            
            sql.Open();
            SqlCommand cmd = new SqlCommand("SELECT Id, Id_Tipo Tipo, Descripcion, Importe FROM Gastos_Sucursales WHERE Fecha=@fecha AND ID_Sucursales=@suc ORDER BY Id", sql);
            cmd.Parameters.AddWithValue("@fecha", f);
            cmd.Parameters.AddWithValue("@suc", f_suc);
            
            cmd.CommandType = CommandType.Text;

            List<gastosSucursales> _Gastos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _Gastos.Add(new()
                    {
                        Id = Convert.ToInt32(dr["ID"]),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Monto = Convert.ToSingle(dr["Importe"])
                    });
                }

                dr.Close();
                sql.Close();

                return _Gastos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Gastos = null;
                return _Gastos;
            }
        }

        public int AgregarGasto(gastosSucursales gasto)
        {
            try
            {
                string cmdText = $"INSERT INTO Gastos_Sucursales (ID_Sucursales, Fecha, Id_Tipo, Descripcion, Importe) " +
                                 $"VALUES (@Id_Sucursales, @Fecha, @Tipo, @Descripcion, @Monto); " +
                                 "SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@Id_Sucursales", gasto.Id_Sucursales);
                command.Parameters.AddWithValue("@Fecha", gasto.Fecha);
                command.Parameters.AddWithValue("@Tipo", gasto.Tipo);
                command.Parameters.AddWithValue("@Descripcion", gasto.Descripcion);
                command.Parameters.AddWithValue("@Monto", gasto.Monto);

                command.Connection = sql;
                sql.Open();
                var id = command.ExecuteScalar();
                sql.Close();

                return Convert.ToInt32(id);
            }
            catch (Exception e)
            {
                escribirLog(e.Message);
                if (sql.State == System.Data.ConnectionState.Open)
                    sql.Close();
                return 0;
            }
        }

        public bool BorrarGasto(int id)
        {
            try
            {
                string cmdText = "DELETE FROM Gastos_Sucursales WHERE Id = @Id";
                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@Id", id);

                command.Connection = sql;
                sql.Open();
                int rowsAffected = command.ExecuteNonQuery();
                sql.Close();

                return rowsAffected > 0;
            }
            catch (Exception e)
            {
                escribirLog(e.Message);
                if (sql.State == System.Data.ConnectionState.Open)
                    sql.Close();
                return false;
            }
        }

        public void Agregar_registro(int suc, int Id_prod, double Kilos)
        {
            string nfecha = "DATEADD(DAY, -1, (SELECT MAX(Semana) FROM Semanas))";


            try
            {
                formulas f = new formulas();
                int viejoID = f.Max_ID("Stock");

                // Buscar el precio franquicia
                float pr = 0;
                dbPrecios dbp = new dbPrecios();
                pr = dbp.Precio_Franquicia(suc, Id_prod, DateTime.Now);

                string cmdText = "INSERT INTO Stock (Fecha, Id_Sucursales, Id_Productos, Descripcion, Costo, Kilos, Costo_Franquicia) " +
                                        $"VALUES({nfecha}, @suc, @prod, (SELECT TOP 1 Nombre FROM Productos WHERE Id = @prod), " +
                                        "(SELECT TOP 1 Precio FROM Precios_Sucursales WHERE Id_Sucursales = @suc AND Id_Productos = @prod" +
                                        $" AND Fecha <= {nfecha} ORDER BY Fecha DESC)" +
                                        ", @kilos, @costoFr)";

                SqlCommand command = new SqlCommand(cmdText, sql);
                command.Parameters.AddWithValue("@suc", suc);
                command.Parameters.AddWithValue("@prod", Id_prod);
                command.Parameters.AddWithValue("@kilos", Math.Round(Kilos, 3));
                command.Parameters.AddWithValue("@costoFr", (double)(decimal)pr);
                command.CommandType = CommandType.Text;
                command.Connection = sql;
                sql.Open();

                var d = command.ExecuteNonQuery();

                sql.Close();

                Id = f.Max_ID("Stock");

                // Si es igual es que no se agrego
                if (viejoID == Id)
                {
                    escribirLog("no se agrego");
                    Id = 0;
                }
                else
                {
                    escribirLog($"Suc: {suc}, Prod: {Id_prod}, Kilos: {Kilos:N2}");
                }
            }
            catch (Exception e)
            {
                escribirLog(e.Message);
            }

            try
            {

                SqlCommand command = new SqlCommand($"DELETE FROM Stock WHERE Id_Sucursales = @suc AND Fecha = {nfecha} AND Id_Productos = @prod AND id <> " +
                    $" (SELECT TOP 1 id FROM Stock WHERE Id_Sucursales = @suc AND Fecha = {nfecha} AND Id_Productos = @prod ORDER BY Id DESC) ", sql);
                command.Parameters.AddWithValue("@suc", suc);
                command.Parameters.AddWithValue("@prod", Id_prod);
                command.CommandType = CommandType.Text;
                command.Connection = sql;
                sql.Open();

                var d = command.ExecuteNonQuery();

                sql.Close();
            }
            catch (Exception e)
            {
                escribirLog(e.Message);
            }

        }
        internal IList<tipoGastosSucursales> TiposGastos()
        {
            
            SqlCommand cmd = new SqlCommand("SELECT Id, Nombre FROM GastosSucursales_Tipos WHERE LTRIM(Nombre)<>'' ORDER BY Nombre", sql);
            cmd.CommandType = CommandType.Text;
            cmd.Connection = sql;
            sql.Open();
            
            List<tipoGastosSucursales> _Tipos = new List<tipoGastosSucursales>();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Tipos.Add(new tipoGastosSucursales()
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Descripcion = dr["Nombre"].ToString(),
                        
                    });
                }
                dr.Close();
                sql.Close();
                return _Tipos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Tipos = null;
                return _Tipos;
                
            }



        }

        #endregion

        public void escribirLog(string e)
        {
            string s = $"{DateTime.Today.ToString("MM/dd/yyy")} {DateTime.Now:HH:mm}";

            // El log nunca tiene que tirar una excepción: si fallaba (por ejemplo un mensaje
            // con comillas o la conexión todavía abierta) la API devolvía un 500 sin CORS y
            // la web lo veía como "no se pudo llegar al servidor".
            try
            {
                using SqlCommand command = new SqlCommand("INSERT INTO logApi (fecha, texto) VALUES(@fecha, @texto)", sql);
                command.Parameters.AddWithValue("@fecha", s);
                command.Parameters.AddWithValue("@texto", e ?? "");
                if (sql.State != ConnectionState.Open) sql.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo escribir el log: " + ex.Message + " / " + e);
            }
            finally
            {
                if (sql.State == ConnectionState.Open) sql.Close();
            }

        }

        // Fecha guardada del registro, o null si no existe. Se usa para que una sucursal
        // no pueda modificar ni borrar registros de días anteriores.
        public DateTime? FechaGasto(int id)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT Fecha FROM Gastos_Sucursales WHERE Id = @id", sql))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    sql.Open();
                    var valor = cmd.ExecuteScalar();
                    sql.Close();
                    return valor == null || valor == DBNull.Value ? null : Convert.ToDateTime(valor);
                }
            }
            finally
            {
                if (sql.State == ConnectionState.Open)
                    sql.Close();
            }
        }
    }
}
