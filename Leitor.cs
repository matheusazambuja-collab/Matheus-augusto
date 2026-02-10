using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace objetos_C_
{
    public class Leitor
{
  public double N1 { get; set; }

  public void leitora()
        {
            Console.WriteLine($"Dobro: {N1 * 2}");
             Console.WriteLine($"Triplo: {N1 * 3}");
        }

}
}