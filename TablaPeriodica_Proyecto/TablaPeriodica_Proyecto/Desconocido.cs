using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class Desconocido: Elemento
    {
        public string TiempoVida { get; set; }
        public string Sintesis { get; set; }
        public string Investigacion { get; set; }
        public string Estabilidad { get; set; }
        public string Descubrimiento { get; set; }

        public Desconocido(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string tiempoVida, string sintesis, string investigacion, string estabilidad, string descubrimiento) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad)
        {
            TiempoVida = tiempoVida;
            Sintesis = sintesis;
            Investigacion = investigacion;
            Estabilidad = estabilidad;
            Descubrimiento = descubrimiento;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Tiempo de vida: {TiempoVida},\n Síntesis: {Sintesis},\n Investigación: {Investigacion},\n Estabilidad: {Estabilidad},\n Descubrimiento: {Descubrimiento}";
        }
    }
}
