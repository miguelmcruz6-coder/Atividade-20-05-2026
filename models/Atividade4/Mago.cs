using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade4
{
    public class Mago : Personagem
    {
        public int Mana { get; set; } = 100;
        public void RecuperarMana(int recuperacao)
        {
            Mana += recuperacao;
            if(Mana > 100)
            {
                Mana = 100;
            }
        }
    }
}