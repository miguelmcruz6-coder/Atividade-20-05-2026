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
        public override void ReceberDano(int dano)
        {
            Vida -= dano;
            if (Morto())
            {
                Console.WriteLine($"O mago(a) {Nome} morreu");
            }
            else
            {
                Console.WriteLine("Mago(a) sobreviveu ao ataque");
            }
        }
        public override void Status()
        {
            Console.WriteLine($"\nNome: {Nome}\nClasse: Mago(a)\nVida: {Vida}\nAtaque: {Ataque}\nEstado: {Estado}");
        }
    }
}