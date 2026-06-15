
        int numero;
        long fatorial = 1;

        Console.Write("Digite um número: ");
        numero = int.Parse(Console.ReadLine());

        if (numero == 0)
        {
            fatorial = 1;
        }
        else
        {
            for (int i = 1; i <= numero; i++)
            {
                fatorial *= i;
            }
        }

        Console.WriteLine("O fatorial de " + numero + " é: " + fatorial);
  