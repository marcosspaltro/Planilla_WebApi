using Planilla_WebApi.Modelos;
using System.Data;
using System.Data.SqlClient;

namespace Planilla_WebApi.Conexiones
{
    // Resumen por empleado de una sucursal y semana. Usa el procedimiento que ya existe
    // (dbEmpleados.dbo.sp_Retiros), el mismo que usa el programa Retiros de escritorio.
    public class dbResumenRetiros
    {
        readonly string cadenaConexion;

        // Usa la cadena "DefaultConnection" de appsettings.json
        public dbResumenRetiros(string cadenaConexion)
        {
            this.cadenaConexion = cadenaConexion;
        }

        internal IList<Resumen_Retiro> Resumen(int sucursal, DateTime semana)
        {
            var lista = new List<Resumen_Retiro>();
            var dt = new DataTable();

            using (var sql = new SqlConnection(cadenaConexion))
            using (var cmd = sql.CreateCommand())
            {
                // Parámetros en el orden del procedimiento: sucursal, semana (lunes), empleado (0 = todos)
                cmd.CommandText = "EXEC dbEmpleados.dbo.sp_Retiros @suc, @semana, @empleado";
                cmd.Parameters.Add("@suc", SqlDbType.Int).Value = sucursal;
                cmd.Parameters.Add("@semana", SqlDbType.DateTime).Value = semana.Date;
                cmd.Parameters.Add("@empleado", SqlDbType.Int).Value = 0;

                sql.Open();
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            foreach (DataRow r in dt.Rows)
            {
                var fila = new Resumen_Retiro
                {
                    Id = Convert.ToInt32(Valor(r, "Id")),
                    Nombre = r.Table.Columns.Contains("Nombre") ? r["Nombre"].ToString() ?? "" : "",
                    Sueldo = Valor(r, "Sueldo"),
                    Retiro = Valor(r, "Retiro"),
                    Descuentos = Valor(r, "Descuentos"),
                    Saldo_Ant = Valor(r, "Saldo_Ant"),
                    Franco = Valor(r, "Franco"),
                    Ret_Fr = Valor(r, "Ret_Fr"),
                    Aguinaldo = Valor(r, "Aguinaldo"),
                    Retiro_Ag = Valor(r, "Retiro_Ag")
                };
                fila.Saldo = fila.Sueldo - fila.Retiro - fila.Descuentos + fila.Saldo_Ant;
                lista.Add(fila);
            }

            return lista.OrderBy(x => x.Nombre).ToList();
        }

        // Número de la columna, o 0 si no existe o viene vacía
        static double Valor(DataRow r, string columna)
        {
            if (!r.Table.Columns.Contains(columna) || r[columna] == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToDouble(r[columna]);
        }
    }
}
