using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    internal class dbFranquicia
    {
        SqlConnection sql = new SqlConnection(Configuracion.Conexion);
        SqlConnection sql2 = new SqlConnection(Configuracion.Conexion);
        internal IList<Principal> Principal(DateTime fecha, int sucursal)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand($"SELECT * FROM Franquicia ORDER BY id", sql);

            cmd.CommandType = CommandType.Text;

            List<Principal> _Principal = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                sql2.Open();

                while (dr.Read())
                {
                    _Principal.Add(new()
                    {
                        id = Convert.ToInt32(dr["id"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Funcion = dr["Funcion"].ToString(),
                        Link = dr["Link"].ToString(),
                        Suma = Convert.ToBoolean(dr["Suma"]),
                        Gasto = Convert.ToBoolean(dr["Gasto"])
                    });

                    if (_Principal[^1].Funcion != "" && _Principal[^1].Funcion != null)
                    {
                        // El nombre de la función viene de la tabla Franquicia; sucursal y fecha van como parámetros
                        SqlCommand cmdValor = new SqlCommand($"SELECT dbo.{_Principal[^1].Funcion} (@suc, @fecha)", sql2);
                        cmdValor.CommandType = CommandType.Text;
                        cmdValor.Parameters.AddWithValue("@suc", sucursal);
                        cmdValor.Parameters.AddWithValue("@fecha", fecha.Date);
                        _Principal[^1].Valor = Convert.ToSingle(cmdValor.ExecuteScalar());
                        if (_Principal[^1].Suma == false)
                        {
                            _Principal[^1].Valor = _Principal[^1].Valor * -1;
                        }
                    }
                }

                dr.Close();

                sql.Close();
                sql2.Close();

                return _Principal;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Principal = null;
                return _Principal;
            }
        }

        internal IList<frCarne> Carne(DateTime fecha, int sucursal, bool semana = true)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frCarne", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Semana", semana);

            List<frCarne> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Producto = dr["Producto"].ToString(),
                        Costo = Convert.ToSingle(dr["Costo"]),
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Total = Convert.ToSingle(dr["Total"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<frMercaderiaSemana> MercaderiaSemana(DateTime fecha, int sucursal)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frMercaderia", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Resumen", 1);

            List<frMercaderiaSemana> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Items = Convert.ToInt32(dr["Items"]),
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Total = Convert.ToSingle(dr["Total"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<frMercaderiaSemana> MercaderiaDia(DateTime fecha, int sucursal, int tipo, bool semana = true, bool ceros = true)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frMercaderia", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Resumen", 0);
            cmd.Parameters.AddWithValue("@Tipo", tipo);
            cmd.Parameters.AddWithValue("@Semana", semana);
            cmd.Parameters.AddWithValue("@Ceros", ceros);

            List<frMercaderiaSemana> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        ID = Convert.ToInt32(dr["ID"]),
                        ID_Producto = Convert.ToInt32(dr["ID_Producto"]),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Descripcion = dr["Producto"].ToString(),
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Costo = Convert.ToSingle(dr["Costo"]),
                        Total = Convert.ToSingle(dr["Total"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<frMercaderiaSemana> GastosSemana(DateTime fecha, int sucursal, bool dia = false)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frGastos", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Dia", dia);

            List<frMercaderiaSemana> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Tipo = Convert.ToInt32(dr["Id_Tipo"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Items = 0,
                        Kilos = 0,
                        Total = Convert.ToSingle(dr["Importe"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<frMercaderiaSemana> DescartesSemana(DateTime fecha, int sucursal)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frDescartes", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);


            List<frMercaderiaSemana> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Items = 0,
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Costo = Convert.ToSingle(dr["Costo"]),
                        Total = Convert.ToSingle(dr["Total"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<Traslados> TrasladosSemana(DateTime fecha, int sucursal, bool salida = true)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frTraslados", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Salida", salida);


            List<Traslados> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Id_Tipo = Convert.ToInt32(dr["Tipo"]),
                        Nombre_Entrada = dr[3].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Costo_Salida = Convert.ToSingle(dr["Costo"]),
                        Total_Salida = Convert.ToSingle(dr["Total"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }
        internal IList<Traslados> TrasladosDia(DateTime fecha, int sucursal, bool salida = true)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frTraslados", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Salida", salida);
            cmd.Parameters.AddWithValue("@dia", true);


            List<Traslados> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Id_Tipo = Convert.ToInt32(dr["Tipo"]),
                        Nombre_Entrada = dr[3].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Costo_Salida = Convert.ToSingle(dr["Costo"]),
                        Total_Salida = Convert.ToSingle(dr["Total"])
                    });


                }

                dr.Close();

                sql.Close();

                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<frGastosOficina> GastosOficina(DateTime fecha, int sucursal, bool dia = false)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frGastosOficina", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Dia", dia);

            List<frGastosOficina> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Descripcion = dr["Descripcion"].ToString(),
                        Importe = Convert.ToSingle(dr["Importe"])
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<frGastosOficina> EfectivosSemana(DateTime fecha, int sucursal)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frEfectivos", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);

            List<frGastosOficina> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Descripcion = dr["Descripcion"].ToString(),
                        Importe = Convert.ToSingle(dr["Importe"])
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        public int AgregarEfectivo(Efectivo efectivo)
        {
            try
            {
                string cmdText = $"INSERT INTO Fecha_Entregas (Fecha, Suc, Importe) " +
                                 $"VALUES (@Fecha, @Suc, @Importe); " +
                                 "SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@Suc", efectivo.Sucursal);
                command.Parameters.AddWithValue("@Fecha", efectivo.Fecha);
                command.Parameters.AddWithValue("@Importe", efectivo.Importe);

                command.Connection = sql;
                sql.Open();
                var id = command.ExecuteScalar();
                sql.Close();

                return Convert.ToInt32(id);
            }
            catch (Exception e)
            {

                if (sql.State == System.Data.ConnectionState.Open)
                    sql.Close();
                return 0;
            }
        }

        internal IList<frTarjetas> TarjetasSemana(DateTime fecha, int sucursal, bool agrupar)
        {
            // devuelve el total de tarjetas por dia, agrupando por descripcion
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frTarjetas", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@Agrupar", agrupar);
            List<frTarjetas> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Descripcion = dr["Nombre"].ToString(),
                        Importe = Convert.ToSingle(dr["Importe"])
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<Stock> Stock(DateTime fecha, int sucursal)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("sp_frStock", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@Suc", sucursal);

            List<Modelos.Stock> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Producto = Convert.ToInt32(dr["Producto"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Kilos = Convert.ToSingle(dr["Kilos"]),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Precio = Convert.ToSingle(dr["Precio"])
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        //Listado de Tipo_Entrega
        internal IList<Tipo_Entrega> TiposEntregas()
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM [dbGastos].[dbo].[Tipo_Cuentas]", sql);
            cmd.CommandType = CommandType.Text;
            List<Tipo_Entrega> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        ID = Convert.ToInt32(dr["Id"]),
                        Nombre = dr["Nombre"].ToString()
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        // Listado de Entregas por fecha y sucursal
        internal IList<Entrega> Entregas(DateTime fecha, int sucursal, int tipo)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("dbGastos.dbo.sp_frEntregas", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@S", sucursal);
            cmd.Parameters.AddWithValue("@T", tipo);

            List<Entrega> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        ID = Convert.ToInt32(dr["ID"]),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Sucursal = Convert.ToInt32(dr["Suc"]),
                        Tipo = Convert.ToInt16(dr["Tipo"]),
                        Descripcion = dr["Nombre"].ToString(),
                        Importe = Convert.ToSingle(dr["Importe"]),
                        Aprobado = Convert.ToBoolean(dr["Aprobado"])
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal IList<Entrega> Entregas_semana(DateTime fecha, int sucursal)
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand("dbGastos.dbo.sp_frEntregas_Semana", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", fecha);
            cmd.Parameters.AddWithValue("@S", sucursal);
            List<Entrega> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        ID = 0,
                        Fecha = Convert.ToDateTime(dr["Fecha"]),
                        Cantidad = Convert.ToInt32(dr["Cantidad"]),
                        Sucursal = sucursal,
                        Tipo = Convert.ToInt16(dr["Tipo"]),
                        Descripcion = dr["Nombre"].ToString(),
                        Importe = Convert.ToSingle(dr["Importe"])                        
                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        internal int Nueva_Entrega(Entrega entrega)
        {
            // Agrega una nueva entrega y devuelve el ID generado
            try
            {
                string cmdText = $"INSERT INTO [dbGastos].[dbo].[Entregas_Franquicia] (Fecha, Suc, Tipo, Importe) " +
                                 $"VALUES (@Fecha, @Suc, @Tipo, @Importe); " +
                                 "SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@Fecha", entrega.Fecha);
                command.Parameters.AddWithValue("@Suc", entrega.Sucursal);
                command.Parameters.AddWithValue("@Tipo", entrega.Tipo);                
                command.Parameters.AddWithValue("@Importe", entrega.Importe);                
                command.Connection = sql;
                sql.Open();
                var id = command.ExecuteScalar();
                sql.Close();
                return Convert.ToInt32(id);
            }
            catch (Exception e)
            {
                if (sql.State == System.Data.ConnectionState.Open)
                    sql.Close();
                return 0;
            }
        }

        // Fecha guardada de una entrega de franquicia, o null si no existe
        internal DateTime? FechaEntrega(int id)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT Fecha FROM [dbGastos].[dbo].[Entregas_Franquicia] WHERE ID = @ID", sql))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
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

        internal bool Eliminar_Entrega(int id)
        {
            // Elimina una entrega por ID
            try
            {
                string cmdText = $"DELETE FROM [dbGastos].[dbo].[Entregas_Franquicia] WHERE ID = @ID";
                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@ID", id);
                command.Connection = sql;
                sql.Open();
                int rowsAffected = command.ExecuteNonQuery();
                sql.Close();
                return rowsAffected > 0;
            }
            catch (Exception e)
            {
                if (sql.State == System.Data.ConnectionState.Open)
                    sql.Close();
                return false;
            }
        }

        internal bool Actualizar_Entrega(int id, float importe)
        {
            // Actualiza una entrega por ID
            try
            {
                string cmdText = $"UPDATE [dbGastos].[dbo].[Entregas_Franquicia] SET Importe = @Importe WHERE ID = @ID";
                SqlCommand command = new SqlCommand(cmdText, sql);
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@ID", id);
                command.Parameters.AddWithValue("@Importe", importe);
                command.Connection = sql;
                sql.Open();
                int rowsAffected = command.ExecuteNonQuery();
                sql.Close();
                return rowsAffected > 0;
            }
            catch (Exception e)
            {
                if (sql.State == System.Data.ConnectionState.Open)
                    sql.Close();
                return false;
            }
        }

        internal IList<CuentaCorriente> CuentaCorriente(int suc, DateTime semana)
        {
            // Consulta el sp_CCTE_Franquicia con la sucursal y semana indicada, devuelve una lista de movimientos de cuenta corriente
            sql.Open();
            SqlCommand cmd = new SqlCommand("dbGastos.dbo.sp_CCTE_Franquicia", sql);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@F", semana);
            cmd.Parameters.AddWithValue("@S", suc);
            List<CuentaCorriente> _Datos = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _Datos.Add(new()
                    {
                        ID = Convert.ToInt32(dr["ID"]),
                        Fecha = Convert.ToDateTime(dr["Fecha"]),                                                                        
                        Descripcion = dr["Descripcion"].ToString(),
                        Importe = Convert.ToSingle(dr["Importe"]),
                        Entrada = Convert.ToBoolean(dr["Entrada"]),
                        Tipo = Convert.ToInt16(dr["Tipo"])

                    });
                }
                dr.Close();
                sql.Close();
                return _Datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Datos = null;
                return _Datos;
            }
        }

        // Ejecuta una consulta que devuelve un solo número; 0 si no hay resultado
        private float Escalar(string consulta, Action<SqlParameterCollection> parametros)
        {
            return Escalar(p => { parametros(p); return consulta; });
        }

        // Variante para consultas que dependen de los parámetros (listas IN configurables)
        private float Escalar(Func<SqlParameterCollection, string> armar)
        {
            float valor = 0;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = sql;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = armar(cmd.Parameters);
                sql.Open();
                try
                {
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        valor = Convert.ToSingle(result);
                    }
                }
                finally
                {
                    sql.Close();
                }
            }
            return valor;
        }

        // Semana de lunes a domingo: @desde = lunes, @hasta = domingo (sin hora)
        private static void Semana(SqlParameterCollection p, DateTime fecha, int sucursal)
        {
            p.AddWithValue("@desde", fecha.Date);
            p.AddWithValue("@hasta", fecha.Date.AddDays(6));
            p.AddWithValue("@suc", sucursal);
        }

        internal float valor_Franquicia(DateTime fecha, int sucursal)
        {
            return Escalar("SELECT TOP 1 isnull(importe, 0) FROM valor_franquicia WHERE Fecha<=@fecha AND id_sucursal=@suc ORDER BY Fecha DESC",
                p => { p.AddWithValue("@fecha", fecha.Date); p.AddWithValue("@suc", sucursal); });
        }

        internal float valor_Impuestos(DateTime fecha, int sucursal)
        {
            return Escalar("SELECT SUM(isnull(importe, 0)) FROM valor_impuestos WHERE Fecha BETWEEN @desde AND @hasta AND id_sucursal=@suc",
                p => Semana(p, fecha, sucursal));
        }

        internal float valor_Gastos(DateTime fecha, int sucursal)
        {
            return Escalar("SELECT SUM(isnull(importe, 0)) FROM valor_gasto WHERE Fecha BETWEEN @desde AND @hasta AND id_sucursal=@suc",
                p => Semana(p, fecha, sucursal));
        }

        internal float valor_GastosLocal(DateTime fecha, int sucursal)
        {
            return Escalar("SELECT SUM(isnull(importe, 0)) FROM Gastos_Sucursales WHERE Fecha BETWEEN @desde AND @hasta AND id_sucursales=@suc",
                p => Semana(p, fecha, sucursal));
        }

        internal float valor_CargasSociales(DateTime fecha, int sucursal)
        {
            return Escalar("SELECT SUM(isnull(importe, 0)) FROM valor_cargassociales WHERE Fecha BETWEEN @desde AND @hasta AND id_sucursal=@suc",
                p => Semana(p, fecha, sucursal));
        }

        internal float valor_Insumos(DateTime fecha, int sucursal)
        {
            // Tipos de producto configurables en appsettings.json: Reglas:Franquicia:InsumosTiposProducto
            return Escalar(p =>
            {
                Semana(p, fecha, sucursal);
                string tipos = SqlLista.In(p, "S.Id_Tipo", "tipo", Configuracion.Reglas.Franquicia.InsumosTiposProducto!);
                return $"SELECT SUM(ISNULL(S.Costo_Franquicia*Kilos, 0)) FROM vw_Ventas S WHERE S.Fecha BETWEEN @desde AND @hasta AND id_sucursales=@suc AND {tipos}";
            });
        }

        internal float valor_Sueldos(DateTime fecha, int sucursal)
        {
            // Tipos de retiro excluidos y hora de cierre configurables en appsettings.json:
            // Reglas:Franquicia:SueldosTiposRetiroExcluidos y Reglas:Franquicia:SueldosHoraCierreSemana
            var reglas = Configuracion.Reglas.Franquicia;
            return Escalar(p =>
            {
                p.AddWithValue("@suc", sucursal);
                p.AddWithValue("@desde", fecha.Date);
                p.AddWithValue("@horaCierre", reglas.SueldosHoraCierreSemana);
                string excluidos = SqlLista.NotIn(p, "S.Tipo", "tipo", reglas.SueldosTiposRetiroExcluidos!);
                return $"SELECT SUM(ISNULL(Importe, 0)) FROM dbEmpleados.dbo.Retiros S WHERE {excluidos} AND S.Suc=@suc AND S.Semana BETWEEN @desde AND DATEADD(HOUR, @horaCierre, DATEADD(D, 6, @desde))";
            });
        }

        internal float reintegro_Sueldos(DateTime fecha, int sucursal)
        {
            return Escalar("SELECT SUM(isnull(-importe, 0)) FROM valor_devolucionempleado WHERE Fecha BETWEEN @desde AND @hasta AND id_sucursal=@suc",
                p => Semana(p, fecha, sucursal));
        }
    }
}