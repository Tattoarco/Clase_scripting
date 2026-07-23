// MATRICES

//1. Recorra una matriz nxm y reemplace los valores negativos por un número positivo

/*
int[,] numbers = new int[3, 3] { { -1, 2, -3 }, { 6, -8, 9 }, { -3, 4, -5 } };

Console.WriteLine("Matriz original");

for (int i = 0; i < numbers.GetLength(0); i++)
{
    for (int j = 0; j < numbers.GetLength(1); j++)
    {
        Console.Write(numbers[i, j] + "\t");
    }
    Console.WriteLine();
}

for (int i = 0; i < numbers.GetLength(0); i++)
{
    for (int j = 0; j < numbers.GetLength(1); j++)
    {
        if (numbers[i, j] < 0)
        {
            numbers[i, j] = Math.Abs(numbers[i, j]);
        }
    }
}

Console.WriteLine("matriz modificada");

for (int i = 0; i < numbers.GetLength(0); i++)
{
    for (int j = 0; j < numbers.GetLength(1); j++)
    {
        Console.Write(numbers[i, j] + "\t");
    }
    Console.WriteLine();
}
*/

//2. Calcule el promedio de los números positivos de un array de números flotantes.

/*
Console.WriteLine("ingrese el tamaño del array");
int rows = int.Parse(Console.ReadLine());

float[] array = new float[rows];

for (int i = 0; i < rows; i++)
{
    Console.Write($"ingrese el valor {i+1}: ");
    array[i] = float.Parse(Console.ReadLine());
}

float suma = 0;

for (int i = 0; i < rows; i++)
{
    suma = suma + array[i];
}

Console.WriteLine($"la suma del array es: {suma}");

float promedio = suma / rows;

Console.WriteLine($"el promedio del valor del array es: {promedio}");
*/

//3. Dada una matriz de cadenas de longitud nxm, cree una cadena concatenando sus celdas,
// recorriendo la matriz de izquierda a derecha y de arriba hacia abajo.

/*
Console.WriteLine("ingrese el tamaño de la matriz");
int rows = int.Parse(Console.ReadLine());
int cols = int.Parse(Console.ReadLine());

string[,] matriz = new string[rows, cols];

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        Console.Write($"ingrese el valor para la posición [{i},{j}]: ");
        matriz[i, j] = Console.ReadLine();
    }
}

string cadenaConcatenada = "";

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        cadenaConcatenada += matriz[i, j];
    }
}

Console.WriteLine($"la cadena concatenada es: {cadenaConcatenada}");
*/

//4. Lea una matriz nxn de chars e imprima la matriz leída y la matriz con las filas cambiadas

/*
char[,] matriz = new char[4, 3]{ {'o', 's', 'o'}, {'a', 'n', 'a'}, {'p', 'o', 'p'}, {'p', 'i', 'e'} };

Console.WriteLine("matriz original");
for (int i = 0; i < matriz.GetLength(0); i++)
{
    Console.Write("|");
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        Console.Write(matriz[i, j]);
    }
    Console.WriteLine("|");
}

Console.WriteLine();
Console.WriteLine("matriz con filas cambiadas");
for (int i = matriz.GetLength(0) - 1; i >= 0; i--)
{
    Console.Write("|");
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        Console.Write(matriz[i, j]);
    }
    Console.WriteLine("|");
}
*/

//5. Lea una matriz cuadrada impar n de números enteros, luego calcule la
//suma de la columna y la fila de la mitad

/*
Console.WriteLine("ingrese el tamaño de la matriz cuadrada impar");
int n = int.Parse(Console.ReadLine());
int mitad = (n / 2) + 1;

int[,] matriz = new int[n, n];

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        matriz[i, j] = new Random().Next(0, 10);
    }
}

for (int i = 0;i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.Write($"{matriz[i, j],3}");
    }
    Console.WriteLine();
}

int sumatoria = 0;
for (int i = 0;i < n ; i++)
{
    for (int j  = 0;j < n; j ++)
    {
        if (i == mitad || j == mitad)
        { 
            sumatoria += matriz[i, j];
        }
    }
}
Console.WriteLine($"la sumatoria de la fila y columna de la mitad es: {sumatoria}");
*/

// CADENAS

//12.Dada una matriz nxm de caracteres, elimine las vocales de la matriz y
//reemplacelas con una x

/*
char[,] matriz = new char[4, 3] { { 'o', 's', 'o' }, { 'a', 'n', 'a' }, { 'p', 'o', 'p' }, { 'p', 'i', 'e' } };

Console.WriteLine("matriz original");
for (int i = 0; i < matriz.GetLength(0); i++)
{
    Console.Write("|");
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        Console.Write(matriz[i, j]);
    }
    Console.WriteLine("|");
}

for (int i = 0; i < matriz.GetLength(0); i++)
{
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        if (matriz[i,j] == 'a' || matriz[i,j] == 'e' || matriz[i,j] == 'i' || matriz[i,j] == 'o' || matriz[i,j] == 'u')
        {
            matriz[i,j] = 'x';
        }
    }
}

Console.WriteLine();
Console.WriteLine("matriz modificada");
for (int i = 0; i < matriz.GetLength(0); i++)
{
    Console.Write("|");
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        Console.Write(matriz[i, j]);
    }
    Console.WriteLine("|");
}
*/

// CONDICIONALES

//6. Usando un ciclo do-while calcule la suma de los primeros n números impares.

/*
Console.WriteLine("ingrese la cantidad de números impares a sumar");
int n = int.Parse(Console.ReadLine());
int suma = 0;
int contador = 0;
int impar = 1;
do
{
    suma += impar;
    impar += 2;
    contador ++;

} while (contador < n);

Console.WriteLine($"la suma de los primeros {n} números impares es: {suma}");
*/

// FUNCIONES

//13. Realice la implementación de las firmas de las  siguientes invocaciones
//float promedio = PromedioDevalores(valores);
//FuncionMisteriosa('M', 'i', 'S', 't', 'E', "rio");
//int[] valores = WTF("Hey", 3 > 5, 45.3);


static float PromedioDevalores(float[] valores)
{
    return 0;
}

static string FuncionMisteriosa(char a, char b, char c, char d, char e, string f)
{
    return $"{a}{b}{c}{d}{e}{f}";
}

static int WTF(string a, bool b, double c)
{
    return 0;
}


//20. Realice una función que reciba como parámetro una matriz de número enteros y un número
//entero entre 0 y 9, luego la función debe buscar el número en la matriz e imprimir el índice
//de la fila y columna donde se encontró.

/*
int[,] matriz = new int[5, 6];

for (int i = 0; i < matriz.GetLength(0); i++)
{
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        matriz[i, j] = new Random().Next(0, 10);
    }
}

Console.WriteLine("Ingrese el número a buscar:");
int numero = int.Parse(Console.ReadLine());

EncontrarUbicacion(matriz, numero);

static int EncontrarUbicacion(int[,] matriz, int numero)
{
    int contadorCoincidencias = 0;
    for (int i = 0; i < matriz.GetLength(0); i++)
    {
        for (int j = 0; j < matriz.GetLength(1); j++)
        {       
            if (matriz[i, j] == numero)
            {
                Console.WriteLine($"el número {numero} se encuentra en la posición [{i},{j}]");
                contadorCoincidencias++;
            }
        }
    }

    if (contadorCoincidencias == 0)
    {
        Console.WriteLine($"el número {numero} no se encuentra en la matriz");
    }

    return contadorCoincidencias; // devuelve cuántas apariciones se encontraron
}

Console.WriteLine();
for (int i = 0; i < matriz.GetLength(0); i++)
{
    for (int j = 0; j < matriz.GetLength(1); j++)
    {
        Console.Write($"{matriz[i, j],3}");
    }
    Console.WriteLine();
}
*/

//PREGUNTAS TEORICAS

//9. ¿Cuál es la respuesta al ejecutar las siguientes sentencias de código?
// int x =5/3;
// string respuesta = x > 0?"A":"B";

//Respuesta: A, ya que 5/3 es mayor que 0, por lo tanto la variable respuesta tomará el valor "A".
//el formato es una forma simplificada de un if-else, en este caso si la condición es verdadera
//se ejecuta el primer valor, si es falsa se ejecuta el segundo valor.

//15.¿Cuál es la salida?
//do
//{
//    i = 10;
//} while (--i);
//Console.WriteLine(i);

//Respuesta: no compila porque la condicion del while es un decremento de i, y
//tiene que ser un booleano, y en este caso es un entero, por lo tanto no compila.

//18. ¿Cual es la salida del siguiente código?
//int i;
//do
//{
//    i = 10;
//} while (--i > 0);
//Console.WriteLine(i);

//Respuesta: es un bucle infinito por lo que no hay salida, cada vez que se verifica la condición del while,
//este se reduce quedando en 9 cumpliendo la condicion, pero al volver a empezar el ciclo, i se reinicia a 10,
//por lo que nunca se cumple la condición de salir del bucle.

//21. ¿Cual es la salida del siguiente código?
//int i = 10;
//do
//{
//} while (--i > 0);
//Console.WriteLine(i);

// Respuesta: la salida es 0, esta vez no tiene complicaciones, tiene una condicion valida, y el valor que se esta
// evaluando como condicion de salida no se reinicia
