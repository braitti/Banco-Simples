using System;
using System.Collections.Generic;

class ProgramaBancoSimples
{
    static void Main()
    {
        Queue<int> filaComum = new Queue<int>();
        Queue<int> filaPrioritaria = new Queue<int>();

        int senha = 1;
        int chamadasComuns = 0;
        int chamadasPrioritarias = 0;

        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n1. Gerar senha comum");
            Console.WriteLine("2. Gerar senha prioritária");
            Console.WriteLine("3. Chamar próxima senha");
            Console.WriteLine("4. Ver fila");
            Console.WriteLine("5. Encerrar");
            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    filaComum.Enqueue(senha);
                    Console.WriteLine($"Senha comum gerada: C{senha}");
                    senha++;
                    break;

                case "2":
                    filaPrioritaria.Enqueue(senha);
                    Console.WriteLine($"Senha prioritária gerada: P{senha}");
                    senha++;
                    break;

                case "3":
                    if (filaPrioritaria.Count > 0)
                    {
                        int chamada = filaPrioritaria.Dequeue();
                        chamadasPrioritarias++;
                        Console.WriteLine($"Chamando: P{chamada}");
                    }
                    else if (filaComum.Count > 0)
                    {
                        int chamada = filaComum.Dequeue();
                        chamadasComuns++;
                        Console.WriteLine($"Chamando: C{chamada}");
                    }
                    else
                    {
                        Console.WriteLine("Nenhuma senha na fila.");
                    }
                    break;

                case "4":
                    Console.Write("Fila: ");
                    foreach (int s in filaPrioritaria) Console.Write($"P{s} ");
                    foreach (int s in filaComum) Console.Write($"C{s} ");
                    if (filaPrioritaria.Count == 0 && filaComum.Count == 0)
                        Console.Write("vazia");
                    Console.WriteLine();
                    break;

                case "5":
                    if (filaPrioritaria.Count == 0 && filaComum.Count == 0)
                    {
                        Console.WriteLine("\nAtendimento encerrado.");
                        Console.WriteLine($"Senhas prioritárias chamadas: {chamadasPrioritarias}");
                        Console.WriteLine($"Senhas comuns chamadas: {chamadasComuns}");
                        continuar = false;
                    }
                    else
                    {
                        Console.WriteLine("Ainda há senhas na fila. Atendimento não pode ser encerrado.");
                    }
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }
}
