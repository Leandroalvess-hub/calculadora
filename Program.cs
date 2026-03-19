using System;
using System.Runtime.InteropServices.Marshalling;
git initgig


namespace calculadora
{
    public class Program
    {
        public static void Main()
        {
            float numero1, numero2, resultado = 0;
            int operacao;

            Console.WriteLine("Digite o primeiro Número: ");
            numero1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite o segundo Número: ");
            numero2 = float.Parse(Console.ReadLine());

            Console.WriteLine("Escolha uma operacao: ");
            Console.WriteLine("1 - multiplicação \n2 - Divisão \n3 - Soma \n4 - Subtração\n");
            operacao = int.Parse(Console.ReadLine());

            switch (operacao)
            {
                case 1:
                    resultado = numero1 * numero2;
                    break;

                case 2:
                    resultado = numero1 / numero2;
                    break;

                case 3:
                    resultado = numero1 + numero2;
                    break;

                case 4:
                    resultado = numero1 - numero2;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    return; 
            }

            Console.WriteLine("\nO Resultado é = " + resultado);
        }
    }
}

 


