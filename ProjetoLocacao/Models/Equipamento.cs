using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoLocacao.Models
{
    public class Equipamento
    {
        public string Patrimonio { get; set; }
        public bool Avariado { get; set; }
        public TipoEquipamento Tipo { get; set; }

        public Equipamento(string patrimonio, TipoEquipamento tipo)
        {
            Patrimonio = patrimonio;
            Tipo = tipo;
            Avariado = false;
        }
    }
}
