using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CalculadoraRPN.Operators
{
    public class Resta : OperadorBase
    {
        public Resta() : base("-", "Resta")
        {
        }

        public override decimal Aplicar(decimal izquierdo, decimal derecho)
        {
            return izquierdo - derecho;
        }
    }
}