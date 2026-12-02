using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

using Planilla_WebApi.Services;

namespace Planilla_WebApi.Conexiones
{
    public class dbVentas
    {
        SqlConnection sql = new SqlConnection(Configuracion.Conexion);

        public int Id;

        #region " Ventas "
        public IList<Ventas>? Ventas(int f_suc, DateTime fecha, int tipo = 0)
        {
            SqlCommand cmd = new SqlCommand("", sql);
            cmd.Parameters.AddWithValue("@fecha", fecha.Date);
            cmd.Parameters.AddWithValue("@suc", f_suc);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            // Productos excluidos configurables en appsettings.json: Reglas:Productos:VentasProductosExcluidos
            string excluidos = SqlLista.NotIn(cmd.Parameters, "P.Id", "prod", Configuracion.Reglas.Productos.VentasProductosExcluidos!);
            string cadena = "SELECT P.Id, P.Nombre Descripcion" +
                ", ISNULL((SELECT V.Kilos FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Productos=P.Id), 0) Kilos " +
                ", ISNULL((SELECT V.Cantidad FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Productos=P.Id), 0) cantidad " +
                "FROM Productos P WHERE P.Id_Tipo=@tipo AND P.Ver=1 " +
                $" AND {excluidos} ORDER BY P.Id";
            if (tipo == 0)
            {
                cadena = "SELECT P.Id, P.Nombre Descripcion" +
                ", ISNULL((SELECT V.Kilos FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Productos=P.Id), 0) Kilos " +
                ", ISNULL((SELECT V.Cantidad FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Productos=P.Id), 0) cantidad " +
                "FROM Productos P WHERE P.Ver=1 " +
                " ORDER BY P.Id";
            }

            sql.Open();
            cmd.CommandText = cadena;

            cmd.CommandType = CommandType.Text;

            List<Ventas> _Ventas = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _Ventas.Add(new()
                    {
                        Id_Productos = Convert.ToInt32(dr["Id"]),
                        Descripcion = dr["Descripcion"].ToString(),
                        Tipo = tipo,
                        Cantidad = Convert.ToSingle(dr["cantidad"]),
                        Kilos = Convert.ToSingle(dr["Kilos"])
                    });
                }

                dr.Close();
                sql.Close();

                return _Ventas;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Ventas = null;
                return _Ventas;
            }
        }
        
        public IList<VentasTipo> VentasTipo(int f_suc, DateTime fecha, bool agrupado)
        {
            string cadena = $"SELECT P.Id, P.Nombre Descripcion, P.Id_Tipo Tipo" +
                $", ISNULL((SELECT V.Kilos FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Productos=P.Id), 0) Kilos " +
                $", ISNULL((SELECT V.Cantidad FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Productos=P.Id), 0) Items " +
                $"FROM Productos P WHERE P.Ver=1 " +
                $" ORDER BY P.Id";

            if (agrupado)
            {
                cadena = $"SELECT T.Id Tipo, T.Nombre Descripcion" +
                $", ISNULL((SELECT SUM(V.Kilos) FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Tipo=T.Id), 0) Kilos " +
                $", ISNULL((SELECT SUM(V.Cantidad) FROM vw_Ventas V WHERE V.Fecha=@fecha AND v.Id_Sucursales=@suc AND V.Id_Tipo=T.Id), 0) Items " +
                $" FROM TipoProductos T " +
                $" ORDER BY T.Id";
            }

            sql.Open();
            SqlCommand cmd = new SqlCommand(cadena, sql);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@fecha", fecha.Date);
            cmd.Parameters.AddWithValue("@suc", f_suc);
            List<VentasTipo> _Ventas = new();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if (Convert.ToSingle(dr["kilos"]) == 0 && Convert.ToSingle(dr["Items"]) == 0)
                        continue;
                    _Ventas.Add(new()
                    {
                        Descripcion = dr["Descripcion"].ToString(),
                        Tipo = Convert.ToInt32(dr["Tipo"]),
                        Items = Convert.ToInt16(dr["Items"]),
                        Kilos = Convert.ToSingle(dr["Kilos"])
                    });
                }
                dr.Close();
                sql.Close();
                return _Ventas;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _Ventas = null;
                return _Ventas;
            }
        }
        public void Agregar(Ventas venta)
        {
            sql.Open();
            // primero borrar la venta
            string cadena = "DELETE FROM Ventas WHERE Fecha=@fecha AND Id_Sucursales=@suc AND Id_Productos=@prod";
            SqlCommand cmd = new SqlCommand(cadena, sql);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@fecha", venta.Fecha.Date);
            cmd.Parameters.AddWithValue("@suc", venta.Id_Sucursales);
            cmd.Parameters.AddWithValue("@prod", venta.Id_Productos);
            try
            {
                cmd.ExecuteNonQuery();                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (venta.Kilos > 0)
            {
                // Buscar el precio franquicia
                float pr = 0; 
                dbPrecios dbp = new dbPrecios();
                pr = dbp.Precio_Franquicia(venta.Id_Sucursales, venta.Id_Productos, venta.Fecha);
              
                cadena = "INSERT INTO Ventas " +
                    "(Fecha, Id_Sucursales, Id_Proveedores, Id_Productos, Descripcion, Kilos, cantidad, Costo_Venta, Costo_Compra, Costo_Franquicia) " +
         "VALUES (@Fecha, @Id_Sucursales, @Id_Proveedores, @Id_Productos, @Descripcion, @Kilos, @Cantidad, @Costo_Venta, @Costo_Compra, @Costo_Franquicia)";

                cmd = new SqlCommand(cadena, sql);

                // Agregar parámetros
                cmd.Parameters.AddWithValue("@Fecha", venta.Fecha);
                cmd.Parameters.AddWithValue("@Id_Sucursales", venta.Id_Sucursales);
                cmd.Parameters.AddWithValue("@Id_Proveedores", 69);
                cmd.Parameters.AddWithValue("@Id_Productos", venta.Id_Productos);
                cmd.Parameters.AddWithValue("@Descripcion", venta.Descripcion);
                cmd.Parameters.AddWithValue("@Kilos", venta.Kilos);
                cmd.Parameters.AddWithValue("@Cantidad", venta.Cantidad);
                cmd.Parameters.AddWithValue("@Costo_Venta", 0);
                cmd.Parameters.AddWithValue("@Costo_Compra", 0);
                cmd.Parameters.AddWithValue("@Costo_Franquicia", pr);

                try
                {
                    cmd.ExecuteNonQuery();                    

                    sql.Close();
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
