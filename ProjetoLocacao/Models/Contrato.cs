using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoLocacao.Models
{
    public class Contrato
    {
        public int Numero { get; set; }
        public DateTime DataSaida { get; set; }
        public DateTime DataRetorno { get; set; }

        public List<ItemContrato> ItensContratados { get; set; }

        public Stack<Equipamento> ItensLiberados { get; set; }

        public Contrato(int numero, DateTime dataSaida, DateTime dataRetorno)
        {
            Numero = numero;
            DataSaida = dataSaida;
            DataRetorno = dataRetorno;

            ItensContratados = new List<ItemContrato>();
            ItensLiberados = new Stack<Equipamento>();
        }
    }
}
