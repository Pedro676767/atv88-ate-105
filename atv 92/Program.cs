{ 
        int N;
        double A = 0;

        Console.Write("Digite um valor para N: ");
        N = int.Parse(Console.ReadLine());

        for (int i = 1; i <= N; i++)
        {
            if (i % 2 != 0)
                A += (double)i / i; // termo positivo
            else
                A -= (double)i / i; // termo negativo
        }

        Console.WriteLine("Valor de A = " + A);
}