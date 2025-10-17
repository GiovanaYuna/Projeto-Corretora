using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Corretora
{
    public class Apartamento : Imovel
    {
        private int valorMensal;

        public Apartamento(string endereco, int numero, Proprietario proprietario, int valor)
            : base(endereco, numero, proprietario)
        {
            valorMensal = valor;
        }
        public override string EstaAlugado()
        {
            return Alugado ? $"O apartamento de número {Numero} está alugado." : $"O apartamento de número {Numero} está disponível.";
        }    
        public override int CalcularAluguel(int meses)
        {
            return valorMensal * meses;
        }
    }
}