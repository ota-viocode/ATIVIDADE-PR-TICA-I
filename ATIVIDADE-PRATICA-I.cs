using System;
using System.Collections.Generic;

class SistemaTreino
{
    static List<string> listaExercicios = new List<string>();
    static List<string> listaMusculos = new List<string>();
    static List<double> listaPesos = new List<double>();
    static List<int> listaReps = new List<int>();

    static void Main()
    {
        int escolha = -1;

        while (escolha != 0)
        {
            Console.WriteLine("\n=== MENU PRINCIPAL ===");
            Console.WriteLine("1 - Cadastrar exercício");
            Console.WriteLine("2 - Exibir exercícios");
            Console.WriteLine("3 - Procurar exercício");
            Console.WriteLine("4 - Filtrar por músculo");
            Console.WriteLine("5 - Somar cargas");
            Console.WriteLine("6 - Exercício mais pesado");
            Console.WriteLine("7 - Excluir exercício");
            Console.WriteLine("0 - Encerrar");

            Console.Write("Opção: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out escolha))
            {
                Console.WriteLine("Entrada inválida!");
                continue;
            }

            switch (escolha)
            {
                case 1: CadastrarExercicio(); break;
                case 2: MostrarExercicios(); break;
                case 3: ProcurarExercicio(); break;
                case 4: FiltrarMusculo(); break;
                case 5: SomarPesos(); break;
                case 6: MostrarMaisPesado(); break;
                case 7: ExcluirExercicio(); break;
                case 0: Console.WriteLine("Finalizando sistema..."); break;
                default: Console.WriteLine("Opção inexistente."); break;
            }
        }
    }

    static void CadastrarExercicio()
    {
        Console.Write("Nome do exercício: ");
        string exercicio = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(exercicio))
        {
            Console.WriteLine("Nome inválido!");
            return;
        }

        Console.Write("Músculo trabalhado: ");
        string musculo = Console.ReadLine();

        Console.Write("Peso (kg): ");
        if (!double.TryParse(Console.ReadLine(), out double peso) || peso < 0)
        {
            Console.WriteLine("Peso inválido!");
            return;
        }

        Console.Write("Repetições: ");
        if (!int.TryParse(Console.ReadLine(), out int repeticao) || repeticao <= 0)
        {
            Console.WriteLine("Quantidade inválida!");
            return;
        }

        listaExercicios.Add(exercicio);
        listaMusculos.Add(musculo);
        listaPesos.Add(peso);
        listaReps.Add(repeticao);

        Console.WriteLine("Exercício cadastrado com sucesso!");
    }

    static void MostrarExercicios()
    {
        if (listaExercicios.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        for (int i = 0; i < listaExercicios.Count; i++)
        {
            Console.WriteLine($"{listaExercicios[i]} | {listaMusculos[i]} | {listaPesos[i]}kg | {listaReps[i]} reps");
        }
    }

    static void ProcurarExercicio()
    {
        Console.Write("Digite o nome do exercício: ");
        string busca = Console.ReadLine();

        bool achou = false;

        for (int i = 0; i < listaExercicios.Count; i++)
        {
            if (listaExercicios[i].ToLower() == busca.ToLower())
            {
                Console.WriteLine($"{listaExercicios[i]} | {listaMusculos[i]} | {listaPesos[i]}kg | {listaReps[i]} reps");
                achou = true;
            }
        }

        if (!achou)
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static void FiltrarMusculo()
    {
        Console.Write("Informe o músculo: ");
        string filtro = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < listaMusculos.Count; i++)
        {
            if (listaMusculos[i].ToLower() == filtro.ToLower())
            {
                Console.WriteLine(listaExercicios[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("Nenhum resultado encontrado.");
        }
    }

    static void SomarPesos()
    {
        if (listaPesos.Count == 0)
        {
            Console.WriteLine("Sem dados para calcular.");
            return;
        }

        double soma = 0;

        foreach (double valor in listaPesos)
        {
            soma += valor;
        }

        Console.WriteLine($"Total de carga: {soma} kg");
    }

    static void MostrarMaisPesado()
    {
        if (listaPesos.Count == 0)
        {
            Console.WriteLine("Nenhum exercício registrado.");
            return;
        }

        double maiorPeso = listaPesos[0];
        int posicao = 0;

        for (int i = 1; i < listaPesos.Count; i++)
        {
            if (listaPesos[i] > maiorPeso)
            {
                maiorPeso = listaPesos[i];
                posicao = i;
            }
        }

        Console.WriteLine($"Mais pesado: {listaExercicios[posicao]} ({maiorPeso} kg)");
    }

    static void ExcluirExercicio()
    {
        Console.Write("Nome do exercício para excluir: ");
        string nome = Console.ReadLine();

        for (int i = 0; i < listaExercicios.Count; i++)
        {
            if (listaExercicios[i].ToLower() == nome.ToLower())
            {
                listaExercicios.RemoveAt(i);
                listaMusculos.RemoveAt(i);
                listaPesos.RemoveAt(i);
                listaReps.RemoveAt(i);

                Console.WriteLine("Exercício removido com sucesso!");
                return;
            }
        }

        Console.WriteLine("Exercício não encontrado.");
    }
}