using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class MetalPosttransicional : Metal
    {
        public string PuntoFusion { get; set; }
        public string Toxicidad { get; set; }
        public string ResistenciaCorrosion { get; set; }
        public string UsoTecnologico { get; set; }

        public MetalPosttransicional(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string brillo, string conductividad, string maleabilidad, string ductilidad, string estadoFisico, string puntoFusion, string toxicidad, string resistenciaCorrosion, string usoTecnologico) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad, brillo, conductividad, maleabilidad, ductilidad, estadoFisico)
        {
            PuntoFusion = puntoFusion;
            Toxicidad = toxicidad;  
            ResistenciaCorrosion = resistenciaCorrosion;
            UsoTecnologico = usoTecnologico;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Punto de fusión: {PuntoFusion},\n Toxicidad: {Toxicidad},\n Resistencia a la corrosión: {ResistenciaCorrosion},\n Uso tecnológico: {UsoTecnologico}";
        }
    }
}
