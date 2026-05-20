using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade1
{
    public class Pessoa
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public virtual void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}\nIdade: {Idade}\n");
        }
    }
}