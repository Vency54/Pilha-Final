
using ProjetoLocacao.Services;

Locadora locadora = new Locadora();

int opcao;

do
{
    Console.WriteLine("\n========== SISTEMA DE LOCAÇÃO ==========");
    Console.WriteLine("1 - Cadastrar tipo de equipamento");
    Console.WriteLine("2 - Consultar tipos de equipamentos");
    Console.WriteLine("3 - Cadastrar equipamento");
    Console.WriteLine("4 - Registrar contrato de locação");
    Console.WriteLine("5 - Consultar contratos");
    Console.WriteLine("6 - Liberar contrato");
    Console.WriteLine("7 - Consultar contratos liberados");
    Console.WriteLine("8 - Devolver equipamentos");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("========================================");

    Console.Write("Escolha uma opção: ");

    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    switch (opcao)
    {
        case 1:
            Console.Write("Nome do equipamento: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("Valor da diária: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal valor))
            {
                locadora.CadastrarTipo(nome, valor);
            }
            else
            {
                Console.WriteLine("Valor inválido!");
            }
            break;

        case 2:
            locadora.ConsultarTipos();
            break;

        case 3:
            locadora.ListarTipos();

            Console.Write("ID do tipo de equipamento: ");
            if (!int.TryParse(Console.ReadLine(), out int idTipo))
            {
                Console.WriteLine("ID inválido!");
                break;
            }

            Console.Write("Número do patrimônio: ");
            string patrimonio = Console.ReadLine() ?? "";

            locadora.CadastrarEquipamento(idTipo, patrimonio);
            break;

        case 4:
            Console.Write("Data de saída (dd/MM/yyyy): ");
            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                null,
                System.Globalization.DateTimeStyles.None,
                out DateTime saida))
            {
                Console.WriteLine("Data inválida!");
                break;
            }

            Console.Write("Data de retorno (dd/MM/yyyy): ");
            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                null,
                System.Globalization.DateTimeStyles.None,
                out DateTime retorno))
            {
                Console.WriteLine("Data inválida!");
                break;
            }

            locadora.RegistrarContrato(saida, retorno);
            locadora.ListarContratos();

            Console.Write("Número do contrato: ");
            if (!int.TryParse(Console.ReadLine(), out int numeroContrato))
            {
                Console.WriteLine("Número inválido!");
                break;
            }

            locadora.ListarTipos();

            string continuar;

            do
            {
                Console.Write("ID do tipo de equipamento: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("ID inválido!");
                    break;
                }

                Console.Write("Quantidade: ");
                if (!int.TryParse(Console.ReadLine(), out int quantidade))
                {
                    Console.WriteLine("Quantidade inválida!");
                    break;
                }

                locadora.AdicionarItemContrato(
                    numeroContrato,
                    id,
                    quantidade
                );

                Console.Write("Adicionar outro tipo? (S/N): ");
                continuar = Console.ReadLine() ?? "N";

            } while (continuar.ToUpper() == "S");

            break;

        case 5:
            locadora.ConsultarContratos();
            break;

        case 6:
            locadora.ListarContratos();

            Console.Write("Número do contrato: ");
            if (int.TryParse(Console.ReadLine(), out int numeroLiberar))
            {
                locadora.LiberarContrato(numeroLiberar);
            }
            else
            {
                Console.WriteLine("Número inválido!");
            }
            break;

        case 7:
            locadora.ConsultarContratosLiberados();
            break;

        case 8:
            locadora.ConsultarContratosLiberados();

            Console.Write("Número do contrato: ");
            if (int.TryParse(Console.ReadLine(), out int numeroDevolver))
            {
                locadora.DevolverEquipamentos(numeroDevolver);
            }
            else
            {
                Console.WriteLine("Número inválido!");
            }
            break;

        case 0:
            Console.WriteLine("Encerrando o sistema...");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

} while (opcao != 0);
