using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade2
{
    public class Desenvolvedor : Funcionario
    {
        public override decimal Salario { get => base.Salario; set => base.Salario = ((value / 100) * 110); }
    }
}