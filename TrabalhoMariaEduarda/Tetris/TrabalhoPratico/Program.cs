using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPratico
{
    internal class Program
    {
        static int[,] tabuleiro = new int[20, 10];
        static Tetromino pecaAtual;
        static int linhaAtual, colunaAtual;
        static Random rand = new Random();
        static Jogador jogador;
       


        static void Main(string[] args)
        {
            Console.WriteLine("Digite seu nome: ");
            string nomeJogador = Console.ReadLine();
            Console.Clear();

            jogador = new Jogador(nomeJogador);
            NovaPeca();
            while (true)
            {
                Console.SetCursorPosition(0, 0);
                DesenharTabuleiro();
                Console.WriteLine("Use as setas para mover, Z/X para girar");

                ConsoleKey tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.LeftArrow)
                {
                    MoverPeca(0, -1);
                }
                else if (tecla == ConsoleKey.RightArrow)
                {
                    MoverPeca(0, 1);
                }
                else if (tecla == ConsoleKey.DownArrow)
                {
                    bool moveu = MoverPeca(1, 0);
                    if (!moveu)
                    {
                        FixarPeca();
                        int linhas = VerificarLinhas();

                        if (linhas > 0)
                        {
                            jogador.Pontuacao += 300 * linhas;
                            if (linhas > 1)
                            {
                                jogador.Pontuacao += 100;
                            }

                        }
                        jogador.Pontuacao += pecaAtual.Pontuacao;
                        NovaPeca();
                    }
                }
                else if (tecla == ConsoleKey.Z)
                {
                    pecaAtual.RotacionarAntiHorario();
                    if (Colisao())
                    {
                        pecaAtual.RotacionarHorario();
                    }
                }
                else if (tecla == ConsoleKey.X)
                {
                    pecaAtual.RotacionarHorario();
                    if (Colisao())
                    {
                        pecaAtual.RotacionarAntiHorario();
                    }
                }
                
            }
        }

        static void DesenharTabuleiro()
        {
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (EstaNaPeca(i, j))
                    {
                        Console.ForegroundColor = pecaAtual.Cor;
                        Console.Write("1");
                    }
                    else if (tabuleiro[i, j] == 0)
                    {
                        Console.ResetColor();
                        Console.Write(".");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("1");
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }


        static bool EstaNaPeca(int i, int j)
        {
            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    if (pecaAtual.Forma[x, y] == 1 && i == linhaAtual + x && j == colunaAtual + y)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static void NovaPeca()
        {
            string[] tipos = { "I", "L", "T" };
            string tipo = tipos[rand.Next(tipos.Length)];
            pecaAtual = new Tetromino(tipo);
            linhaAtual = 0;
            colunaAtual = 3;

            if (Colisao())
            {
                Console.Clear();
                Console.WriteLine("JOGO FINALIZADO!");
                Console.WriteLine("Pontuação final: " + jogador.Pontuacao);
                SalvarPontuacao();
                Console.ReadKey();
                Environment.Exit(0);

            }
        }

        static bool Colisao()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (pecaAtual.Forma[i, j] == 1)
                    {
                        int x = linhaAtual + i;
                        int y = colunaAtual + j;
                        if (x < 0 || x >= 20 || y < 0 || y >= 10 || tabuleiro[x, y] == 1)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        static bool MoverPeca(int dx, int dy)
        {
            linhaAtual += dx;
            colunaAtual += dy;

            if (Colisao())
            {
                linhaAtual -= dx;
                colunaAtual -= dy;
                return false;
            }

            return true;
        }




        static void FixarPeca()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (pecaAtual.Forma[i, j] == 1)
                    {
                        int x = linhaAtual + i;
                        int y = colunaAtual + j;

                        if (x >= 0 && x < 20 && y >= 0 && y < 10)
                        {
                            tabuleiro[x, y] = 1;
                        }
                        else
                        {
                            
                        }
                    }
                }
            }
        }



        static int VerificarLinhas()
        {
            int linhasRemovidas = 0;

            for (int i = 0; i < 20; i++)
            {
                bool completa = true;

                for (int j = 0; j < 10; j++)
                {
                    if (tabuleiro[i, j] == 0)
                    {
                        completa = false;
                        break;
                    }
                }

                if (completa)
                {
                    linhasRemovidas++;

                    for (int k = i; k > 0; k--)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            tabuleiro[k, j] = tabuleiro[k - 1, j];
                        }
                    }
                    for (int j = 0; j < 10; j++)
                    {
                        tabuleiro[0, j] = 0;
                    }
                }
            }
            return linhasRemovidas;
        }
    
        
        static void SalvarPontuacao()
        {
            try
            {
                using (StreamWriter arquivo = new StreamWriter("scores.txt", true, Encoding.UTF8))
                {
                    arquivo.WriteLine(jogador.Nome + ";" + jogador.Pontuacao);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao salvar pontuação: " + ex.Message);
            }
        }

    }
}
