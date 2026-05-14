using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class MetalTransicional : Metal
    {
        public string EstadosOxidacion { get; set; }
        public string Magnetismo { get; set; }
        public string Resistencia { get; set; }
        public string Catalizador { get; set; }
        public string ColorCompuesto { get; set; }

        public MetalTransicional(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string brillo, string conductividad, string maleabilidad, string ductilidad, string estadoFisico, string estadosOxidacion, string magnetismo, string resistencia, string catalizador, string colorCompuesto) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad, brillo, conductividad, maleabilidad, ductilidad, estadoFisico)
        {
            EstadosOxidacion = estadosOxidacion;
            Magnetismo = magnetismo;
            Resistencia = resistencia;
            Catalizador = catalizador;
            ColorCompuesto = colorCompuesto;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Estados de oxidación: {EstadosOxidacion},\n Magnetismo: {Magnetismo},\n Resistencia: {Resistencia},\n Catalizador: {Catalizador},\n Color de compuestos: {ColorCompuesto}";
        }
    }
}
