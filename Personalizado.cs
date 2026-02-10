using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atividades_do_primeiro_dia
{
    public class Personalizado
    {
        public string Nome { get; set; }

        public void BoasVindas()
        {
          Console.WriteLine("Digie seu nome:");
          Nome = Console.ReadLine();

           Console.WriteLine($"Seja bem recebido: {Nome}!:");

        }
        
    }

}