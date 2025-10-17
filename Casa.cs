using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Corretora
{
    public class Casa : Imovel
    {
        private int valorMensal;

        public Casa(string endereco, int numero, Proprietario proprietario, int valor)
            : base(endereco, numero, proprietario)
        {
            valorMensal = valor;
        }
        public override string EstaAlugado()
        {
            return Alugado ? "A casa está alugada." : "A casa está disponível.";
        }
        public override int CalcularAluguel(int meses)
        {
            return valorMensal * meses;
        }
    }
}