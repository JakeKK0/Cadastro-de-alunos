using System;
using System.Collections.Generic;

namespace Cadastro_de_alunos;

class Program
{
    List<string> alunos = new List<string>();

    static void Main(string[] args)
    {
        Opcoes();
    }

    static public void Opcoes()
    {
        Console.WriteLine("Escolha uma das seguintes opções:\n1-Adicionar novo aluno\n2-Verificar média\n3-Verificar Informações\n4-Encerrar o programa");
        string opcao = Console.ReadLine();

        switch(opcao)
        {
            case "1":
                Adicionar();
                break;
            case "2":
                VerificarM();
                break;
            case "3":
                VerificarI();
                break;
            case "4":
                Console.WriteLine("Encerrando o programa...");
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Escolha uma opção válida.");
                break;
        }
    }

    static public void Adicionar()
    {
        Console.WriteLine("Escreva as seguintes informações do aluno (Separe às com vírgula): Nome, Matrícula, 4 Notas Finais");
        string infosAluno = Console.ReadLine();
        char[] del = {',', ' '};
        string[] infosAlunoDel = infosAluno.Split(del);

        if(string.IsNullOrEmpty(infosAluno))
        {
            Console.WriteLine("Digite as informações do aluno");
        }else
        {
            foreach(string info in infosAlunoDel)
            {
                string infosS = info.Trim();

                if(!string.IsNullOrEmpty(infosS))
                {
                    alunos.Add(infosS);
                }
            }
        }

    }

    static public void VerificarM()
    {

    }

    static public void VerificarI()
    {

    }
}