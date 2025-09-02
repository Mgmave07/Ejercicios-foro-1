//Desarrolle un programa que calcule la cantidad total de baldes de leche producida en un día en una lechería de Estelí, utilizando como entradas
//el volumen promedio por vaca en litros y el número total de vacas ordeñadas, ambos proporcionados por el usuario (1 balde = 20 litros).

double total, volumen, TotalLitros;
int vacas;

Console.Write("Digite el Volumen promedio por vaca en litros ");
volumen = double.Parse(Console.ReadLine());
Console.Write("Digite el numero de vacas ordeñandas ");
vacas = int.Parse(Console.ReadLine());

TotalLitros = volumen * vacas;

total = TotalLitros / 20;

Console.WriteLine("Se producieron un total de " + total + " baldes de leche durante el dia");




