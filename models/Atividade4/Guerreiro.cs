using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade4
{
    public class Guerreiro : Personagem
    {
        public string Espada { get; set; } = "Comum";
        public override void ReceberDano(int dano)
        {
            Vida -= dano;
            if (Morto())
            {
                Console.WriteLine($"O guerreiro(a) {Nome} morreu");
            }
            else
            {
                Console.WriteLine("Guerreiro(a) sobreviveu ao ataque");
            }
        }
        public override void Status()
        {
            Console.Write($"\nNome: {Nome}\nClasse: Guerreiro(a)\nVida: {Vida}\nAtaque: {Ataque}\nEstado: {Estado}");
        }
    }
}