//Desarrolle un programa que calcule la distancia total recorrida en kilómetros por un ciclista en el malecón de San Juan del Sur
//utilizando como entradas la velocidad promedio en kilómetros por hora y el tiempo recorrido, ambos proporcionados por el 
//usuario.

double velocidad, tiempo, distancia;

Console.Write("Digite la velocidad promedio en KM/H ");
velocidad = double.Parse(Console.ReadLine());
Console.Write("Digite el tiempo total recorrido en horas ");
tiempo = double.Parse(Console.ReadLine());

distancia = velocidad * tiempo;

Console.WriteLine("La distancia total recorrida fue de " + distancia + " kilometros");


