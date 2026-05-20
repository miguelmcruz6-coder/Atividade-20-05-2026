using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_POO_20._05._2026.models.Atividade5
{
    public class PedidoExpresso : Pedido
    {
        public override void CalcularEntrega()
        {
            Console.WriteLine($"Valor da entrega: {ValorTotal + 25}");
        }
    }
}