using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPratico
{
    internal class Jogador
    {
        public string Nome;
        public int Pontuacao;

        public Jogador(string nome)
        {
            Nome = nome;
            Pontuacao = 0;
        }
    }
}
