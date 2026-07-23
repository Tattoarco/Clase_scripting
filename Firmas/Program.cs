namespace Firmas
{
    internal class Program
    {

        static void Main(string[] args)
        {

        }


        // 1. Sin parámetros y sin retorno
        public static void MostrarMensaje()
        {
            Console.WriteLine("Hola, esta es una función sin parámetros y sin retorno.");
        }

        // 2. Sin parámetros y con retorno string
        public static string ObtenerNombre()
        {
            return "Tatiana";
        }

        // 3. Sin parámetros y con retorno int
        public static int ObtenerEdad()
        {
            return 25;
        }

        // 4. Un parámetro string y sin retorno
        public static void MostrarNombre(string nombre)
        {
            Console.WriteLine($"El nombre es: {nombre}");
        }

        // 5. Un parámetro int y sin retorno
        public static void MostrarEdad(int edad)
        {
            Console.WriteLine($"La edad es: {edad}");
        }

        // 6. Un parámetro string y retorno string
        public static string ConvertirMayusculas(string texto)
        {
            return texto.ToUpper();
        }

        // 7. Dos parámetros int y retorno int
        public static int Sumar(int numero1, int numero2)
        {
            return numero1 + numero2;
        }

        // 8. Dos parámetros double y retorno double
        public static double CalcularPromedio(double nota1, double nota2)
        {
            return (nota1 + nota2) / 2;
        }

        // 9. Un parámetro int y retorno bool
        public static bool EsMayorDeEdad(int edad)
        {
            return edad >= 18;
        }

        // 10. Un parámetro string y retorno char
        public static char ObtenerInicial(string nombre)
        {
            return nombre[0];
        }


        // 11. Un parámetro int[] y retorno int
        public static int SumarArreglo(int[] numeros)
        {
            int suma = 0;

            foreach (int numero in numeros)
            {
                suma += numero;
            }

            return suma;
        }


        // 12. Un parámetro string[] y sin retorno
        public static void MostrarNombres(string[] nombres)
        {
            foreach (string nombre in nombres)
            {
                Console.WriteLine(nombre);
            }
        }


        // 13. Sin parámetros y retorno int[]
        public static int[] ObtenerNumeros()
        {
            return new int[] { 1, 2, 3, 4, 5 };
        }


        // 14. Un parámetro de tipo matriz y sin retorno
        public static void MostrarMatriz(int[,] matriz)
        {
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }

                Console.WriteLine();
            }
        }

        // 15. Un parámetro de tipo clase y sin retorno
        public static void MostrarPersona(Persona persona)
        {
            Console.WriteLine($"Nombre: {persona.Nombre}");
            Console.WriteLine($"Edad: {persona.Edad}");
        }


        // 16. Sin parámetros y retorno de tipo Persona
        public static Persona CrearPersona()
        {
            return new Persona
            {
                Nombre = "Tatiana",
                Edad = 25
            };
        }


        // 17. Diferentes tipos de parámetros y sin retorno
        public static void MostrarDatos(
            string nombre,
            int edad,
            double altura)
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Edad: {edad}");
            Console.WriteLine($"Altura: {altura}");
        }


        // 18. Un parámetro bool y retorno string
        public static string ObtenerEstado(bool activo)
        {
            if (activo)
            {
                return "El usuario está activo";
            }
            else
            {
                return "El usuario está inactivo";
            }
        }


        // 19. Dos parámetros string y retorno string
        public static string UnirNombres(
            string nombre,
            string apellido)
        {
            return $"{nombre} {apellido}";
        }


        // 20. Un parámetro matriz y retorno int
        public static int SumarMatriz(int[,] matriz)
        {
            int suma = 0;

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    suma += matriz[i, j];
                }
            }

            return suma;
        }
    }


    // Clase utilizada en las funciones 15 y 16
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }
}

