using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class Metaloide: Elemento
    {
        public string Semiconductor { get; set; }
        public string Brillo { get; set; }
        public string UsoElectronico { get; set; }
        public string Fragilidad { get; set; }
        public string EstadoFisico { get; set; }

        public Metaloide(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad, string semiconductor, string brillo, string usoElectronico, string fragilidad, string estadoFisico) : base(simbolo, nombre, numeroAtomico, cargaNuclear, radioAtomico, radioIonico, energiaIonizacion, electronegatividad)
        {
            Semiconductor = semiconductor;
            Brillo = brillo;
            UsoElectronico = usoElectronico;
            Fragilidad = fragilidad;
            EstadoFisico = estadoFisico;
        }

        public override string ToString()
        {
            return base.ToString() + $",\n Semiconductor: {Semiconductor},\n Brillo: {Brillo},\n Uso Electrónico: {UsoElectronico},\n Fragilidad: {Fragilidad},\n Estado Físico: {EstadoFisico}";
        }
    }
}
