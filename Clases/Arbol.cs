using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public  class Arbol
    {
        public NodoArbol raiz_principal = null;

        public void Insertar(ref NodoArbol raiz, string nombre, int dni)
        {
            if (raiz == null)
            {
                NodoArbol nuevo = new NodoArbol();

                nuevo.nombre = nombre;
                nuevo.dni = dni;

                raiz = nuevo;

            }
            else
            {
                if (dni < raiz.dni)
                {
                    Insertar(ref raiz.izq, nombre, dni);
                }
                else if (dni > raiz.dni)
                {
                    Insertar(ref raiz.der, nombre, dni);
                }
                else
                {
                    Console.WriteLine("Paciente ya ingresado");
                }

            }
        }
        public void Buscar(NodoArbol raiz, int dni)
        {
            if (raiz == null)
            {
                Console.WriteLine("Paciente no encontrado");
            }
            else if (dni < raiz.dni)
            {
                Buscar(raiz.izq, dni);
            }
            else if (dni > raiz.dni)
            {
                Buscar(raiz.der, dni);
            }
            else
            {
                Console.WriteLine("Paciente encontrado:");
                Console.WriteLine(raiz.nombre + " - " + raiz.dni);
            }
        }
        public void InOrden(ref NodoArbol raiz)
        {
            if (raiz != null)

            {
                InOrden(ref raiz.izq);
                Console.WriteLine("Paciente: "+raiz.nombre + " - " + "DNI: "+raiz.dni);
                InOrden(ref raiz.der);
            }
        }

        public NodoArbol ObtenerMenor(NodoArbol raiz)
        {
            while (raiz.izq != null)
            {
                raiz = raiz.izq;
            }

            return raiz;
        }
        public NodoArbol Depurar(NodoArbol raiz, int dni)
        {

            if (raiz == null)
            {
                return null;
            }
             
            //buscar

            if (dni < raiz.dni)
            {
                raiz.izq = Depurar(raiz.izq, dni);
            }
            else if (dni > raiz.dni)
            {
                raiz.der = Depurar(raiz.der, dni);
            }

            else
            {
                //sin hijos

                if (raiz.izq == null && raiz.der == null)
                {
                    return null;
                }

                //un hijo

                if (raiz.izq == null)
                {
                    return raiz.der;
                }
                if (raiz.der == null)
                {
                    return raiz.izq;
                }

                //dos hijos

                NodoArbol reemplazo = ObtenerMenor(raiz.der);

                raiz.dni = reemplazo.dni;
                raiz.nombre = reemplazo.nombre;
                raiz.der = Depurar(raiz.der, reemplazo.dni);
            }

            return raiz;
        }
    }
}
