using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HistoryFunction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola, desconocido. Ayúdame a crear una historia de terror ingresando solo unas palabras");

            Console.WriteLine("\nIngresa el nombre que le pondrías a una persona que no te agrada");
            string nombre = Console.ReadLine();

            Console.WriteLine("Ingresa la edad a la que diste tu primer beso");
            int edad = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa el signo zodiacal más raro");
            string signoZodiacal = Console.ReadLine();

            Console.WriteLine("¿Qué objeto nunca llevarías contigo a un lugar abandonado?");
            string objeto = Console.ReadLine();

            string generoSeleccionado = Genero();

            string historiaSeleccionada = SeleccionarHistoria(nombre, edad, signoZodiacal,objeto, generoSeleccionado);

            Console.WriteLine("\nHistoria seleccionada:");
            Console.WriteLine(historiaSeleccionada);
        }
        public static string Genero()
        {
            while (true)
            {
                Console.WriteLine("\n¿Qué género es más infiel?");
                Console.WriteLine("a. Mujer");
                Console.WriteLine("b. Hombre");

                string genero = Console.ReadLine().ToLower();

                if (genero == "a")
                {
                    return "Mujer";
                }
                else if (genero == "b")
                {
                    return "Hombre";
                }
                else
                {
                    Console.WriteLine("\nDato no válido. Por favor, ingresa 'a' o 'b'.");
                }
            }
        }


        public static string SeleccionarHistoria(string nombre, int edad, string signoZodiacal, string objeto, string genero)
        {
            while (true)
            {
                Console.WriteLine("Para finalizar!!!!!!!!!");
                Console.WriteLine("Te tengo 2 historias, decide si prefieres la historia 1 o 2");

                string historia = Console.ReadLine();

                if (historia == "1")
                {
                    return Historia_2(nombre, edad, signoZodiacal, objeto, genero);
                }
                else if (historia == "2")
                {
                    return Historia_1(nombre, edad, signoZodiacal, objeto, genero);
                }
                else
                {
                    Console.WriteLine("\nDato no válido. Por favor, ingresa '1' o '2'.");
                }

            }
            

        }

        public static string Historia_1(string nombre, int edad, string signoZodiacal, string objeto, string genero)
        {
            return $"En un recóndito lugar de Colombia, {nombre}, de {edad} años, " +
                   $"conoció a una misteriosa persona que decía ser {genero}. " +
                   $"Lo extraño era que su signo zodiacal era {signoZodiacal} " +
                   $"y siempre llevaba consigo un extraño {objeto}. " +
                   $"Una noche, {nombre} descubrió que el objeto tenía vida propia " +
                   $"y que cada vez que alguien mencionaba el signo {signoZodiacal}, " +
                   $"el objeto comenzaba a moverse solo. " +
                   $"Desde ese día, nadie volvió a ver a {nombre}... " +
                   $"aunque algunos dicen que todavía se escucha su voz " +
                   $"preguntando quién es más infiel: ¿el hombre o la mujer?";
        }

        public static string Historia_2(string nombre, int edad, string signoZodiacal, string objeto, string genero)
        {
            return $"Una noche, {nombre}, de {edad} años, entró a una casa abandonada en Colombia. " +
                   $"De repente, apareció un extraño fantasma que decía ser {genero}. " +
                   $"El fantasma miró a {nombre} y gritó: " +
                   $"¡Sé que eres del signo { signoZodiacal}!" +
                   $"Asustado, {nombre} levantó su {objeto} para defenderse. " +
                   $"Pero el fantasma salió corriendo y gritó:\n\n" +
                   $"\"¡No me hagas daño! ¡Ese objeto me da miedo!\".\n\n" +
                   $"Desde aquella noche, {nombre} nunca volvió a entrar en la casa. " +
                   $"Aunque algunos dicen que el verdadero fantasma era {nombre}, " +
                   $"porque todavía le tiene miedo al {objeto}.";
        }


    }
}
