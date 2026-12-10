using ProjetoLocacao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProjetoLocacao.Services
{
    public class Locadora
    {
        private List<TipoEquipamento> tipos = new List<TipoEquipamento>();
        private List<Contrato> contratos = new List<Contrato>();

        private int proximoIdTipo = 1;
        private int proximoNumeroContrato = 1;

        public void CadastrarTipo(string nome, decimal valorDiaria)
        {
            TipoEquipamento tipo = new TipoEquipamento(
                proximoIdTipo++,
                nome,
                valorDiaria
            );

            tipos.Add(tipo);

            Console.WriteLine("Tipo cadastrado com sucesso!");
        }

        public void ConsultarTipos()
        {
            foreach (TipoEquipamento tipo in tipos)
            {
                Console.WriteLine($"\nID: {tipo.Id}");
                Console.WriteLine($"Nome: {tipo.Nome}");
                Console.WriteLine($"Valor diário: R$ {tipo.ValorDiaria:F2}");
                Console.WriteLine("Equipamentos disponíveis:");

                foreach (Equipamento equipamento in tipo.Disponiveis)
                {
                    Console.WriteLine($"Patrimônio: {equipamento.Patrimonio}");
                }
            }
        }

        public void CadastrarEquipamento(int idTipo, string patrimonio)
        {
            TipoEquipamento tipo = tipos.Find(t => t.Id == idTipo);

            if (tipo == null)
            {
                Console.WriteLine("Tipo não encontrado!");
                return;
            }

            bool existe = tipos.Any(t =>
                t.Disponiveis.Any(e => e.Patrimonio == patrimonio)
            );

            if (existe)
            {
                Console.WriteLine("Patrimônio já cadastrado!");
                return;
            }

            tipo.Disponiveis.Enqueue(new Equipamento(patrimonio, tipo));

            Console.WriteLine("Equipamento cadastrado com sucesso!");
        }

        public void RegistrarContrato(DateTime saida, DateTime retorno)
        {
            if (retorno.Date <= saida.Date)
            {
                Console.WriteLine("A data de retorno deve ser posterior à saída.");
                return;
            }

            Contrato contrato = new Contrato(
                proximoNumeroContrato++,
                saida,
                retorno
            );

            contratos.Add(contrato);

            Console.WriteLine($"Contrato {contrato.Numero} registrado!");
        }

        public void AdicionarItemContrato(int numero, int idTipo, int quantidade)
        {
            Contrato contrato = contratos.Find(c => c.Numero == numero);
            TipoEquipamento tipo = tipos.Find(t => t.Id == idTipo);

            if (contrato == null || tipo == null || quantidade <= 0)
            {
                Console.WriteLine("Dados inválidos!");
                return;
            }

            if (contrato.ItensLiberados.Count > 0)
            {
                Console.WriteLine("O contrato já foi liberado!");
                return;
            }

            ItemContrato item = contrato.ItensContratados.Find(
                i => i.Tipo.Id == idTipo
            );

            if (item != null)
            {
                item.Quantidade += quantidade;
            }
            else
            {
                contrato.ItensContratados.Add(
                    new ItemContrato(tipo, quantidade)
                );
            }

            Console.WriteLine("Item adicionado ao contrato!");
        }

        public void ConsultarContratos()
        {
            foreach (Contrato contrato in contratos)
            {
                Console.WriteLine($"\nContrato: {contrato.Numero}");
                Console.WriteLine($"Saída: {contrato.DataSaida:dd/MM/yyyy}");
                Console.WriteLine($"Retorno: {contrato.DataRetorno:dd/MM/yyyy}");

                foreach (ItemContrato item in contrato.ItensContratados)
                {
                    Console.WriteLine(
                        $"{item.Tipo.Nome} - Quantidade: {item.Quantidade}"
                    );
                }
            }
        }

        public void LiberarContrato(int numero)
        {
            Contrato contrato = contratos.Find(c => c.Numero == numero);

            if (contrato == null)
            {
                Console.WriteLine("Contrato não encontrado!");
                return;
            }

            if (contrato.ItensContratados.Count == 0)
            {
                Console.WriteLine("Contrato sem equipamentos solicitados!");
                return;
            }

            if (contrato.ItensLiberados.Count > 0)
            {
                Console.WriteLine("Contrato já liberado!");
                return;
            }

            foreach (ItemContrato item in contrato.ItensContratados)
            {
                if (item.Tipo.Disponiveis.Count < item.Quantidade)
                {
                    Console.WriteLine(
                        $"Estoque insuficiente para {item.Tipo.Nome}!"
                    );
                    return;
                }
            }

            foreach (ItemContrato item in contrato.ItensContratados)
            {
                for (int i = 0; i < item.Quantidade; i++)
                {
                    Equipamento equipamento = item.Tipo.Disponiveis.Dequeue();
                    contrato.ItensLiberados.Push(equipamento);
                }
            }

            Console.WriteLine("Contrato liberado com sucesso!");
        }

        public void ConsultarContratosLiberados()
        {
            foreach (Contrato contrato in contratos)
            {
                if (contrato.ItensLiberados.Count > 0)
                {
                    Console.WriteLine($"\nContrato: {contrato.Numero}");

                    foreach (Equipamento equipamento in contrato.ItensLiberados)
                    {
                        Console.WriteLine(
                            $"Patrimônio: {equipamento.Patrimonio}"
                        );
                    }
                }
            }
        }

        public void DevolverEquipamentos(int numero)
        {
            Contrato contrato = contratos.Find(c => c.Numero == numero);

            if (contrato == null || contrato.ItensLiberados.Count == 0)
            {
                Console.WriteLine("Contrato liberado não encontrado!");
                return;
            }

            int dias = (contrato.DataRetorno.Date - contrato.DataSaida.Date).Days;

            while (contrato.ItensLiberados.Count > 0)
            {
                Equipamento equipamento = contrato.ItensLiberados.Pop();

                Console.WriteLine(
                    $"\nEquipamento: {equipamento.Patrimonio}"
                );

                Console.Write("Está avariado? (S/N): ");
                string resposta = Console.ReadLine() ?? "";

                equipamento.Avariado = resposta.Trim().ToUpper() == "S";

                if (!equipamento.Avariado)
                {
                    equipamento.Tipo.Disponiveis.Enqueue(equipamento);
                }
            }

            decimal total = 0;

            foreach (ItemContrato item in contrato.ItensContratados)
            {
                total += item.Tipo.ValorDiaria * item.Quantidade * dias;
            }

            Console.WriteLine($"\nValor total da locação: R$ {total:F2}");

            contratos.Remove(contrato);

            Console.WriteLine("Contrato finalizado!");
        }

        public void ListarTipos()
        {
            foreach (TipoEquipamento tipo in tipos)
            {
                Console.WriteLine(
                    $"ID: {tipo.Id} | Nome: {tipo.Nome} | Diária: R$ {tipo.ValorDiaria:F2}"
                );
            }
        }

        public void ListarContratos()
        {
            foreach (Contrato contrato in contratos)
            {
                Console.WriteLine(
                    $"Número: {contrato.Numero} | Saída: {contrato.DataSaida:dd/MM/yyyy} | Retorno: {contrato.DataRetorno:dd/MM/yyyy}"
                );
            }
        }
    }
}
