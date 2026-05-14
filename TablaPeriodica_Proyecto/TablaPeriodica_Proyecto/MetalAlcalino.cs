using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class MetalAlcalino: Metal
    {
        public string ReaccionAgua { get; set; }
        public string Suavidad { get; set; }
        public string Almacenamiento { get; set; }
        public string Reactividad { get; set; }
        public string ColorLlamas { get; set; }
        public MetalAlcalino(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string brillo, string conductividad, string maleabilidad, string ductilidad, string estadoFisico, string reaccionAgua, string suavidad, string almacenamiento, string reactividad, string colorLlamas) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad, brillo, conductividad, maleabilidad, ductilidad, estadoFisico)
        {
            ReaccionAgua = reaccionAgua;
            Suavidad = suavidad;
            Almacenamiento = almacenamiento;
            Reactividad = reactividad;
            ColorLlamas = colorLlamas;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Reacción con agua: {ReaccionAgua},\n Suavidad: {Suavidad},\n Almacenamiento: {Almacenamiento},\n Reactividad: {Reactividad},\n Color de llamas: {ColorLlamas}";
        }
    }
}
