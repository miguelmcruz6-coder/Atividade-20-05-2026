using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade3
{
    public class ContaCorrente : ContaBancaria
    {
        public void SacarTaxado(decimal saque)
        {
            decimal valor = (saque / 100) * 105;
            Sacar(valor);
            Console.WriteLine($"Valor Sacado: {saque}\nTaxa: {saque / 20}");
        }
    }
}