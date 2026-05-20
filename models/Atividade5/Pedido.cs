using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade5
{
    public class Pedido
    {
        public decimal ValorTotal { get; set; }
        public virtual void CalcularEntrega()
        {
            Console.WriteLine($"Valor da entrega: {ValorTotal}");
        }
    }
}