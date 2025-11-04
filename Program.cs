using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strings_TipoyFunciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {   // Ejemplo de uso de interpolación de cadenas en C#
                string nombre = "Juan";
                int edad = 30;
                string mensaje = $"Hola, mi nombre es {nombre} y tengo {edad} años.";
                Console.WriteLine(mensaje);
            }
            {   // Ejemplo de uso de funciones locales en C#
                int Sumar(int a, int b)
                {
                    return a + b;
                }
                int resultado = Sumar(5, 7);
                Console.WriteLine($"El resultado de la suma es: {resultado}");


                { // Formateo de Strings
                  // ToUpper y ToLower
                  // Trin()
                  // Substring()
                    string nombreapellido = "Juan Vargas";
                    Console.WriteLine(nombreapellido.ToUpper()); // JUAN VARGAS
                    Console.WriteLine(nombreapellido.ToLower()); // juan vargas
                    Console.WriteLine(nombreapellido.Trim());    // Juan Vargas
                    Console.WriteLine(nombreapellido.Substring(0, 4)); // Juan

                    //Busqueda
                    //IndexOf()
                    //Substring() 
                    //Split()
                    string frase = "El rápido zorro marrón salta sobre el perro perezoso.";
                    int indice = frase.IndexOf("zorro");
                    Console.WriteLine($"El índice de 'zorro' es: {indice}");
                    string palabraExtraida = frase.Substring(indice, 5);
                    Console.WriteLine($"Palabra extraída: {palabraExtraida}");
                    string[] palabras = frase.Split(' ');
                    Console.WriteLine($"Palabras en la frase: {palabras}");
                    Console.WriteLine(palabras [0]);
                    Console.WriteLine(palabras [1]);
                    Console.WriteLine(palabras [2]);
                    Console.WriteLine(palabras [3]);

                    Console.WriteLine(palabras.Length);

                    //Reemplazo == Replace()
                    string textoOriginal = "La casa es grande.";
                    string textoModificado = textoOriginal.Replace("grande", "pequeña");
                    Console.WriteLine(textoModificado); // La casa es pequeña.

                    //Concatenación
                    string parte1 = "Hola, ";
                    string parte2 = "mundo!";
                    string saludo = string.Concat(parte1, parte2);
                    Console.WriteLine(saludo); // Hola, mundo!

                    //Comprobar candenas vacias o espacios en blanco
                    string cadenaVacia = "";
                    string cadenaConEspacios = "   ";
                    Console.WriteLine(string.IsNullOrEmpty(cadenaVacia)); // True
                    Console.WriteLine(string.IsNullOrWhiteSpace(cadenaConEspacios)); // True

                    //Longitud de la cadena
                    string ejemplo = "Ejemplo";
                    Console.WriteLine($"La longitud de la cadena es: {ejemplo.Length}"); // 7

                    //Unir varias cadenas de texto
                    string[] palabrasParaUnir = { "C#", "es", "genial" };
                    string fraseUnida = string.Join(" ", palabrasParaUnir);
                    Console.WriteLine(fraseUnida); // C# es genial

                    string[] multilinea = { "Esta", "es una", "cadena" , "de texto", "que abarca", "varias líneas." };
                    string textoMultilinea = string.Join(" ", multilinea);
                    Console.WriteLine(textoMultilinea);







                }
            }
        }
    }
}
