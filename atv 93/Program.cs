
        ulong graos = 1;
        ulong total = 0;

        for (int casa = 1; casa <= 64; casa++)
        {
            total += graos;
            graos *= 2;
        }

        Console.WriteLine("Total de grãos recebidos pelo monge: " + total);
    