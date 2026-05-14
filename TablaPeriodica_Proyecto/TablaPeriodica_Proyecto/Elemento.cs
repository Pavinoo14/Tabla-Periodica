using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TablaPeriodica_Proyecto
{
    internal class Elemento
    {
        protected string simbolo;
        protected string nombre;
        protected int numeroAtomico;
        protected double cargaNuclear;
        protected double radioAtomico;
        protected double radioIonico;
        protected double energiaIonizacion;
        protected double electronegatividad;

        public string GetNombre()
        {
            return nombre;
        }
        public string GetSimbolo()
        {
            return simbolo;
        }
        public int GetNumeroAtomico()
        {
            return numeroAtomico;
        }
        public double GetCargaNuclear()
        {
            return cargaNuclear;
        }
        public double GetRadioAtomico()
        {
            return radioAtomico;
        }
        public double GetRadioIonico()
        {
            return radioIonico;
        }
        public double GetEnergiaIonizacion()
        {
            return energiaIonizacion;
        }
        public double GetElectronegatividad()
        {
            return electronegatividad;
        }

        public Elemento()
        {
        }

        public Elemento(string simbolo, string nombre, int numeroAtomico, double cargaNuclear, double radioAtomico, double radioIonico, double energiaIonizacion, double electronegatividad)
        {
            this.simbolo = simbolo;
            this.nombre = nombre;
            this.numeroAtomico = numeroAtomico;
            this.cargaNuclear = cargaNuclear;
            this.radioAtomico = radioAtomico;
            this.radioIonico = radioIonico;
            this.energiaIonizacion = energiaIonizacion;
            this.electronegatividad = electronegatividad;
        }

        public string MostrarSimboloGrande()
        {
            return simbolo.ToUpper();
        }

        public string NivelElectronegatividad()
        {
            if (electronegatividad >= 3)
            {
                return "Alta";
            }
            if (electronegatividad >= 1.5)
            {
                return "Media";
            }
            return "Baja";
        }

        public string CompararElectronegatividad(Elemento otro)
        {
            if (electronegatividad > otro.electronegatividad)
            {
                return nombre + " es más electronegativo";
            }
            if (electronegatividad < otro.electronegatividad)
            {
                return otro.nombre + " es más electronegativo";
            }
            return "Tienen la misma electronegatividad";
        }


        public override string ToString()
        {
            return $"Nombre: {nombre}\nSimbolo: {simbolo}\nNumero Atomico: {numeroAtomico}\nCarga Nuclear: {cargaNuclear}\nRadio Atomico: {radioAtomico}\nRadio Ionico: {radioIonico}\nEnergia de Ionizacion: {energiaIonizacion}\nElectronegatividad: {electronegatividad}\nNivel de Electronegatividad: {NivelElectronegatividad()}";
        }
    }
}
