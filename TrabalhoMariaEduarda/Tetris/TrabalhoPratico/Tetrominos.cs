using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPratico
{
    internal class Tetromino
    {
        public int[,] Forma = new int[3, 3];
        public string Tipo;
        public ConsoleColor Cor;
        public int Pontuacao;

        public Tetromino(string tipo)
        {
            Tipo = tipo;

            if (tipo == "I")
            {
                Forma = new int[,]
                {
                {0, 1, 0},
                {0, 1, 0},
                {0, 1, 0}
                };
                Cor = ConsoleColor.Blue;
                Pontuacao = 3;
            }
            else if (tipo == "L")
            {
                Forma = new int[,]
                {
                {1, 0, 0},
                {1, 0, 0},
                {1, 1, 0}
                };
                Cor = ConsoleColor.Green;
                Pontuacao = 4;
            }
            else if (tipo == "T")
            {
                Forma = new int[,]
                {
                {1, 1, 1},
                {0, 1, 0},
                {0, 0, 0}
                };
                Cor = ConsoleColor.Red;
                Pontuacao = 5;
            }

        }

        public void RotacionarHorario()
        {
            int[,] nova = new int[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    nova[j, 2 - i] = Forma[i, j];
                }

            }
            Forma = nova;
        }

        public void RotacionarAntiHorario()
        {
            int[,] nova = new int[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    nova[2 - j, i] = Forma[i, j];
                }
            }
            Forma = nova;
        }
    }
}

