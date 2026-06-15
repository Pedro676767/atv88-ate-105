int numero;
int maior = 0;
int menor = 0;
int soma = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Digite o " + i + "º número: ");
            numero = int.Parse(Console.ReadLine());

            soma += numero;

            if (i == 1)
            {
                maior = numero;
                menor = numero;
            }
            else
            {
                if (numero > maior)
                    maior = numero;

                if (numero < menor)
                    menor = numero;
            }
        }

        double media = soma / 10.0;

        Console.WriteLine("\nResultados:");
        Console.WriteLine("Média = " + media);
        Console.WriteLine("Maior número = " + maior);
        Console.WriteLine("Menor número = " + menor);
   