using System;

class vetor
{
    static void Main()
    {
        int[] numeros = new int[10];
        int maior;


        for (int i = 0; i < 10; i++)
        {
            Console.Write("Digite um numero: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }


        maior = numeros[0];


        for (int i = 1; i < 10; i++)
        {
            if (numeros[i] > maior)
            {
                maior = numeros[i];
            }
        }

        Console.WriteLine("O maior numero digitado foi: " + maior);
    }
}
