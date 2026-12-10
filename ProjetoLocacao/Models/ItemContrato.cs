using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoLocacao.Models
{
    public class ItemContrato
    {
        public TipoEquipamento Tipo { get; set; }
        public int Quantidade { get; set; }

        public ItemContrato(TipoEquipamento tipo, int quantidade)
        {
            Tipo = tipo;
            Quantidade = quantidade;
        }
    }
}
