
        int a = 0;
        int b = 1;
        int proximo;

        Console.WriteLine("Os 20 primeiros termos da sequência de Fibonacci:");

        Console.Write(a + ", " + b);

        for (int i = 3; i <= 20; i++)
        {
            proximo = a + b;
            Console.Write(", " + proximo);

            a = b;
            b = proximo;
        }
