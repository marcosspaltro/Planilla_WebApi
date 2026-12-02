using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class dbTraslados
    {
        SqlConnection sql = new SqlConnection(Configuracion.Conexion);

        public int Id;

        #region " Traslados "
        public IList<Traslados>? Traslados(int f_sucS, int f_sucE, DateTime fecha, int tipo)
        {
            string cadena = $"SELECT P.Id, P.Nombre Descripcion, ISNULL((SELECT SUM(V.cantidad) FROM vw_Traslados V WHERE V.Fecha=@fecha" +
                $" AND v.Suc_Salida=@sucS AND v.Suc_Entrada=@sucE" +
                $" AND V.Id_Productos=P.Id), 0)  as cantidad" +
                $", ISNULL((SELECT SUM(V.Kilos) as kilos FROM vw_Traslados V WHERE V.Fecha=@fecha" +
                $" AND v.Suc_Salida=@sucS AND v.Suc_Entrada=@sucE" +
                $" AND V.Id_Productos=P.Id), 0) Kilos " +
                $"FROM Productos P WHERE P.Id_Tipo=@tipo AND P.Ver=1 ORDER BY P.Id";

            sql.Open();
            SqlCommand cmd = new SqlCommand(cadena, sql);
            cmd.Parameters.AddWithValue("@fecha", fecha.Date);
            cmd.Parameters.AddWithValue("@sucS", f_sucS);
            cmd.Parameters.AddWithValue("@sucE", f_sucE);
            cmd.Parameters.AddWithValue("@tipo", tipo);

            cmd.CommandType = CommandType.Text;

            List<Traslados> _Traslados = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _Traslados.Add(new()
                    {
                        Id_Productos = Convert.ToInt32(dr["Id"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Id_Tipo = tipo,
                        cantidad = Convert.ToInt32(dr["cantidad"]),
                        Kilos = Convert.ToSingle(dr["Kilos"])
                    });
                }

                dr.Close();
                sql.Close();

                return _Traslados;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Traslados = null;
                return _Traslados;
            }
        }

        public void Agregar(Traslados traslado)
        {
            sql.Open();
            // primero borrar la traslado
            string cadena = "DELETE FROM Traslados WHERE Fecha=@fecha AND Suc_Salida=@sucS AND Suc_Entrada=@sucE AND Id_Productos=@prod";
            SqlCommand cmd = new SqlCommand(cadena, sql);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@fecha", traslado.Fecha.Date);
            cmd.Parameters.AddWithValue("@sucS", traslado.Suc_Salida);
            cmd.Parameters.AddWithValue("@sucE", traslado.Suc_Entrada);
            cmd.Parameters.AddWithValue("@prod", traslado.Id_Productos);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (traslado.Kilos > 0)
            {
                Productos p = new();
                traslado.Descripcion = p.buscar_Descripcion(traslado.Id_Productos);
                
                // Primero buscar los precios de franquicia
                dbPrecios pr = new dbPrecios();
                traslado.Costo_SalidaFR = pr.Precio_Franquicia(traslado.Suc_Salida, traslado.Id_Productos, traslado.Fecha);
                traslado.Costo_EntradaFR = pr.Precio_Franquicia(traslado.Suc_Entrada, traslado.Id_Productos, traslado.Fecha);


                cadena = @"INSERT INTO Traslados (Fecha, Suc_Salida, Suc_Entrada, Id_Productos, Descripcion, cantidad, Kilos, Costo_Salida, Costo_Entrada, Costo_SalidaFR, Costo_EntradaFR) 
                            VALUES(@fecha, @sucS, @sucE, @prod, @desc, @cantidad, @kilos, @costoS, @costoE, @costoSFR, @costoEFR)";
                cmd = new SqlCommand(cadena, sql);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@fecha", traslado.Fecha);
                cmd.Parameters.AddWithValue("@sucS", traslado.Suc_Salida);
                cmd.Parameters.AddWithValue("@sucE", traslado.Suc_Entrada);
                cmd.Parameters.AddWithValue("@prod", traslado.Id_Productos);
                cmd.Parameters.AddWithValue("@desc", traslado.Descripcion);
                cmd.Parameters.AddWithValue("@cantidad", traslado.cantidad);
                cmd.Parameters.AddWithValue("@kilos", traslado.Kilos);
                cmd.Parameters.AddWithValue("@costoS", traslado.Costo_Salida);
                cmd.Parameters.AddWithValue("@costoE", traslado.Costo_Entrada);
                cmd.Parameters.AddWithValue("@costoSFR", traslado.Costo_SalidaFR);
                cmd.Parameters.AddWithValue("@costoEFR", traslado.Costo_EntradaFR);

                try
                {
                    cmd.ExecuteNonQuery();
                    sql.Close();
                    formulas formulas = new();
                    Id = formulas.Max_ID("Traslados");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        #endregion
    }
}
