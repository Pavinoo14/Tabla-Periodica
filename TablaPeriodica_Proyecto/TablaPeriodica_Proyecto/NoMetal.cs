using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class NoMetal: Elemento
    {
        public string EstadoFisico { get; set; }
        public string Color { get; set; }
        public string Fragilidad { get; set; }
        public string Conductividad { get; set; }
        public string Olor { get; set; }

        public NoMetal(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string estadoFisico, string color, string fragilidad, string conductividad, string olor) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad)
        {
            EstadoFisico = estadoFisico;
            Color = color;
            Fragilidad = fragilidad;
            Conductividad = conductividad;
            Olor = olor;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Estado Físico: {EstadoFisico},\n Color: {Color},\n Fragilidad: {Fragilidad},\n Conductividad: {Conductividad},\n Olor: {Olor}";
        }
    }
}
