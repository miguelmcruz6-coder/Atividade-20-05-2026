using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade3
{
    public class ContaPoupanca : ContaBancaria
    {
        public void Rendimento(int tempo)
        {
            decimal saldo = MostrarSaldo();
            saldo = (saldo / 100) * tempo;
            Depositar(saldo);
        }
    }
}