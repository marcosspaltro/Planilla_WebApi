using Planilla_WebApi.Services;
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

            var reglas = Configuracion.Reglas.Empleados;
            foreach (DataRow r in dt.Rows)
            {
                lista.Add(new Resumen_Retiro
                {
                    Id = Convert.ToInt32(Valor(r, "Id")),
                    Nombre = r.Table.Columns.Contains("Nombre") ? r["Nombre"].ToString() ?? "" : "",
                    // El procedimiento trae el sueldo mensual; cobran por semana:
                    // semanal = mensual * DiasSemana / DiasMes (Reglas:Empleados:ResumenSueldoDiasSemana / ResumenSueldoDiasMes)
                    Sueldo = Math.Round(Valor(r, "Sueldo") * reglas.ResumenSueldoDiasSemana / reglas.ResumenSueldoDiasMes),
                    Descuentos = Valor(r, "Descuentos"),
                    Saldo_Ant = Valor(r, "Saldo_Ant"),
                    // Franco = valor del día = sueldo mensual / DiasMes (el procedimiento lo divide por 7)
                    Franco = Math.Round(Valor(r, "Sueldo") / reglas.ResumenSueldoDiasMes),
                    Ret_Fr = Valor(r, "Ret_Fr"),
                    Aguinaldo = Valor(r, "Aguinaldo"),
                    Retiro_Ag = Valor(r, "Retiro_Ag")
                });
            }

            // "Retiro" = solo los retiros de sueldo de la semana en la sucursal (Reglas:Empleados:ResumenTiposSueldo).
            // Franco, feriado trabajado, bono, etc. son "Extras": se muestran aparte y no entran en el saldo.
            // Aguinaldo y vacaciones (ResumenTiposNoRetiro) y descuentos (ResumenTiposDescuento, ya están
            // en la columna Descuentos) no van en ninguno de los dos.
            // Aparecen también empleados que retiraron en la sucursal aunque el procedimiento no los traiga.
            foreach (var (empleado, nombre, retiro, extras) in RetirosSemana(sucursal, semana))
            {
                var fila = lista.FirstOrDefault(x => x.Id == empleado);
                if (fila == null)
                {
                    fila = new Resumen_Retiro { Id = empleado, Nombre = nombre };
                    lista.Add(fila);
                }
                fila.Retiro = retiro;
                fila.Extras = extras;
            }

            foreach (var fila in lista)
            {
                // Sueldo semanal - retiros de sueldo - Descuentos + Saldo_Ant (los extras no cuentan)
                fila.Saldo = fila.Sueldo - fila.Retiro - fila.Descuentos + fila.Saldo_Ant;
            }

            return lista.OrderBy(x => x.Nombre).ToList();
        }

        // Por empleado: total de retiros de sueldo y total de extras de la semana
        private List<(int Empleado, string Nombre, double Retiro, double Extras)> RetirosSemana(int sucursal, DateTime semana)
        {
            var lista = new List<(int, string, double, double)>();
            var reglas = Configuracion.Reglas.Empleados;

            using var sql = new SqlConnection(cadenaConexion);
            using var cmd = sql.CreateCommand();
            string sueldo = SqlLista.In(cmd.Parameters, "Tipo", "sueldo", reglas.ResumenTiposSueldo!);
            string excluidos = SqlLista.NotIn(cmd.Parameters, "Tipo", "tipo",
                reglas.ResumenTiposNoRetiro!.Concat(reglas.ResumenTiposDescuento!));
            cmd.CommandText =
                "SELECT Empleado, MAX(Nombre) Nombre, " +
                $"SUM(CASE WHEN {sueldo} THEN Importe ELSE 0 END) Retiro, " +
                $"SUM(CASE WHEN {sueldo} THEN 0 ELSE Importe END) Extras " +
                "FROM dbEmpleados.dbo.vw_Retiros " +
                "WHERE Suc=@sucursal AND Semana BETWEEN @semana AND DATEADD(HOUR, @horaCierre, DATEADD(D, 6, @semana)) " +
                $"AND {excluidos} GROUP BY Empleado";
            cmd.Parameters.Add("@sucursal", SqlDbType.Int).Value = sucursal;
            cmd.Parameters.Add("@semana", SqlDbType.DateTime).Value = semana.Date;
            cmd.Parameters.Add("@horaCierre", SqlDbType.Int).Value = reglas.RetirosHoraCierreSemana;

            sql.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add((Convert.ToInt32(reader["Empleado"]),
                           reader["Nombre"]?.ToString() ?? "",
                           reader["Retiro"] == DBNull.Value ? 0 : Convert.ToDouble(reader["Retiro"]),
                           reader["Extras"] == DBNull.Value ? 0 : Convert.ToDouble(reader["Extras"])));
            }
            return lista;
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
