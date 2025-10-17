using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Corretora
{
    public abstract class Imovel
    {

        protected string Endereco;
        protected int Numero;
        protected bool Alugado;
        protected Proprietario Proprietario;

        public Imovel(string endereco, int numero, Proprietario proprietario)
        {

            Endereco = endereco;
            Numero = numero;
            Proprietario = proprietario;
            Alugado = false;
        }
       
        public string ContatoProprietario()
        {
            return Proprietario.Contato();
        }
        public void SetAlugado(bool status)
        {
            Alugado = status;
        }
        public bool GetAlugado()
        {
            return Alugado;
        }
        public abstract string EstaAlugado();
        public abstract int CalcularAluguel(int meses);
    }
}
