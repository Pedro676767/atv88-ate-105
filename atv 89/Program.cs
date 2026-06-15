int contador = 1;
int numero;
int SomaPositivo = 0;
int QuantNegativa  = 0;

while (contador <= 50)
{
    Console .WriteLine("Digite o " + contador + "° numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero > 0)
    {
        SomaPositivo += numero;
    }
    else if (numero < 0)
    {
        QuantNegativa++;
    }
    contador++; 
}

Console.WriteLine("\nResultado:");
Console.WriteLine("Soma dos numeros positivos: " + SomaPositivo);
Console.WriteLine(" Quantidade dos valores negativos: " + QuantNegativa);