using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade4
{
    public class Personagem
    {
        public string Nome { get; set; } = string.Empty;
        public int Vida { get; set; }
        public int Ataque { get; set; }
        public void RecuperarVida(int recuperacao)
        {
            Vida += recuperacao;
            if(Vida > 100)
            {
                Vida = 100;
            }
        }
        public bool Morto()
        {
            if(Vida < 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}