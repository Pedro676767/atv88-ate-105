
        string nome;
        int diarias;
        double taxaServico;
        double totalConta;
        double totalHotel = 0;

        for (int i = 1; i <= 30; i++)
        {
            Console.WriteLine($"\nCliente {i}");

            Console.Write("Nome: ");
            nome = Console.ReadLine();

            Console.Write("Quantidade de diárias: ");
            diarias = int.Parse(Console.ReadLine());

            if (diarias < 15)
            {
                taxaServico = 4.00;
            }
            else if (diarias == 15)
            {
                taxaServico = 3.60;
            }
            else
            {
                taxaServico = 3.00;
            }

            totalConta = (50 * diarias) + (taxaServico * diarias);

            Console.WriteLine($"Cliente: {nome}");
            Console.WriteLine($"Total da conta: R$ {totalConta:F2}");

            totalHotel += totalConta;
        }

        Console.WriteLine("\n--------------------------------");
        Console.WriteLine($"Total arrecadado pelo hotel: R$ {totalHotel:F2}");
