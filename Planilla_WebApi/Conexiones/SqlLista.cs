using System.Data.SqlClient;

namespace Planilla_WebApi.Conexiones
{
    /// <summary>
    /// Arma condiciones IN / NOT IN con parámetros a partir de listas configurables
    /// (appsettings.json), sin pegar los valores dentro del SQL.
    /// </summary>
    internal static class SqlLista
    {
        /// <summary>"columna IN(@nombre0, @nombre1...)"; si la lista está vacía no coincide con nada.</summary>
        internal static string In(SqlParameterCollection p, string columna, string nombre, IEnumerable<int> valores)
        {
            string lista = Parametros(p, nombre, valores);
            return lista == "" ? "1=0" : $"{columna} IN({lista})";
        }

        /// <summary>"columna NOT IN(@nombre0, @nombre1...)"; si la lista está vacía no excluye nada.</summary>
        internal static string NotIn(SqlParameterCollection p, string columna, string nombre, IEnumerable<int> valores)
        {
            string lista = Parametros(p, nombre, valores);
            return lista == "" ? "1=1" : $"{columna} NOT IN({lista})";
        }

        private static string Parametros(SqlParameterCollection p, string nombre, IEnumerable<int> valores)
        {
            var nombres = new List<string>();
            int i = 0;
            foreach (int v in valores)
            {
                p.AddWithValue($"@{nombre}{i}", v);
                nombres.Add($"@{nombre}{i}");
                i++;
            }
            return string.Join(", ", nombres);
        }
    }
}
