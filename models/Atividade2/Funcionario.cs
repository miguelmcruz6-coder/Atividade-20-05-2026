using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade2
{
    public class Funcionario
    {
        public virtual decimal Salario { get; set; }
        public string Nome { get; set; } = string.Empty;
        public void MostrarSalario()
        {
            Console.WriteLine($"Noma: {Nome}\nSalario: {Salario}");
        }
    }
}