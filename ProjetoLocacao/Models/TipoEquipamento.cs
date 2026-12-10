using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoLocacao.Models
{
    public class TipoEquipamento
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal ValorDiaria { get; set; }

        public Queue<Equipamento> Disponiveis { get; set; }

        public TipoEquipamento(int id, string nome, decimal valorDiaria)
        {
            Id = id;
            Nome = nome;
            ValorDiaria = valorDiaria;
            Disponiveis = new Queue<Equipamento>();
        }
    }
}
