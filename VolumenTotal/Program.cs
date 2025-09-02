//Desarrolle un programa que calcule el volumen total en metros cúbicos de agua recolectada en un tanque en una finca de Masaya, utilizando como 
//entradas la longitud, el ancho y la altura del tanque, todos proporcionados por el usuario.

double VolumenTotal, longitud, ancho, altura;

Console.Write("Digite la longitud del tanque ");
longitud = double.Parse(Console.ReadLine());
Console.Write("Digite el ancho del tanque ");
ancho = double.Parse(Console.ReadLine());
Console.Write("Digite la altura del tanque ");
altura = double.Parse(Console.ReadLine());

VolumenTotal = longitud * ancho * altura;

Console.WriteLine("El volumen total de el tanque es de " + VolumenTotal + " metros cubicos");




