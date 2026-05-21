using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade4
{
    public class Arqueiro : Personagem
    {
        public int Flecha { get; set; } = 100;
        public void LimiteFlechas()
        {
            if(Flecha < 1)
            {
                Ataque = 0;
            }
        }
        public override void ReceberDano(int dano)
        {
            Vida -= dano;
            if (Morto())
            {
                Console.WriteLine($"O arqueiro(a) {Nome} morreu");
            }
            else
            {
                Console.WriteLine("Arqueiro(a) sobreviveu ao ataque");
            }
        }
        public override void Status()
        {
            Console.WriteLine($"\nNome: {Nome}\nClasse: Arqueiro(a)\nVida: {Vida}\nAtaque: {Ataque}\nEstado: {Estado}");
        }
    }
}