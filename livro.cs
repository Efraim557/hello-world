using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    public class livro : Produto
    {
        string autor;
        int paginas;

        public livro(string autor, int paginas, int quantidade, string nome) : base(quantidade, nome)
        {
            this.autor = autor;
            this.paginas = paginas;
        }



        public void informacoes()
        {
            Console.WriteLine(autor);
            Console.WriteLine(paginas);
            Console.WriteLine(quantidade);
            Console.WriteLine(nome);
        }

    }
}
