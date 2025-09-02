//Desarrolle un programa que calcule el tiempo total en horas de un viaje en bus desde Managua a Granada, donde el usuario ingresa
// la velocidad promedio en kilómetros por hora como entrada, asumiendo una distancia fija de 40 kilómetros.

double velocidad, tiempo;
int distancia;
distancia = 40;

Console.Write("Ingrese la velocidad promedio en Kilometros por hora del viaje ");
velocidad = double.Parse(Console.ReadLine());

tiempo = distancia / velocidad;

Console.WriteLine($"La el tiempo de viaje estimado es de: {tiempo} horas");
