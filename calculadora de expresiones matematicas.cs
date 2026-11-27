using System;

namespace proyecto4_calculadora
{
    // Clase que implementa una Pila (LIFO: el último en entrar es el primero en salir)
    public class pila
    {
        // CORRECCIÓN 1: Se renombró 'tope' a 'cima' para evitar conflicto de nombres
        // con el método que consulta el elemento superior (C# no permite repetir nombres)
        private nodo cima;

        // Clase interna que representa cada eslabón o nodo de la pila
        private class nodo
        {
            public char dato;       // Carácter almacenado (operador o paréntesis)
            public nodo siguiente;  // Referencia al nodo que está debajo en la pila

            public nodo(char dato)
            {
                // CORRECCIÓN 2: Se agregó 'this.' porque sin él 'dato = dato' no guarda el valor
                this.dato = dato;
                this.siguiente = null;
            }
        }

        // Devuelve true si la pila no tiene ningún elemento
        public bool vacia()
        {
            return cima == null;
        }

        // Mete un nuevo carácter en la parte superior de la pila (Push)
        public void apilar(char dato)
        {
            nodo nuevo = new nodo(dato);
            nuevo.siguiente = cima; // El nuevo nodo apunta al que antes estaba arriba
            cima = nuevo;           // El nuevo nodo pasa a ser la nueva cima
        }

        // Saca y devuelve el carácter que está hasta arriba de la pila (Pop)
        public char desapilar()
        {
            if (vacia())
                return '\0';        // Devuelve carácter nulo si la pila está vacía

            char dato = cima.dato;  // Guarda el dato de la cima
            cima = cima.siguiente;  // Mueve la cima al nodo de abajo

            return dato;
        }

        // Consulta el carácter que está hasta arriba sin sacarlo de la pila (Peek)
        public char verTope()
        {
            if (vacia())
                return '\0';

            return cima.dato;
        }
    }

    internal class Program
    {
        // Asigna un nivel de jerarquía matemática a cada operador (mayor número = mayor prioridad)
        static int prioridad(char operador)
        {
            if (operador == '+' || operador == '-')
                return 1; // Suma y resta tienen la menor prioridad

            if (operador == '*' || operador == '/')
                return 2; // Multiplicación y división tienen prioridad media

            if (operador == '^')
                return 3; // Potencia tiene la mayor prioridad

            return 0;     // Para paréntesis u otros símbolos
        }

        // Convierte una expresión infija (ej. 3+4*2) a posfija (ej. 342*+)
        static string infijaAposFija(string expresion)
        {
            pila pila = new pila();
            string salida = "";

            // CORRECCIÓN 3: Se corrigió el nombre de la variable 'carter' a 'caracter'
            foreach (char caracter in expresion)
            {
                // Ignora espacios en blanco si el usuario los escribe
                if (caracter == ' ')
                    continue;

                // CASO 1: Si es un número o letra, pasa directo a la cadena de salida
                // CORRECCIÓN 4: 'char.IsDigit' lleva mayúsculas y '+=' va sin espacio
                if (char.IsDigit(caracter))
                {
                    salida += caracter;
                }
                // CASO 2: Si es paréntesis de apertura, se guarda en la pila
                // CORRECCIÓN 5: Se usaron comillas simples normales '(' en lugar de '´(´'
                else if (caracter == '(')
                {
                    pila.apilar(caracter);
                }
                // CASO 3: Si es paréntesis de cierre, saca operadores hasta encontrar '('
                else if (caracter == ')')
                {
                    // CORRECCIÓN 6: '!=' va sin espacio en medio
                    while (!pila.vacia() && pila.verTope() != '(')
                    {
                        salida += pila.desapilar();
                    }

                    pila.desapilar(); // Descarta el '(' de la pila sin agregarlo a la salida
                }
                // CASO 4: Si es un operador matemático (+, -, *, /, ^)
                // CORRECCIÓN 7: '.Contains' lleva 'C' mayúscula
                else if ("+-*/^".Contains(caracter))
                {
                    // CORRECCIÓN 8 (Lógica del algoritmo):
                    // Antes de apilar el operador actual, saca de la pila todos los operadores
                    // que tengan mayor o igual jerarquía matemática que el operador que va entrando
                    while (!pila.vacia() && prioridad(pila.verTope()) >= prioridad(caracter))
                    {
                        salida += pila.desapilar();
                    }

                    // Mete el operador actual a la pila (faltaba en el código original)
                    pila.apilar(caracter);
                }
            }

            // CORRECCIÓN 9: Al terminar el ciclo foreach, vacía los operadores que quedaron en la pila
            // (en el original estaba mal ubicado dentro del 'else if' y cortaba el ciclo antes de tiempo)
            while (!pila.vacia())
            {
                salida += pila.desapilar();
            }

            return salida;
        }

        // CORRECCIÓN 10: Se sacó 'Main' fuera de 'infijaAposFija' y se cerraron todas las llaves
        static void Main()
        {
            Console.WriteLine("=== CALCULADORA ===");

            Console.Write("Expresión: ");
            string expresion = Console.ReadLine();

            string posfija = infijaAposFija(expresion);

            // CORRECCIÓN 11: 'Console.WriteLine' y 'Console.ReadKey' llevan mayúsculas iniciales
            Console.WriteLine($"Posfija: {posfija}");

            Console.ReadKey();
        }
    }
}







