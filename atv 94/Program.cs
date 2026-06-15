for (int i = 1; i <= 10; i++)
{
    Console.Write("Digite A: ");
    int A = int.Parse(Console.ReadLine());

    Console.Write("Digite B: ");
    int B = int.Parse(Console.ReadLine());

    int modulo = A % B;

    Console.WriteLine("Resto da divisão = " + modulo);
}