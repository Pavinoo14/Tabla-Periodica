using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class MetalAlcalinoterreo : Metal
    {
        public string Dureza { get; set; }
        public string ReaccionOxigeno { get; set; }
        public string Abundancia { get; set; }
        public string UsoIndustrial { get; set; }
        public string Densidad { get; set; }

        public MetalAlcalinoterreo(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string brillo, string conductividad, string maleabilidad, string ductilidad, string estadoFisico, string dureza, string reaccionOxigeno, string abundancia, string usoIndustrial, string densidad) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad, brillo, conductividad, maleabilidad, ductilidad, estadoFisico)
        {
            Dureza = dureza;
            ReaccionOxigeno = reaccionOxigeno;
            Abundancia = abundancia;
            UsoIndustrial = usoIndustrial;
            Densidad = densidad;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Dureza: {Dureza},\n Reacción con oxígeno: {ReaccionOxigeno},\n Abundancia: {Abundancia},\n Uso Industrial: {UsoIndustrial},\n Densidad: {Densidad}";
        }
    }
}
