{
        int soma = 0;

        Console.WriteLine("Números pares entre 85 e 907:");

        for (int i = 85; i <= 907; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
                soma += i;
            }
        }

        Console.WriteLine("-------------------");
        Console.WriteLine("Soma dos valores pares: " + soma);
    }
