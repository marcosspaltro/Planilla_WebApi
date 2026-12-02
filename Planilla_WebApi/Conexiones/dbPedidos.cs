using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class dbPedidos
    {
        SqlConnection sql = new SqlConnection(Configuracion.Conexion);

        public int Id;

        public dbPedidos()
        {

        }
        #region " Pedidos "
        public IList<Pedidos>? Pedidoss(int f_suc)
        {
            DateTime f = DateTime.Today;
            int rd = (int)f.DayOfWeek;

            f = f.AddDays(-rd + 1);

            sql.Open();
            // El producto que muestra el stock sumado y el límite de la suma se configuran en
            // appsettings.json: Reglas:Pedidos. Las columnas del PIVOT son fechas calculadas acá, no datos del usuario.
            string cmdText = "SELECT *" +
                ", IIF(Prod=@prodSumado, ISNULL((SELECT SUM(Kilos) FROM Stock WHERE Id_Sucursales = @suc AND Fecha = @fechaStock AND Id_Productos < @sumaHasta), 0), " +
                " ISNULL((SELECT SUM(Kilos) FROM Stock WHERE Id_Sucursales = @suc AND Fecha = @fechaStock AND Id_Productos = Prod),0)) AS Stock," +
                " ISNULL((SELECT SUM(Kilos) FROM Pedidos WHERE fecha=@hoy AND Suc = @suc AND id_Producto = Prod), 0) As Pedido" +
                " FROM (SELECT Prod, Tipo, Nombre, CONVERT(varchar(10), FECHA, 103) AS Semana, ISNULL( Kilos, 0) AS tKilos  FROM vw_VentaProductos WHERE VerEnPedidos=1 AND Suc=@suc) AS Venta  " +
                $"PIVOT (SUM (tKilos) FOR Semana IN([{f.AddDays(-35).ToString("dd/MM/yyyy")}] ,  [{f.AddDays(-28).ToString("dd/MM/yyyy")}] ,  [{f.AddDays(-21).ToString("dd/MM/yyyy")}] ,  [{f.AddDays(-14).ToString("dd/MM/yyyy")}])) AS VENTAS   ORDER BY Prod";
            SqlCommand cmd = new SqlCommand(cmdText, sql);
            cmd.Parameters.AddWithValue("@suc", f_suc);
            cmd.Parameters.AddWithValue("@fechaStock", f.AddDays(-1));
            cmd.Parameters.AddWithValue("@hoy", DateTime.Today);
            cmd.Parameters.AddWithValue("@prodSumado", Configuracion.Reglas.Pedidos.ProductoStockSumado);
            cmd.Parameters.AddWithValue("@sumaHasta", Configuracion.Reglas.Pedidos.StockSumaHastaProducto);

            cmd.CommandType = CommandType.Text;
            List<Pedidos> _Pedidoss = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _Pedidoss.Add(new()
                    {
                        //Fecha = Convert.ToDateTime(dr["Fecha"].ToString()),
                        //Sucursal = Convert.ToInt32(dr["ID_Sucursales"]),
                        Producto = Convert.ToInt32(dr["Prod"]),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Descripcion = dr["Nombre"].ToString(),
                        Stock = Convert.ToSingle(dr["Stock"]),
                        Pedido = Convert.ToSingle(dr["Pedido"]),
                        Kilos = dr.IsDBNull(6) ? 0 : Convert.ToSingle(dr[f.AddDays(-14).ToString("dd/MM/yyyy")]),
                        Kilos1 = dr.IsDBNull(5) ? 0 : Convert.ToSingle(dr[f.AddDays(-21).ToString("dd/MM/yyyy")]),
                        Kilos2 = dr.IsDBNull(4) ? 0 : Convert.ToSingle(dr[f.AddDays(-28).ToString("dd/MM/yyyy")]),
                        Kilos3 = dr.IsDBNull(3) ? 0 : Convert.ToSingle(dr[f.AddDays(-35).ToString("dd/MM/yyyy")])
                    });
                }

                dr.Close();
                sql.Close();

                return _Pedidoss;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Pedidoss = null;
                return _Pedidoss;
            }
        }

        public IList<Pedidos>? Detalle_Pedidos(int f_suc, int Prod)
        {
            DateTime f = DateTime.Today;
            int rd = (int)f.DayOfWeek;

            f = f.AddDays(-rd + 1);

            sql.Open();
            SqlCommand cmd = new SqlCommand("SELECT Id, Fecha, Kilos FROM Pedidos WHERE Fecha BETWEEN @desde AND @hasta AND Suc = @suc AND Id_Producto = @prod ORDER BY Fecha, Id", sql);
            cmd.Parameters.AddWithValue("@desde", f);
            cmd.Parameters.AddWithValue("@hasta", f.AddDays(6));
            cmd.Parameters.AddWithValue("@suc", f_suc);
            cmd.Parameters.AddWithValue("@prod", Prod);

            cmd.CommandType = CommandType.Text;

            List<Pedidos> _Pedidoss = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _Pedidoss.Add(new()
                    {
                        ID = Convert.ToInt32(dr["ID"]),
                        Fecha = Convert.ToDateTime(dr["Fecha"].ToString()),
                        Kilos = Convert.ToSingle(dr["Kilos"])
                    });
                }

                dr.Close();
                sql.Close();

                return _Pedidoss;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Pedidoss = null;
                return _Pedidoss;
            }
        }

        public void Agregar_registro(int suc, int Id_prod, double Kilos)
        {
            try
            {
                int viejoID = Max_ID("Pedidos");

                string cmdText = "INSERT INTO Pedidos (Fecha, Suc, Id_Producto, Kilos) VALUES ((SELECT CAST(GETDATE() AS DATE)), @suc, @prod, @kilos)";

                SqlCommand command = new SqlCommand(cmdText, sql);
                command.Parameters.AddWithValue("@suc", suc);
                command.Parameters.AddWithValue("@prod", Id_prod);
                command.Parameters.AddWithValue("@kilos", Kilos);
                command.CommandType = CommandType.Text;
                command.Connection = sql;

                if (sql.State == ConnectionState.Closed)
                {
                    sql.Open();
                }

                var d = command.ExecuteNonQuery();

                sql.Close();

                Id = Max_ID("Pedidos");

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

                SqlCommand command = new SqlCommand("DELETE FROM Pedidos WHERE Suc = @suc AND Fecha = (SELECT CAST(GETDATE() AS DATE)) AND Id_Producto = @prod AND id <> " +
                    " (SELECT TOP 1 id FROM Pedidos WHERE Suc = @suc AND Fecha = (SELECT CAST(GETDATE() AS DATE)) AND Id_Producto = @prod ORDER BY Id DESC) ", sql);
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

        public bool BorrarPedido(int id)
        {
            try
            {
                string cmdText = "DELETE FROM Pedidos WHERE Id = @Id";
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

        public bool BorrarPedido(int sucursal, int producto)
        {
            try
            {
                string cmdText = "DELETE FROM Pedidos WHERE Suc = @Suc AND Id_Producto = @Prod AND Fecha = CAST(GETDATE() AS DATE)";
                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@Suc", sucursal);
                command.Parameters.AddWithValue("@Prod", producto);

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

        public int Max_ID(string tabla, string Campo_ID = "Id")
        {
            int d = 0;

            try
            {
                string Cadena = $"SELECT MAX({Campo_ID}) FROM {tabla}";

                SqlCommand cmd = new SqlCommand(Cadena, sql);
                cmd.CommandType = CommandType.Text;

                sql.Open();
                SqlDataAdapter daAdapt = new SqlDataAdapter(cmd);
                d = (int)cmd.ExecuteScalar();

                sql.Close();
            }
            catch (Exception)
            {
            }

            return d;
        }

        // Fecha guardada del registro, o null si no existe. Se usa para que una sucursal
        // no pueda modificar ni borrar registros de días anteriores.
        public DateTime? FechaPedido(int id)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT Fecha FROM Pedidos WHERE Id = @id", sql))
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

