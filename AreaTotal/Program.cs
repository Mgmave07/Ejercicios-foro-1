//Desarrolle un programa que calcule el área total en manzanas de un terreno rectangular 
//en una finca nicaragüense, donde el usuario ingresa la longitud y el ancho en varas
// (1 manzana = 1,428.8 varas²), utilizando una cantidad fija de 5 varas de ancho
// y la longitud como entrada.

double ancho, equivalente, Largo, AreaenVaras, manzanas;
ancho = 5;
equivalente = 1428.8;




Console.Write("Ingrese la Longitud de la finca en varas ");
Largo = double.Parse(Console.ReadLine()!);
AreaenVaras = Largo * ancho;
manzanas = AreaenVaras / equivalente;

Console.WriteLine($"El area total del terreno de la finca en manzanas es de: {manzanas} manzanas");




