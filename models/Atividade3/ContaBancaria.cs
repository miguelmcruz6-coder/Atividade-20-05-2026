using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade3
{
    public class ContaBancaria
    {
        public string Titular { get; set; } = string.Empty;
        private decimal Saldo { get; set; }
        public void Depositar(decimal valor)
        {
            Saldo += valor;
            Console.WriteLine($"Deposito feito com sucesso!\nNovo Saldo: {Saldo}");
        }
        public void Sacar(decimal valor)
        {
            if (valor > Saldo)
            {
                Console.WriteLine("Saque inválido");
            }
            else
            {
                Saldo += valor;
                Console.WriteLine($"Saque feito com sucesso!\nNovo Saldo: {Saldo}");
            }
        }
        public decimal MostrarSaldo()
        {
            return Saldo;
        }
    }
}