using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade4
{
    public class Personagem
    {
        public string Nome { get; set; } = string.Empty;
        public int Vida { get; set; } = 100;
        public int Ataque { get; set; } = 10;
        public string Estado { get; set; } = "Vivo";
        public virtual void ReceberDano(int dano)
        {
            Vida -= dano;
            if (Morto())
            {
                Console.WriteLine($"{Nome} morreu");
            }
        }
        public void RecuperarVida(int recuperacao)
        {
            Vida += recuperacao;
            if (Vida > 100)
            {
                Vida = 100;
            }
        }
        public bool Morto()
        {
            if (Vida < 1)
            {
                Vida = 0;
                Estado = "Morto";
                return true;
            }
            else
            {
                return false;
            }
        }
        public virtual void Status()
        {
            Console.WriteLine($"\nNome: {Nome}\nVida: {Vida}\nAtaque: {Ataque}\nEstado: {Estado}");
        }
    }
}