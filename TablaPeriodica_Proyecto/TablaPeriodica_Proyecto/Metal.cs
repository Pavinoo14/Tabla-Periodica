using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class Metal: Elemento
    {
        public string Brillo { get; set; }
        public string Conductividad { get; set; }
        public string Maleabilidad { get; set; }
        public string Ductilidad { get; set; }
        public string EstadoFisico { get; set; }
        public Metal(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string brillo, string conductividad, string maleabilidad, string ductilidad, string estadoFisico ) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad)
        {
            Brillo = brillo;
            Conductividad = conductividad;
            Maleabilidad = maleabilidad;
            Ductilidad = ductilidad;
            EstadoFisico = estadoFisico;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Brillo: {Brillo},\n Conductividad: {Conductividad},\n Maleabilidad: {Maleabilidad},\n Ductilidad: {Ductilidad},\n Estado Físico: {EstadoFisico}";
        }
    }
}
