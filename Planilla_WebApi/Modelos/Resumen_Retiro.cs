namespace Planilla_WebApi.Modelos
{
    // Una fila del resumen por empleado de Retiros (mismo dato que la grilla del programa Retiros de escritorio)
    public class Resumen_Retiro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public double Sueldo { get; set; }
        public double Retiro { get; set; }
        public double Descuentos { get; set; }
        public double Saldo_Ant { get; set; }
        // Sueldo - Retiro - Descuentos + Saldo_Ant (igual que el programa de escritorio)
        public double Saldo { get; set; }
        public double Franco { get; set; }
        public double Ret_Fr { get; set; }
        public double Aguinaldo { get; set; }
        public double Retiro_Ag { get; set; }
    }
}
