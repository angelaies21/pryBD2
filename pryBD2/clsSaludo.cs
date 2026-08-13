using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryBD2
{
    internal class clsSaludo
    {

        private string nombre;
        private string apellido;
        private Int32 edad;
        private string saludo;

        public string Nombre
        {
            get { return nombre; } //sirve para obtener el nombre -- get -> dame el cod
                                   // nombre -> devuelve el contenido de la variable nombre
            set { nombre = value; }

        }

        public string Apellido
        {
            get { return apellido; } 
            set {  apellido = value; } //guarda ese dato -- value -> guarda ese valor dentro de apellido

        }

        public Int32 Edad
        {
            get { return edad; }
            set {  edad = value; }
        }


        public string Saludar(string nom,string ape, int ed)
        {

            string saludo;
            
            saludo = "Hola" + "\n" + nom + " " + ape + "\n" + "tenes: " + ed + " "+ "años";
            return saludo;
        }


    }
}
