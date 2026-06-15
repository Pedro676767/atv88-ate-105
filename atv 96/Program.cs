
    {
        int produto = 1;

        for (int num = 1; num <= 15; num += 2)
        {
            produto *= num;
        }

        Console.WriteLine("O produto dos números ímpares de 1 a 15 é: " + produto);
    }
