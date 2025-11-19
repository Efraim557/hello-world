using POO;
using System;

public class Program
{

    public static void Main(string[] args)
    {
        livro l = new livro();

        l.nome = "Narnia";
        l.valor = 2;
        l.quantidade = 1;

        l.informacoes();

    }
}