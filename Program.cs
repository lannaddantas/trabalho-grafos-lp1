//FEITO POR LANNA E LETHICYA

using System;
namespace MatrizGrafo
{
    class Program
    {
        static void imprimirMatriz(int[,] matriz)
        {
            int tamanho = matriz.GetLength(0);
            for (int i = 0; i < tamanho; i++)
            {
                for (int j = 0; j < tamanho; j++)
                {
                    System.Console.Write(matriz[i, j] + " ");
                }
                System.Console.WriteLine();
            }
        }

        static int menu()
        {
            Console.WriteLine("===== Menu de Opções =====");
            Console.WriteLine("1 - Adicionar Aresta");
            Console.WriteLine("2 - Remover Aresta");
            Console.WriteLine("3 - Mostrar Matriz");
            Console.WriteLine("4 - Verificar Propriedades");
            Console.WriteLine("5 - Matriz R Infinito");
            Console.WriteLine("6 - Matriz Conexividade");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
    
            return int.Parse(Console.ReadLine());
        }

        static void Main(string[] args)
        {
            Grafo meuGrafo = new Grafo(10);
            meuGrafo.carregarMatrizDeArquivo("Lanna.txt");
            int opcao=0;
            do
            {
                opcao = menu();

                switch (opcao)
                {
                    case 1:
                        Console.Write("Vértice de origem: ");
                        int origem = int.Parse(Console.ReadLine());

                        Console.Write("Vértice de destino: ");
                        int destino = int.Parse(Console.ReadLine());

                        meuGrafo.adicionarAresta(origem, destino);
                        Console.WriteLine("Aresta adicionada!");
                        break;

                    case 2:
                        Console.Write("Vértice de origem: ");
                        origem = int.Parse(Console.ReadLine());

                        Console.Write("Vértice de destino: ");
                        destino = int.Parse(Console.ReadLine());

                        meuGrafo.removerAresta(origem, destino);
                        Console.WriteLine("Aresta removida!");
                        break;

                    case 3:
                        Console.WriteLine("Matriz de Adjacência:");
                        meuGrafo.mostrarMatriz();
                        break;

                    case 4:
                        Console.WriteLine("Propriedades do Grafo:");

                        Console.WriteLine("Reflexiva? " +
                            (meuGrafo.eReflexiva() ? "Sim" : "Não"));

                        Console.WriteLine("Simétrica? " +
                            (meuGrafo.eSimetrica() ? "Sim" : "Não"));

                        Console.WriteLine("Transitiva? " +
                            (meuGrafo.verificarTransitividade() ? "Sim" : "Não"));
                        break;

                    case 5:
                        Console.WriteLine("Matriz R Infinito:");
                        imprimirMatriz(meuGrafo.obterRInfinito());
                        break;

                    case 6:
                        Console.WriteLine("Matriz de Conexividade:");
                        imprimirMatriz(meuGrafo.obterMatrizConexividade());
                        break;
                        
                    case 0:
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
                Console.ReadLine();
                Console.Clear();
            }while (opcao != 0);
        }
    }
}
