namespace Planilla_WebApi.Modelos
{
    // Una fila del resumen por empleado de Retiros (mismo dato que la grilla del programa Retiros de escritorio)
    public class Resumen_Retiro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public double Sueldo { get; set; }
        // Solo retiros de sueldo
        public double Retiro { get; set; }
        // Franco, feriado trabajado, bono, etc.: se muestran aparte, no entran en el saldo
        public double Extras { get; set; }
        public double Descuentos { get; set; }
        public double Saldo_Ant { get; set; }
        // Sueldo - Retiro (de sueldo) - Descuentos + Saldo_Ant
        public double Saldo { get; set; }
        public double Franco { get; set; }
        public double Ret_Fr { get; set; }
        public double Aguinaldo { get; set; }
        public double Retiro_Ag { get; set; }
    }
}
